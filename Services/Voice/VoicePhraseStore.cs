using System.Text.Json;
using System.Text.Json.Serialization;
using Icom_Web_Control.Models;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>
    /// Reads and writes voice language packs. Storage is per-locale:
    /// %APPDATA%\MM5AGM\Icom Web Control\Grammars\&lt;culture&gt;\Commands.&lt;culture&gt;.json
    /// (+ a sibling Commands.&lt;culture&gt;.meta.json), per
    /// docs/VoiceControl/language-pack-manager-design.md §1.6. Multiple
    /// cultures can be installed side by side; which one is actually loaded
    /// into the live SAPI engine is a separate concern (§4) tracked by
    /// ApplicationSettings.VoiceActiveLocale.
    ///
    /// Falls back to built-in defaults when no pack exists for a locale, or
    /// the JSON version is older than the current schema (version 3
    /// introduced DecomposedCommand for SetMode/SetBand and merged
    /// Verbs+Connectors into Triggers for SetFrequency).
    /// </summary>
    public sealed class VoicePhraseStore
    {
        public const string DefaultCulture = "en-GB";

        private static readonly string AppDataRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MM5AGM", "Icom Web Control");

        private static readonly string LegacyFilePath = Path.Combine(AppDataRoot, "voice_phrases.json");
        private static readonly string GrammarsRoot = Path.Combine(AppDataRoot, "Grammars");

        private static string LocaleDir(string culture) => Path.Combine(GrammarsRoot, culture);
        private static string JsonPath(string culture) => Path.Combine(LocaleDir(culture), $"Commands.{culture}.json");
        private static string MetaPath(string culture) => Path.Combine(LocaleDir(culture), $"Commands.{culture}.meta.json");
        private static string SrgsPath(string culture) => Path.Combine(LocaleDir(culture), $"Commands.{culture}.srgs");
        private static string DraftPath(string culture) => Path.Combine(LocaleDir(culture), $"Commands.{culture}.draft.json");

        // §3.3 version history — every overwrite of an installed pack is
        // snapshotted first so a bad edit or import can be undone.
        private const int MaxHistorySnapshots = 5;
        private static string HistoryDir(string culture) => Path.Combine(LocaleDir(culture), "history");
        private static string SnapshotDir(string culture, string snapshotId) => Path.Combine(HistoryDir(culture), snapshotId);

        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        /// <summary>True if a pack is already installed for this culture (used by the import preview's conflict check).</summary>
        public bool IsInstalled(string culture) => File.Exists(JsonPath(culture));

        /// <summary>
        /// Cultures with an installed pack on disk (Grammars\&lt;culture&gt;\Commands.&lt;culture&gt;.json
        /// present), used by the language switcher (§4.1). Does NOT include
        /// DefaultCulture unless it actually has a file on disk -- callers
        /// that want "en-GB is always selectable via BuildDefaults()" add it
        /// themselves, since that's a UI policy, not a storage fact.
        /// </summary>
        public IReadOnlyList<string> ListInstalledCultures()
        {
            if (!Directory.Exists(GrammarsRoot)) return Array.Empty<string>();
            return Directory.GetDirectories(GrammarsRoot)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrEmpty(name) && File.Exists(JsonPath(name!)))
                .Select(name => name!)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public VoicePhrasesConfig Load(string culture = DefaultCulture)
        {
            var path = JsonPath(culture);

            // First run after upgrading from the single-file layout: migrate
            // the legacy voice_phrases.json into the new per-locale location
            // rather than silently discarding a user's customised phrases.
            if (!File.Exists(path) && string.Equals(culture, DefaultCulture, StringComparison.OrdinalIgnoreCase))
                MigrateLegacyFile();

            if (!File.Exists(path))
                return BuildDefaults();

            try
            {
                var json = File.ReadAllText(path);
                var config = JsonSerializer.Deserialize<VoicePhrasesConfig>(json, _jsonOpts);
                // Version 3 changed SetMode/SetBand to DecomposedCommand and merged
                // Verbs+Connectors into Triggers for SetFrequency. Version 7 added
                // the natural "status frequency" / "transmit on" trigger synonyms.
                // Version 8 replaced the inherited Yaesu ASCII macro payloads
                // ("NR01;") with CI-V hex ("16 40 01;") — a v7 pack's macros
                // would be rejected by the validator and unsendable, so it has
                // to be reset, not carried forward. Version 9 turned the
                // shipped NR/NB raw-CI-V macros into real semantic intents and
                // added eight more (notch, RF gain, squelch, TX power, mic
                // gain, processor, APF) alongside Icom-shaped attenuator and
                // AGC vocabularies; a v8 pack would still carry the macros,
                // which now collide word-for-word with the new triggers.
                // Older files are reset to defaults rather than partially migrated.
                if (config == null || config.Version < 9)
                    return BuildDefaults();
                // Version 10 added the antenna-tuner intents. Nothing collides
                // with them and nothing changed shape, so a v9 pack is carried
                // forward with the missing commands filled in rather than
                // reset — a translator's work survives the upgrade, and the
                // one operator group that cannot reach the tuner any other way
                // gets the commands without having to re-import anything.
                if (config.Version < 10)
                    MigrateToV10(config);
                // Version 11 added "one hertz" to the step-size vocabulary. Same
                // shape, no collisions, so a v10 pack gains the one word rather
                // than being reset.
                if (config.Version < 11)
                    MigrateToV11(config);
                // Version 12 made transmit commands wait for "confirm" and took
                // "key transmitter" out. Carried forward like the two above.
                if (config.Version < 12)
                    MigrateToV12(config);
                // Version 13 added 2 m and 70 cm, and digit-by-digit whole MHz.
                if (config.Version < 13)
                    MigrateToV13(config);
                // Version 14 took "oh" out of the decimal digits.
                if (config.Version < 14)
                    MigrateToV14(config);
                // Version 15 took "mega hertz" out: it's the same sound as "megahertz".
                if (config.Version < 15)
                    MigrateToV15(config);
                // Version 16 has every dropdown mode, "ritty", no "see double you".
                if (config.Version < 16)
                    MigrateToV16(config);
                // Version 17 added 2 m and 70 cm band words.
                if (config.Version < 17)
                    MigrateToV17(config);
                return config;
            }
            catch
            {
                return BuildDefaults();
            }
        }

        public void Save(VoicePhrasesConfig config, string culture = DefaultCulture)
        {
            SnapshotBeforeOverwrite(culture);

            Directory.CreateDirectory(LocaleDir(culture));
            File.WriteAllText(JsonPath(culture), JsonSerializer.Serialize(config, _jsonOpts));

            // Regenerated from the same data on every save so it can never
            // drift from the JSON that actually drives recognition — see
            // VoiceGrammar.GenerateSrgs and docs/VoiceControl/language-pack-manager-design.md §2.4.
            File.WriteAllText(SrgsPath(culture), VoiceGrammar.GenerateSrgs(config, culture));

            // Keep the metadata file's dateModified current; create a minimal
            // one on first save so every installed pack has one to read back.
            var meta = LoadMetadata(culture) ?? new VoicePackMetadata { Locale = culture };
            meta.DateModified = DateTimeOffset.UtcNow;
            SaveMetadata(meta, culture);
        }

        /// <summary>
        /// §2.5 autosave tier: a draft is saved on every editor change,
        /// separately from the installed pack, so a browser refresh or crash
        /// mid-edit doesn't lose unsaved translation work. Cleared once the
        /// user actually saves (which writes the real pack) or explicitly
        /// discards it.
        /// </summary>
        public void SaveDraft(VoicePhrasesConfig config, string culture = DefaultCulture)
        {
            Directory.CreateDirectory(LocaleDir(culture));
            File.WriteAllText(DraftPath(culture), JsonSerializer.Serialize(config, _jsonOpts));
        }

        public VoicePhrasesConfig? LoadDraft(string culture = DefaultCulture)
        {
            var path = DraftPath(culture);
            if (!File.Exists(path)) return null;
            try
            {
                return JsonSerializer.Deserialize<VoicePhrasesConfig>(File.ReadAllText(path), _jsonOpts);
            }
            catch
            {
                return null;
            }
        }

        public bool HasDraft(string culture = DefaultCulture) => File.Exists(DraftPath(culture));

        public void ClearDraft(string culture = DefaultCulture)
        {
            var path = DraftPath(culture);
            if (File.Exists(path)) File.Delete(path);
        }

        public VoicePackMetadata? LoadMetadata(string culture = DefaultCulture)
        {
            var path = MetaPath(culture);
            if (!File.Exists(path)) return null;
            try
            {
                return JsonSerializer.Deserialize<VoicePackMetadata>(File.ReadAllText(path), _jsonOpts);
            }
            catch
            {
                return null;
            }
        }

        public void SaveMetadata(VoicePackMetadata meta, string culture = DefaultCulture)
        {
            Directory.CreateDirectory(LocaleDir(culture));
            File.WriteAllText(MetaPath(culture), JsonSerializer.Serialize(meta, _jsonOpts));
        }

        /// <summary>
        /// Copies the currently-installed pack for <paramref name="culture"/>
        /// into Grammars\&lt;culture&gt;\history\&lt;timestamp&gt;-v&lt;version&gt;\
        /// before it gets overwritten, then prunes down to
        /// <see cref="MaxHistorySnapshots"/>. No-ops if nothing is installed
        /// yet (first save for this culture). Best-effort: a snapshot
        /// failure must never block the save the caller actually asked for.
        /// </summary>
        private void SnapshotBeforeOverwrite(string culture)
        {
            var jsonPath = JsonPath(culture);
            if (!File.Exists(jsonPath)) return;

            try
            {
                var version = LoadMetadata(culture)?.Version ?? 1;
                var snapshotId = $"{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-v{version}";
                var dir = SnapshotDir(culture, snapshotId);
                Directory.CreateDirectory(dir);

                File.Copy(jsonPath, Path.Combine(dir, Path.GetFileName(jsonPath)), overwrite: true);
                if (File.Exists(SrgsPath(culture)))
                    File.Copy(SrgsPath(culture), Path.Combine(dir, Path.GetFileName(SrgsPath(culture))), overwrite: true);
                if (File.Exists(MetaPath(culture)))
                    File.Copy(MetaPath(culture), Path.Combine(dir, Path.GetFileName(MetaPath(culture))), overwrite: true);

                PruneHistory(culture);
            }
            catch
            {
                // Best-effort — see remarks above.
            }
        }

        private static void PruneHistory(string culture)
        {
            var dir = HistoryDir(culture);
            if (!Directory.Exists(dir)) return;

            // snapshotId is "yyyyMMdd-HHmmss-vN", so ordinal string order is
            // chronological order regardless of the trailing version number.
            var stale = Directory.GetDirectories(dir)
                .OrderByDescending(d => d, StringComparer.OrdinalIgnoreCase)
                .Skip(MaxHistorySnapshots);
            foreach (var old in stale)
                Directory.Delete(old, recursive: true);
        }

        public sealed record HistorySnapshotInfo(string SnapshotId, VoicePackMetadata? Meta);

        /// <summary>Newest-first list of retained snapshots for a culture, for the Settings.cshtml version history list.</summary>
        public IReadOnlyList<HistorySnapshotInfo> ListHistory(string culture)
        {
            var dir = HistoryDir(culture);
            if (!Directory.Exists(dir)) return Array.Empty<HistorySnapshotInfo>();

            return Directory.GetDirectories(dir)
                .Select(Path.GetFileName)
                .Where(id => !string.IsNullOrEmpty(id))
                .Select(id => id!)
                .OrderByDescending(id => id, StringComparer.OrdinalIgnoreCase)
                .Select(id => new HistorySnapshotInfo(id, LoadHistorySnapshotMetadata(culture, id)))
                .ToList();
        }

        /// <summary>
        /// Loads a snapshot's phrase config for restore. Returns null if the
        /// snapshot doesn't exist or snapshotId isn't a bare folder name
        /// (defends against path traversal — snapshotId arrives from the client).
        /// </summary>
        public VoicePhrasesConfig? LoadHistorySnapshot(string culture, string snapshotId)
        {
            if (!IsSafeSnapshotId(snapshotId)) return null;

            var path = Path.Combine(SnapshotDir(culture, snapshotId), $"Commands.{culture}.json");
            if (!File.Exists(path)) return null;

            try
            {
                return JsonSerializer.Deserialize<VoicePhrasesConfig>(File.ReadAllText(path), _jsonOpts);
            }
            catch
            {
                return null;
            }
        }

        public VoicePackMetadata? LoadHistorySnapshotMetadata(string culture, string snapshotId)
        {
            if (!IsSafeSnapshotId(snapshotId)) return null;

            var path = Path.Combine(SnapshotDir(culture, snapshotId), $"Commands.{culture}.meta.json");
            if (!File.Exists(path)) return null;

            try
            {
                return JsonSerializer.Deserialize<VoicePackMetadata>(File.ReadAllText(path), _jsonOpts);
            }
            catch
            {
                return null;
            }
        }

        private static bool IsSafeSnapshotId(string snapshotId) =>
            !string.IsNullOrWhiteSpace(snapshotId)
            && snapshotId.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
            && !snapshotId.Contains("..", StringComparison.Ordinal);

        /// <summary>
        /// One-time move of the pre-v2.4 single voice_phrases.json into
        /// Grammars\en-GB\Commands.en-GB.json. The old file is renamed
        /// (not deleted) so it's still there as a backup if anything about
        /// the migration looks wrong.
        /// </summary>
        private static void MigrateLegacyFile()
        {
            if (!File.Exists(LegacyFilePath)) return;

            try
            {
                Directory.CreateDirectory(LocaleDir(DefaultCulture));
                File.Copy(LegacyFilePath, JsonPath(DefaultCulture), overwrite: false);

                if (!File.Exists(MetaPath(DefaultCulture)))
                {
                    var meta = new VoicePackMetadata
                    {
                        Locale = DefaultCulture,
                        Description = "Migrated from the pre-2.4 single-file voice phrase store.",
                    };
                    Directory.CreateDirectory(LocaleDir(DefaultCulture));
                    File.WriteAllText(MetaPath(DefaultCulture), JsonSerializer.Serialize(meta, _jsonOpts));
                }

                var backupPath = Path.Combine(AppDataRoot, "voice_phrases.legacy.json");
                if (!File.Exists(backupPath))
                    File.Move(LegacyFilePath, backupPath);
            }
            catch
            {
                // Migration is best-effort — if it fails, Load() falls back
                // to BuildDefaults() same as a fresh install would.
            }
        }

        /// <summary>
        /// The shared 0–100 level words used by every "say a trigger then a
        /// number" control (AF gain, RF gain, squelch, TX power, mic gain, and
        /// the level half of NR/NB/processor). A fresh dictionary per call —
        /// BuildDefaults hands these straight to the user's editable pack, and
        /// sharing one instance would make editing one control's numbers
        /// silently edit them all.
        /// </summary>
        private static Dictionary<string, List<string>> LevelVocabulary() => new()
        {
            ["0"]   = ["zero"],
            ["10"]  = ["ten"],
            ["20"]  = ["twenty"],
            ["25"]  = ["twenty five"],
            ["30"]  = ["thirty"],
            ["40"]  = ["forty"],
            ["50"]  = ["fifty"],
            ["60"]  = ["sixty"],
            ["70"]  = ["seventy"],
            ["75"]  = ["seventy five"],
            ["80"]  = ["eighty"],
            ["90"]  = ["ninety"],
            ["100"] = ["one hundred", "maximum", "full"],
        };

        /// <summary>
        /// A level vocabulary with "off"/"on" prepended, for the controls that
        /// are a switch and a level in one (NR, NB, speech processor). Saying a
        /// number turns the function on as well as setting its depth, so the
        /// operator never has to remember to switch it on first.
        /// </summary>
        private static Dictionary<string, List<string>> SwitchedLevelVocabulary(params string[] onWords)
        {
            var v = new Dictionary<string, List<string>>
            {
                ["off"] = ["off"],
                ["on"]  = [.. onWords],
            };
            foreach (var (key, words) in LevelVocabulary())
                v[key] = words;
            return v;
        }

        /// <summary>
        /// v9 → v10, in place: add the antenna-tuner commands to a pack that
        /// predates them, leaving everything the user already has alone. On a
        /// translated pack the new phrases arrive in English — untranslated but
        /// working, and visible in the editor for whoever translates next,
        /// which beats a tuner the operator simply cannot reach. A default
        /// phrase already spoken for by another command is dropped rather than
        /// duplicated, since two rules matching the same words make the
        /// grammar ambiguous.
        /// </summary>
        private static void MigrateToV10(VoicePhrasesConfig config)
        {
            config.SimpleCommands ??= new();

            var taken = new HashSet<string>(
                config.SimpleCommands.Values
                    .Where(v => v != null)
                    .SelectMany(v => v!)
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim()),
                StringComparer.OrdinalIgnoreCase);

            var defaults = BuildDefaults().SimpleCommands;
            foreach (var key in new[] { "AtuOn", "AtuOff", "AtuTune" })
            {
                if (config.SimpleCommands.ContainsKey(key)) continue;
                var phrases = defaults[key].Where(p => !taken.Contains(p)).ToList();
                if (phrases.Count == 0) continue;
                config.SimpleCommands[key] = phrases;
                foreach (var p in phrases) taken.Add(p);
            }

            config.Version = 10;
        }

        /// <summary>
        /// v10 -> v11: the settable spectrum wheel step made 1 Hz a real step
        /// size, so "one hertz" has to be sayable. An existing pack is carried
        /// forward with just that entry added — the dropdown offered 1 Hz from
        /// the moment the app updated, and a spoken step that silently did
        /// nothing while the dropdown worked would be the confusing half.
        /// A translated pack that already spells "1" its own way is left alone.
        /// </summary>
        private static void MigrateToV11(VoicePhrasesConfig config)
        {
            var step = config.SetNudgeStep;
            if (step != null)
            {
                step.Vocabulary ??= new();
                if (!step.Vocabulary.ContainsKey("1"))
                    step.Vocabulary["1"] = ["one hertz"];
            }

            config.Version = 11;
        }

        /// <summary>
        /// v11 -> v12: a command that goes on the air now waits for "confirm", so a
        /// pack has to be able to say it. A pack that already uses the word for
        /// something else is left without it, which only means nothing can be
        /// confirmed: the safe way round, and the phrase can be added in Settings.
        /// "key transmitter" goes because it was a shipped phrase that invited false
        /// matches. A pack with no other way to say it gets the shipped ones.
        /// </summary>
        public static void MigrateToV12(VoicePhrasesConfig config)
        {
            config.SimpleCommands ??= new();
            var defaults = BuildDefaults().SimpleCommands;

            if (config.SimpleCommands.TryGetValue("TxOn", out var txOn) && txOn != null &&
                txOn.RemoveAll(p => string.Equals(p?.Trim(), "key transmitter", StringComparison.OrdinalIgnoreCase)) > 0 &&
                txOn.Count == 0)
            {
                txOn.AddRange(defaults["TxOn"]);
            }

            if (!config.SimpleCommands.ContainsKey(VoiceTransmitConfirm.ConfirmIntent))
            {
                var taken = config.SimpleCommands.Values
                    .Concat((config.Macros ?? new()).Select(m => m.Phrases))
                    .Where(v => v != null)
                    .SelectMany(v => v!)
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim());
                var phrases = defaults[VoiceTransmitConfirm.ConfirmIntent];
                if (!phrases.Any(p => taken.Contains(p, StringComparer.OrdinalIgnoreCase)))
                    config.SimpleCommands[VoiceTransmitConfirm.ConfirmIntent] = new List<string>(phrases);
            }

            config.Version = 12;
        }

        /// <summary>
        /// Version 13: 2 m and 70 cm whole-MHz words, and every two-figure
        /// frequency digit by digit ("one four" for 14). Added to an English
        /// pack only, and nothing the user has is removed or changed.
        /// </summary>
        public static void MigrateToV13(VoicePhrasesConfig config)
        {
            if (config.SetFrequency?.Mhz != null)
                VoiceMhzWords.AddToEnglishPack(config.SetFrequency.Mhz);
            config.Version = 13;
        }

        /// <summary>
        /// Version 14: "oh" leaves the decimal digits. The recogniser took "two"
        /// for "oh" (Voice Setup in Yaesu Web Control, 2026-12-02), so it set a 0
        /// where the user said a 2. "zero" stays. A pack where "oh" was the only
        /// word for 0 keeps it, because taking it out would leave no way to say a 0.
        /// </summary>
        public static void MigrateToV14(VoicePhrasesConfig config)
        {
            var digits = config.SetFrequency?.FracDigits;
            if (digits != null && digits.Any(w => string.Equals(w?.Trim(), "zero", StringComparison.OrdinalIgnoreCase)))
                digits.RemoveAll(w => string.Equals(w?.Trim(), "oh", StringComparison.OrdinalIgnoreCase));
            config.Version = 14;
        }

        /// <summary>
        /// Version 15: "mega hertz" leaves the megahertz words. It sounds the same
        /// as "megahertz", so it only gave Voice Setup a second tile for the same
        /// word. A pack where it was the only megahertz word keeps it.
        /// </summary>
        public static void MigrateToV15(VoicePhrasesConfig config)
        {
            var words = config.SetFrequency?.Megahertz;
            if (words != null && words.Any(w => string.Equals(w?.Trim(), "megahertz", StringComparison.OrdinalIgnoreCase)))
                words.RemoveAll(w => string.Equals(w?.Trim(), "mega hertz", StringComparison.OrdinalIgnoreCase));
            config.Version = 15;
        }

        /// <summary>
        /// Version 16: every mode in the mode dropdown, "ritty" for RTTY, and no
        /// "see double you". English packs only: see
        /// <see cref="VoiceModeWords.AddToEnglishPack"/>.
        /// </summary>
        public static void MigrateToV16(VoicePhrasesConfig config)
        {
            if (config.SetMode?.Vocabulary != null)
                VoiceModeWords.AddToEnglishPack(config.SetMode.Vocabulary);
            config.Version = 16;
        }

        /// <summary>
        /// Version 17: "two metres" and "seventy centimetres" band words. English
        /// packs only: see <see cref="VoiceBandWords.AddToEnglishPack"/>.
        /// </summary>
        public static void MigrateToV17(VoicePhrasesConfig config)
        {
            if (config.SetBand?.Vocabulary != null)
                VoiceBandWords.AddToEnglishPack(config.SetBand.Vocabulary);
            config.Version = 17;
        }

        public static VoicePhrasesConfig BuildDefaults() => new()
        {
            // 13: 2 m, 70 cm and digit-by-digit whole MHz. 14: no "oh".
            // 15: no "mega hertz". 16: every dropdown mode, "ritty". 17: 2 m and 70 cm band words.
            Version = 17,
            SimpleCommands = new()
            {
                ["SwapVFO"]          = ["swap v f o", "swap v f os", "swap a and b", "swap a b", "switch v f o", "switch a and b"],
                ["NudgeUp"]          = ["tune up", "step up", "frequency up", "up one step", "tune higher", "nudge up", "nudge higher"],
                ["NudgeDown"]        = ["tune down", "step down", "frequency down", "down one step", "tune lower", "nudge down", "nudge lower"],
                ["BandUp"]           = ["band up", "next band", "up one band"],
                ["BandDown"]         = ["band down", "previous band", "down one band"],
                ["StatusFrequency"]  = ["what frequency", "what is my frequency", "read frequency", "current frequency", "status frequency"],
                ["StatusMode"]       = ["what mode", "what is my mode", "read mode", "current mode", "status mode"],
                ["StatusBand"]       = ["what band", "what band am I on", "current band", "status band"],
                ["TxOn"]             = ["start transmitting", "transmit now", "transmit on"],
                [VoiceTransmitConfirm.ConfirmIntent] = ["confirm"],
                ["TxOff"]            = ["stop transmitting", "go to receive", "transmit off"],
                ["SplitOn"]          = ["split on", "enable split", "split transmit"],
                ["SplitOff"]         = ["split off", "disable split", "simplex"],
                // No bare "tune" here: it would collide head-on with the
                // NudgeUp/NudgeDown phrases ("tune up", "tune lower").
                ["AtuOn"]            = ["tuner on", "antenna tuner on", "a t u on"],
                ["AtuOff"]           = ["tuner off", "antenna tuner off", "a t u off", "bypass tuner"],
                ["AtuTune"]          = ["tune antenna", "tune the antenna", "start tuner", "run tuner", "match antenna"],
                ["Help"]             = ["help", "command help", "what can I say", "list commands"],
                ["NudgeIfWidthUp"]   = ["filter wider", "wider filter", "increase bandwidth", "i f width up"],
                ["NudgeIfWidthDown"] = ["filter narrower", "narrower filter", "decrease bandwidth", "i f width down"],
            },
            SetMode = new()
            {
                Triggers   = ["mode", "set mode"],
                // Every mode in the mode dropdown: see VoiceModeWords.
                Vocabulary = VoiceModeWords.Defaults(),
            },
            SetBand = new()
            {
                Triggers   = ["go to", "switch to"],
                Vocabulary = new()
                {
                    ["160"] = ["one sixty metres"],
                    ["80"]  = ["eighty metres"],
                    ["60"]  = ["sixty metres"],
                    ["40"]  = ["forty metres"],
                    ["30"]  = ["thirty metres"],
                    ["20"]  = ["twenty metres"],
                    ["17"]  = ["seventeen metres"],
                    ["15"]  = ["fifteen metres"],
                    ["12"]  = ["twelve metres"],
                    ["10"]  = ["ten metres"],
                    ["6"]   = ["six metres"],
                    ["4"]   = ["four metres"],
                    ["2"]   = ["two metres"],
                    ["70"]  = ["seventy centimetres"],
                },
            },
            // Macro payloads are CI-V command bodies in hex, ';'-separated —
            // command byte, sub-command byte, data. See CivMacroCodec.
            Macros = new()
            {
                // Icom has no one-shot "copy A to B": 07 A0 equalizes, i.e.
                // copies the SELECTED VFO into the other. So each direction
                // selects its source first, and "copy B to A" hands the
                // operating VFO back to A afterwards so the macro leaves the
                // selection exactly as it found it.
                new() { Name = "Copy A to B",    Phrases = ["copy a to b", "a to b"],         Cat = "07 00;07 A0;",         Category = "Macros" },
                new() { Name = "Copy B to A",    Phrases = ["copy b to a", "b to a"],         Cat = "07 01;07 A0;07 00;",   Category = "Macros" },
                // (The NR/NB on/off macros went in v9. Shipping them was against
                //  the seam's own rule — SendRawCommandAsync exists for macros the
                //  *user* writes, not for commands the app already has semantic
                //  members for — and their phrases ("noise reduction on") now
                //  collide word-for-word with the SetNoiseReduction trigger plus
                //  its "on" vocabulary, which the grammar could only resolve
                //  arbitrarily. They are real intents now, not raw bytes.)
                // (The Yaesu roofing-filter macros were removed for IWC — the
                //  IC-7300 is a DSP receiver with no switchable roofing filters;
                //  its IF passband is set via the IF Width / FIL slot controls.
                //  The Yaesu "fine step up/down" macros went too: they were the
                //  mic UP/DN keys, which CI-V has no equivalent of. "Tune up" /
                //  "tune down" with a 10 Hz step size is the same operation.)
            },
            // The IC-7300 has one 20 dB pad, switched on or off (CI-V 11) —
            // not Yaesu's off/6/12/18 dB ladder, which is what this vocabulary
            // used to offer and what made the intent inert on Icom.
            SetAttenuator = new()
            {
                Triggers   = ["attenuator", "set attenuator", "a t t"],
                Vocabulary = new()
                {
                    ["off"] = ["off"],
                    ["on"]  = ["on", "twenty d b"],
                },
            },
            SetPreamp = new()
            {
                Triggers   = ["preamp", "set preamp", "preamplifier"],
                Vocabulary = new()
                {
                    ["off"] = ["off", "i p o"],
                    ["1"]   = ["one", "amp one"],
                    ["2"]   = ["two", "amp two"],
                },
            },
            // IC-7300 AGC is a three-position time constant (CI-V 16 12 →
            // 1/2/3). There is no OFF and no AUTO; those two Yaesu positions
            // were what left this intent inert on Icom.
            SetAgc = new()
            {
                Triggers   = ["a g c", "set a g c"],
                Vocabulary = new()
                {
                    ["fast"] = ["fast"],
                    ["mid"]  = ["medium", "mid"],
                    ["slow"] = ["slow"],
                },
            },
            SetAfGain = new()
            {
                Triggers   = ["a f gain", "audio gain", "set a f gain"],
                Vocabulary = new()
                {
                    // "mute"/"silent" are AF-gain-only synonyms for zero; the
                    // rest of the ladder is the shared level vocabulary.
                    ["0"]   = ["zero", "mute", "silent"],
                    ["10"]  = ["ten"],
                    ["20"]  = ["twenty"],
                    ["25"]  = ["twenty five"],
                    ["30"]  = ["thirty"],
                    ["40"]  = ["forty"],
                    ["50"]  = ["fifty"],
                    ["60"]  = ["sixty"],
                    ["70"]  = ["seventy"],
                    ["75"]  = ["seventy five"],
                    ["80"]  = ["eighty"],
                    ["90"]  = ["ninety"],
                    ["100"] = ["one hundred", "maximum", "full"],
                },
            },
            SetNoiseReduction = new()
            {
                Triggers   = ["noise reduction", "n r"],
                Vocabulary = SwitchedLevelVocabulary("on"),
            },
            SetNoiseBlanker = new()
            {
                Triggers   = ["noise blanker", "n b"],
                Vocabulary = SwitchedLevelVocabulary("on"),
            },
            SetNotch = new()
            {
                Triggers   = ["notch", "set notch"],
                Vocabulary = new()
                {
                    ["off"]    = ["off"],
                    ["auto"]   = ["auto", "automatic"],
                    ["manual"] = ["manual"],
                },
            },
            SetRfGain = new()
            {
                Triggers   = ["r f gain", "set r f gain"],
                Vocabulary = LevelVocabulary(),
            },
            SetSquelch = new()
            {
                Triggers   = ["squelch", "set squelch"],
                Vocabulary = LevelVocabulary(),
            },
            SetTxPower = new()
            {
                Triggers   = ["transmit power", "t x power", "set power"],
                Vocabulary = LevelVocabulary(),
            },
            SetMicGain = new()
            {
                Triggers   = ["mic gain", "microphone gain"],
                Vocabulary = LevelVocabulary(),
            },
            SetProcessor = new()
            {
                Triggers   = ["speech processor", "processor", "compressor"],
                Vocabulary = SwitchedLevelVocabulary("on"),
            },
            // APF is CW-only and its positions are widths, not a level — OFF is
            // simply the fourth position (CI-V 16 32).
            SetApf = new()
            {
                Triggers   = ["a p f", "audio peak filter"],
                Vocabulary = new()
                {
                    ["0"] = ["off"],
                    ["1"] = ["wide"],
                    ["2"] = ["medium", "mid"],
                    ["3"] = ["narrow"],
                },
            },
            SetNudgeStep = new()
            {
                Triggers   = ["set step", "step size", "nudge step"],
                Vocabulary = new()
                {
                    ["1"]      = ["one hertz"],
                    ["10"]     = ["ten hertz"],
                    ["100"]    = ["one hundred hertz", "hundred hertz"],
                    ["1000"]   = ["one kilohertz", "one k"],
                    ["10000"]  = ["ten kilohertz", "ten k"],
                    ["100000"] = ["one hundred kilohertz", "hundred k"],
                },
            },
            SetFrequency = new()
            {
                Triggers   = ["tune to", "set frequency to", "set the frequency to", "tune tae"],
                Megahertz  = ["megahertz"],
                Point      = ["point"],
                FracDigits = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"],
                Mhz        = VoiceMhzWords.Defaults(),
            },
        };
    }
}
