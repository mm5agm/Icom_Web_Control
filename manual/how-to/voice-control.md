# Control IWC by voice

> **Not the same as Voice Announcements ([Voice Announcements](screen-readers.md#voice-announcements)).** Voice *control* (this section) is **you speaking to the app** — a press-and-hold mic button that lets you issue spoken commands. Voice *announcements* ([Voice Announcements](screen-readers.md#voice-announcements)) is **the app speaking to you** — automatic spoken cues for band, mode, TX state, DX alerts, etc., useful as an accessibility feature. They are independent features with separate on/off switches. If you're looking for the toggle to silence IWC's automatic speech, you want [Voice Announcements](screen-readers.md#voice-announcements).

IWC includes hands-free voice control of common operating actions. Hold the **mic button** on the main Index page — next to the VFO's band/mode controls — and speak a command. The IC-7300 has a **single receiver**, so there's one mic button; commands act on the operating VFO. Recognition happens entirely on your PC via Windows' built-in speech engine — your audio never leaves your computer. See [Why was Alexa voice control dropped in favour of the built-in microphone method?](../explanation/voice-control-choices.md#why-was-alexa-voice-control-dropped-in-favour-of-the-built-in-microphone-method) for the reasoning behind this approach and the Alexa method that was considered and dropped.

Voice control is **off by default** — it has to be turned on in Settings before the mic button appears (see [Enabling voice control](#enabling-voice-control)).

> **You must teach Windows your voice before Voice Control will work well.** Windows' speech engine has to learn how you speak, and it learns by having you read sentences aloud in its training wizard. This takes about 15 minutes, so set the time aside. Without it, numbers in particular get misheard or ignored. It's step 7 in [Enabling voice control](#enabling-voice-control).

## What you can say

Every command below acts on the operating VFO. The phrases are the built-in English (UK) defaults; they're editable (see [Adding your own commands](#adding-your-own-commands)), so if your installation has custom phrases, "Settings → Voice Control → Voice Phrases" is the definitive list, not this table.

Everything in the table is wired to the IC-7300 over CI-V and works today.

| Command family | Say | What happens |
| --- | --- | --- |
| Set frequency | "tune to fourteen point zero seven four megahertz", "set frequency to fourteen megahertz" | Tunes to that frequency. Whole MHz, one decimal, or three decimals; "megahertz" is optional |
| Change band | "go to twenty metres", "switch to forty metres" | Jumps to that band's default (usually FT8) frequency. Bands: 160, 80, 60, 40, 30, 20, 17, 15, 12, 10, 6 and 4 metres, plus "two metres" and "seventy centimetres" on a radio that has them (*new in v1.7.1-pre2*). The band name alone works too — a bare "forty metres" is the same as "go to forty metres" |
| Step up / down | "tune up" / "step up" / "nudge up"; "tune down" / "step down" / "nudge down" | Moves by the configured step size (see Set step size; default 10 kHz) |
| Band up / down | "band up" / "band down" | Moves one amateur band up or down and lands on that band's default frequency — the same place "go to \<band\> metres" would put you, and the confirmation says which band. It stops at the ends rather than wrapping round: at 10 m "band up" says "Already on the highest band" instead of dropping you on 160 m. Bands your band plan doesn't include are skipped, so 4 m isn't in the sequence outside Region 1 |
| Set step size | "set step ten kilohertz", "step size one hertz" | Sets the step size: 1 Hz, 10 Hz, 100 Hz, 1 kHz, 10 kHz, or 100 kHz. The step word alone works too ("ten kilohertz"). Same value as the step dropdown by the mic button — either one updates the other, and it is the same step the spectrum mouse wheel uses ([Spectrum Display](../reference/spectrum.md#spectrum-display)) |
| Set mode | "mode U S B", "set mode L S B", "mode ritty", "mode data lower" (every mode in the mode list: C W, C W lower, A M, F M, data upper, data F M and so on — spell mode letters out one at a time; "wide f m" and "d v" on radios that have them) | Switches mode |
| Swap VFOs | "swap V F O", "swap A and B" | Exchanges VFO A and B contents |
| Set preamp | "set preamp off", "preamp one" (also two) | Preamp off / amp 1 / amp 2 (IC-7300 has two preamp stages) |
| Set attenuator | "attenuator off", "attenuator on" / "attenuator twenty d b" | The IC-7300's attenuator is a single 20 dB pad — on or off |
| Set AGC | "set a g c fast" (also mid, slow) | AGC speed. The IC-7300 has fast/mid/slow only — there is no off or auto |
| Set AF gain | "set a f gain fifty" / "audio gain fifty" (0–100 in the steps listed in the phrase editor, or "mute" / "maximum") | Sets the AF (volume) level |
| Set RF gain | "r f gain seventy", "set r f gain one hundred" | Sets RF gain, 0–100 |
| Set squelch | "squelch thirty", "set squelch zero" | Sets the squelch threshold, 0–100 |
| Noise reduction | "noise reduction off", "noise reduction on", "n r forty" | Off, on, or on at that level (0–100) in one command — a level turns NR on as well as setting it |
| Noise blanker | "noise blanker off", "n b on", "noise blanker fifty" | Same pattern as NR: off, on, or on at a level |
| Notch filter | "notch off", "notch auto", "notch manual" | Selects auto notch, manual notch, or neither. Each choice sets both notches, so one can't be left running under the other |
| Audio peak filter | "a p f off", "audio peak filter narrow" (also wide, medium) | CW audio peak filter width |
| Set TX power | "transmit power fifty", "set power one hundred" | Sets transmit power as a percentage — 100 is full power (100 W SSB/CW/FM, 25 W AM) |
| Set mic gain | "mic gain fifty", "microphone gain sixty" | Sets microphone gain, 0–100 |
| Speech processor | "processor off", "speech processor on", "compressor forty" | Off, on, or on at that compression level |
| Transmit | "start transmitting" / "transmit on"; "stop transmitting" / "go to receive" | Radio keys up once you say "confirm" (see below) / drops back to receive straight away |
| Split | "split on" / "enable split"; "split off" / "simplex" | Split operation toggles |
| Antenna tuner | "tuner on" / "antenna tuner on"; "tuner off" / "bypass tuner" | Puts the internal tuner in line or bypasses it |
| Auto-tune | "tune antenna" / "start tuner" / "match antenna" | Starts an auto-tune cycle. Say it again while one is running and it stops — the spoken confirmation says which of the two it did ("Tuning antenna" or "Stopping antenna tuner"). Starting a cycle needs a clear match (see below); stopping one does not. Note there is no bare "tune": that word belongs to "tune up" / "tune down" |
| Custom commands (macros) | "copy a to b" / "copy b to a" | Sends the CI-V command attached to that phrase. Those two ship as defaults; you can add your own for anything in the IC-7300's CI-V command set — see [Adding your own commands](#adding-your-own-commands) |
| IF filter width | "filter wider" / "filter narrower" | Moves the IF passband one step along the radio's own filter ladder and **speaks the new width in hertz** — "Filter narrower, 2400 hertz". The step size is the radio's, not a fixed number of hertz: 50 Hz below 500 Hz, 100 Hz above it, and 200 Hz in AM. It stops at the ends of the ladder rather than wrapping, and says so — at the narrowest setting, "filter narrower" answers **"Already at the narrowest, 50 hertz"** instead of repeating the ordinary read-back. In FM there is no adjustable width and IWC says so |
| Status read-back | "what frequency", "what mode", "what band" | IWC speaks the current value out loud — nothing is sent to the radio |
| Help | "help", "what can I say" | IWC speaks a short list of the available command categories |

> ℹ️ **Every voice command is now wired to the radio.** Earlier builds had two — band up/down and filter wider/narrower — that the speech engine recognised but that changed nothing on the radio; they spoke an "isn't available yet" message rather than a false confirmation. Both now work, and this section no longer has a second table.

A few notes on phrasing:

- **Spell out mode letters.** Say "U S B" (three letters), not "USB" as a word — the speech engine handles letter-by-letter spelling much more reliably for short acronyms.
- **Fractional frequencies are spoken digit-by-digit** after "point". "Fourteen point zero seven four" parses as 14.074, not "fourteen point seventy-four". Say "zero", not "oh": "oh" was taken out in v1.7.1-pre2 because the speech engine confused it with "two".
- **"megahertz" is optional.** Both "set frequency to fourteen point zero seven four megahertz" and "tune to fourteen point zero seven four" work — say it or skip it.
- **MHz only — no kHz.** The grammar recognises frequencies in whole-or-decimal **megahertz**, on HF, 6 m and 4 m, plus 144 to 148 MHz (2 m) and 430 to 450 MHz (70 cm) on radios that have them, such as the IC-9700 (*new in v1.7.1-pre1*). **Only whole MHz in or at the edge of an amateur band can be said**: 1, 2, 3, 4, 5, 7, 10, 14, 18, 21, 24, 28, 29, 50 to 54 and 70, plus 144 to 148 and 430 to 450 (*new in v1.7.1-pre2*). The speech engine mixes up "-teen" and "-ty" words (fifteen and fifty, thirteen and thirty), so the in-between MHz are left out: "tune to fifteen point two" isn't a command, and "fourteen" can't turn into "forty". For a frequency outside the ham bands, use the keyboard or the mouse. Whole megahertz can also be said digit by digit: "tune to one four point zero seven four" works as well as "tune to fourteen point zero seven four", and 2 m and 70 cm can be "one four four", "one forty four" or "one hundred and forty four". A voice pack saved by an older version gets the new words when IWC loads it; your own words are kept. It does **not** recognise kilohertz input. If you say something the grammar can't parse — e.g. "tune to thirty kilohertz" — the engine will fuzzy-match to the nearest valid phrase (perhaps "tune to three point eight") and act on that instead. **Listen to the spoken confirmation** that follows every command: it tells you exactly what got recognised, which is the safety net against misrecognition. For sub-MHz tuning (LF, MF, down to the IC-7300's 30 kHz lower limit), use the mouse or the keyboard-driven frequency display instead — see [Frequency tuning by keyboard or buttons](screen-readers.md#frequency-tuning-by-keyboard-or-buttons).
- **Levels come from a fixed list, not any number you like.** The controls that take a 0–100 level — AF gain, RF gain, squelch, NR, NB, TX power, mic gain, processor — recognise **zero, ten, twenty, twenty five, thirty, forty, fifty, sixty, seventy, seventy five, eighty, ninety** and **one hundred** (also "maximum" or "full"). A number that isn't in that list will be fuzzy-matched to the nearest one that is, so listen to the spoken confirmation. The full list per command is in the phrase editor, and you can add or remove values there.
- **Bands supported:** 160, 80, 60, 40, 30, 20, 17, 15, 12, 10, 6 and 4 metres, plus 2 m and 70 cm on a radio that tunes them (the IC-7100 and IC-9700). On a radio without them, "two metres" does nothing. The default frequency picked for each band is roughly the FT8 / digital hangout — adjust with a follow-up "set frequency to …" or "tune up" / "tune down".
- **"Fine step up" / "fine step down" are gone.** They were shortcuts for the microphone UP/DN keys on the Yaesu radio IWC grew out of, and CI-V has no equivalent command. "Tune up" / "tune down" with the step size set to 10 Hz does the same job. If you are upgrading, your saved phrase pack is replaced by the new defaults the first time you run this version — the noise-reduction and noise-blanker macros it carried are now proper commands with their own phrases, and the two would have competed for the same words. The previous pack is snapshotted into **Show version history** the next time you save.
- **The antenna-tuner commands were added later, and your saved pack keeps up.** If you already have a phrase pack — including a translated or customised one — the three tuner commands are added to it on first run of this version, in English, with everything you had left untouched. They show up in the phrase editor like any other command, so you can reword or translate them there.
- **Scots variants** are accepted where they're in the default phrase list — e.g. "tune tae fourteen point zero seven four" works the same as "tune to …". Add your own in the phrase editor ([Adding your own commands](#adding-your-own-commands)) for any command you like.

**After every command, IWC speaks a short confirmation** through the PC's default audio output:

- *"Move to fourteen point zero seven four megahertz, successful"* — for SetFrequency.
- *"Move to 20 metres, successful"* — for SetBand.
- *"Mode U S B, successful"* — for SetMode.
- *"Swap V F O, successful"* — for SwapVFO.
- *"Tune up, successful"* / *"Tune down, successful"* — for nudge.
- If the command was rejected (e.g. frequency out of range), the suffix is *"unsuccessful"* instead.

This is a primary accessibility feature: a partially-sighted operator can drive the radio without watching the screen and hear exactly what happened to each command. The confirmation also doubles as the safety net for misrecognition — if you said "tune to fourteen" but heard *"Move to eighteen megahertz, successful"*, the spoken readback tells you the engine misheard and you can issue the command again. Disable in **Settings → Voice Control → Speak confirmation after each voice command** if you find it chatty.

## Enabling voice control

1. Open **Settings** in the IWC top navbar.
2. Scroll to the **Voice Control** section.
3. Tick **Enable voice control**, then click **Save**.
4. **Restart IWC.** The speech engine is loaded once at startup; the toggle takes effect on the next launch.
5. Confirm the **Windows speech recognition pack for your active language** is installed. Open Windows → Settings → Time &amp; Language → Speech and check the installed-languages list. The active language defaults to English (United Kingdom) — if it isn't listed, install it from there (most UK Windows installs already have it). The **Active language** dropdown in the Voice Control section lets you switch to any other installed language pack (see [More languages](#more-languages)).
6. **Pick the microphone and speaker.** In the same Voice Control section, **Microphone** chooses which recording device the recogniser listens to and **Announcement speaker** chooses where the spoken confirmations play. Both take effect immediately, and neither changes your Windows defaults, so WSJT-X and other apps are undisturbed. Leave either on *Windows default* to follow the system setting.

   > ⚠️ **IC-7300 USB gotcha.** Connecting the IC-7300 by USB adds a **"USB Audio CODEC"** device to both the recording and playback lists, and Windows often makes it the default. If voice control is left on *Windows default* when that happens, it ends up "listening" to the radio's received audio instead of your microphone (so nothing you say is recognised), and the spoken confirmations get routed into the radio's USB input instead of your speakers. Picking your real microphone and speakers in the two dropdowns sidesteps this entirely.

   > **Windows "Voice Clarity" and other microphone enhancements.** IWC works with them on or off — the recogniser only needs a clean level, and IWC sets that itself. Clarity's noise suppression can help in a noisy shack but is tuned for calls and can soften consonants, so if you want to try it, use **Test this pack** ([Adding your own commands](#adding-your-own-commands)) with a few commands each way and keep whichever is rejected less. Whatever you choose, **don't toggle it while IWC is running** if you can help it: Windows re-initialises the microphone underneath the app, and the next press of the mic button spends a moment reopening it (you'll see *"stopped delivering audio — reopening it"* in the log) before it can listen.

7. **Teach Windows your voice. This is required, and takes about 15 minutes.** Windows' speech engine doesn't know your voice until you train it: the training wizard has you read sentences aloud and learns how you speak. Voice Control uses that engine, so without training it mishears words (fifteen as thirteen, for example) or isn't sure enough to act on them. Allow about 15 minutes to do it in one go. Use the microphone you'll use for Voice Control, in the room you'll use it in.

    - **Windows 11**: the wizard is still there, but Settings no longer links to it. Press **Win + R**, paste this line and press Enter:

     `C:\Windows\System32\Speech\SpeechUX\SpeechUXWiz.exe UserTraining`

     Or press **Win + R**, type `control /name Microsoft.SpeechRecognition` and press Enter, then click **Train your computer to better understand you**. If it asks you to set up the microphone first, do that.
    - **Windows 10, 8.1 and 7**: **Control Panel → Ease of Access → Speech Recognition → Train your computer to better understand you**.

   You can run it more than once; each run adds to what it has learned. A new microphone or a different room may need another run. When it's done, test your words on the **Voice Setup** page ([Voice Setup: test your words](#voice-setup-test-your-words)).

   **Mac and Linux**: Voice Control runs on the Windows host only, so there's nothing to train on a Mac. On a Mac or Linux host, Voice Control isn't available; it needs IWC running on a Windows PC.

After restart, you should see a **mic button on the Index page beside the VFO panel**, next to the band/mode controls. The Radio panel has a **VOICE** key next to **MONI** that does the same job ([Radio panel](../reference/radio-panel.md#radio-panel)). If you don't see either, jump to [Troubleshooting](#troubleshooting).

## Using the mic button

The mic button is a **press-and-hold** control — it doesn't latch. Hold it to listen, release to process. The **VOICE** key on the Radio panel works the same way.

1. **Press and hold** the mic button. The button colour changes to indicate the speech engine is listening.
2. **Speak the command clearly** at a normal volume.
3. **Release** the button. The engine processes what it heard.
4. If the phrase matched the grammar, the radio responds within a fraction of a second. The button returns to its idle colour.
5. Bold text under the button shows the **last phrase recognised** and which command it matched — useful for spotting misrecognitions ("set frequency to forty metres" instead of "go to forty metres", say).

**Right-click** the mic button, or the Radio panel's **VOICE** key, for the list of commands you can say. The **Voice Setup** link at the top of that list opens the page where you test each word with your own voice ([Voice Setup: test your words](#voice-setup-test-your-words)).

If you change your mind mid-phrase, just release the button without speaking. Nothing is sent to the radio unless a full grammar match is found.

**Low-confidence matches are rejected.** If you say something the engine isn't sure about — a phrase outside the grammar, background noise during PTT, an ambient TV in the room — the recognition is dropped rather than fitted to the closest rule. This stops random audio from accidentally firing a "set mode" or "go to band" command that would change the radio's state without you intending it. The "Last heard" hint under the mic button shows what the engine almost picked up; the Diagnostics block on the Settings page logs it as "Low-confidence match".

**Commands that transmit have to be confirmed.** The recogniser always picks its closest phrase, so ordinary speech can be taken for a command: in testing, the word "transmission" matched "transmit on" with a high score. So "transmit on" and the other transmit phrases, "tune antenna", and any custom macro that keys the radio never act straight away. You hear *"Are you sure?"* and the voice status shows that it's waiting. Say **"confirm"** within 6 seconds and the command runs. You can keep holding the button or let go and press it again. If you say any other command, or say nothing, the radio stays on receive and the transmit command is dropped. The question doesn't contain the word "confirm", so that the app can't hear itself through your speakers and answer its own question.

The transmit command and "confirm" must each score 0.85 or better, where other commands need 0.5. Below that the radio stays on receive, and if spoken confirmations are on you hear *"Not transmitting, not heard clearly"*. A distant or low-quality microphone may rarely reach 0.85: if so, those commands will need repeating, or use the button on screen. Commands that stop transmitting aren't affected: "stop transmitting" needs only the normal score and no "confirm", as does "tune antenna" while a tuning cycle is running.

The Settings page → Voice Control section has a **Diagnostics** block that shows the current state of the engine, the last phrase heard, the last intent matched, and any error message. Open it in another browser tab if you want a live view of what voice control is doing.

## Troubleshooting

**No mic button on the Index page.**

- Did you tick "Enable voice control" in Settings *and* restart IWC? The toggle only takes effect on next launch.
- The IC-7300 is a single-receiver radio, so there's one mic button beside the VFO panel — that's expected, not a fault.
- Open the Settings page → Voice Control → Diagnostics. If the **State** is anything other than `Idle`, there's an engine error — read the **Last error** line.
- If Diagnostics shows the active language's Windows speech pack isn't installed, install it (Windows → Settings → Time &amp; Language → Speech → Add a language) — see [Enabling voice control](#enabling-voice-control).

**Mic button is there but commands don't do anything.**

- Open the **Diagnostics page** (`http://localhost:8080/Diagnostics`), click the **Voice Control Log** button at the top, then click **Refresh**. This shows the recent voice events (start / stop / heard / rejected / dispatched) from today's log without you having to find or parse the raw log file. Click **Copy to clipboard** to grab them for a bug report.
- You should see `SAPI recogniser ready` shortly after IWC startup and a `Rejected (best alt: '…')` line for each unmatched press. The "best alt" is the engine's best guess at what you said — if it's wildly wrong, the mic itself may have a problem (try Windows Sound settings → Input → speak and see if the level meter responds).
- **Check the microphone.** If the `Rejected` line is empty or nonsense every time, the recogniser is probably listening to the wrong device — most often the IC-7300's **"USB Audio CODEC"**, which grabs the Windows default slot when you plug the radio in, so the engine is hearing the radio's receive audio, not you. Pick your real microphone in Settings → Voice Control → **Microphone** (see [Enabling voice control](#enabling-voice-control)).
- **No spoken confirmation?** If commands work but you hear nothing, the announcements are going to the wrong output (again, often the radio's "USB Audio CODEC") — pick your speakers/headset in Settings → Voice Control → **Announcement speaker**.
- If the log shows `Rejected (best alt: '<your phrase>')` and your phrase looks correct, the grammar wording isn't matching what you said. Try one of the alternative phrasings listed in [What you can say](#what-you-can-say), or open a [GitHub discussion](https://github.com/mm5agm/Icom_Web_Control/discussions/new?category=ideas) and propose a new phrasing.
- The raw log file lives at `%APPDATA%\MM5AGM\Icom Web Control\logs\iwc-YYYYMMDD.log` if you ever need the unfiltered version (e.g. CAT command traffic, SDR worker status, etc.), but the Diagnostics page is the right tool for voice-specific issues.

**"Tune up" doesn't seem to do much.**

- The step size is shown (and changeable) in the dropdown next to the mic button, default **10 kHz**. If it's set small (e.g. 1 Hz or 10 Hz) the movement can be easy to miss. Change it with the dropdown or by voice: "set step ten kilohertz". This is the same per-VFO step the spectrum mouse wheel uses ([Spectrum Display](../reference/spectrum.md#spectrum-display)), so setting it here changes the wheel too.
- If you need bigger jumps use "set frequency to …" or "go to … metres" instead.

**Speech engine works for a while then stops responding.**

- The usual cause is Windows re-initialising the microphone underneath the app — toggling Voice Clarity or another enhancement, a sample-rate change, or the mic being unplugged and plugged back. IWC notices on the next mic-button press and reopens the microphone itself (the log shows *"stopped delivering audio — reopening it"*), so press again and it should be back. If it isn't, check the **Microphone** dropdown in Settings still names your mic — after a re-plug Windows can renumber devices — and if it still won't respond, restart IWC and report it on GitHub with the log.

## Privacy

- All speech recognition happens **locally on your PC** through the Windows SAPI 5 engine. No audio is uploaded to Anthropic, Microsoft, Amazon, or anyone else.
- Recognised phrases are written to IWC's log file (`iwc-YYYYMMDD.log`) so that misrecognitions can be diagnosed. If that's a concern, set the log retention / rotation in Settings, or simply disable voice control when not in use.
- Nothing leaves the PC except the CI-V commands going to the radio over the serial port.

## Adding your own commands

The voice command grammar is **data, not code** — it lives at `%APPDATA%\MM5AGM\Icom Web Control\Grammars\<culture>\Commands.<culture>.json` and is edited live from **Settings → Voice Control → Voice Phrases**:

- **Voice Phrases editor.** Every command family from the [What you can say](#what-you-can-say) table is listed with its trigger phrases in an editable grid — add, remove, or reword phrases, one or more per row, comma-separated. **Save phrases** writes immediately and takes effect with no restart; **Validate** checks for empty/duplicate entries before you save; **Reset to defaults** restores the built-in English (UK) set.
- **Test this pack.** A dry-run tester — speak a command and see what's recognised without sending anything to the radio, useful for checking a reworded phrase actually matches before trusting it live. In the window, hold **Hold to speak**, say the command and let go; the **Trace** shows what was heard and how sure the recogniser was. **Dry run** is ticked when the Settings page loads. If you untick it, commands really go to the radio. A command that transmits shows **Say confirm** in the Trace and goes no further until you say "confirm", dry run or not.
- **Version history.** Every save (and every pack import) snapshots the previous version — up to the last 5 — so a bad edit or import can be undone from **Show version history**.
- **Export / import as a language pack.** **Export language pack** bundles the current phrases, a generated `.srgs` reference copy, and author/description metadata into `IWC-VoicePack-<culture>-vN.zip` — share it on the [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) group. **Preview import** lets you inspect another pack's contents before installing it.
- **Open user grammars folder** jumps straight to the `Grammars\` folder in Explorer if you'd rather hand-edit the JSON or inspect the generated `.srgs` file (a human-readable reference copy, not what the engine actually loads).
- **Custom Commands.** The one place you can add a command IWC has no built-in intent for. A row is a name, the phrases that trigger it, and the **CI-V command** to send, written as hex bytes — command, sub-command, data — exactly as they appear in the CI-V reference in the IC-7300 manual. `16 40 01;` is noise reduction on; chain commands with `;`, e.g. `16 40 01;16 22 01;` for NR on *and* NB on in one phrase. (NR and NB have built-in commands of their own now — the example is here because it shows the syntax, and because chaining is the thing only a custom command can do.) Spaces are optional (`164001;` is the same command). IWC adds the framing and the radio's address itself, so a Custom Command chooses *which* command is sent and nothing more. The Category column is free text — type a new name to start a new group.
- **Advanced mode** (off by default) allows a Custom Command to use any CI-V command, not just the command bytes the built-in Core Commands already send. The radio's power command (`18`) is one of the ones it unlocks — worth knowing before you turn it on, because over the IC-7300's USB CI-V link a power-off drops the serial port with it, and the radio can't then be switched back on remotely. Only enable Advanced mode if you trust the source of any pack you import.

If there's a particular command or phrasing you'd like added to the *built-in* defaults (as opposed to your own local edit), please file it as a GitHub issue or discussion.

## More languages

Only **English (UK)** ships as the built-in default, but the language pack system itself is already multi-language. An **English (US)** pack is also available — same commands and phrases as the UK default, with US spelling ("meters" instead of "metres"). Get it from `/voice-packs/IWC-VoicePack-en-US-v3.zip` on your running IWC instance and install it via **Preview import** below.

1. **The Windows speech pack for the target language must be installed** on the operator's PC (Windows → Settings → Time &amp; Language → Speech → Add a language). Microsoft ships full recognition packs for US English, French, German, Spanish, Italian, Japanese, Mandarin Chinese, Brazilian Portuguese and Australian English (the list shifts between Windows releases). Some languages only ship voice synthesis, not recognition — those can't be used for voice control regardless of what IWC does.
2. **A phrase pack for that culture.** The **Active language** dropdown in Settings → Voice Control lists every culture with an installed pack (a ✓ or ⚠ shows whether Windows also has a matching recogniser). Installing a new one means either importing a `IWC-VoicePack-<culture>-vN.zip` someone else has authored and shared (**Preview import** → **Install**), or hand-authoring `Commands.<culture>.json` and dropping it into `Grammars\<culture>\` via **Open user grammars folder** — the semantic keys (intent names, parameter vocab) stay identical to the English defaults, only the phrases change.
3. **Switching locale takes effect immediately** — no restart needed, unlike the initial enable toggle.

The **Voice Phrases editor** itself currently only edits the **en-GB** pack in place; editing an *installed non-English pack* through the same in-app grid isn't wired up yet — for now, translate by hand-editing that culture's JSON file directly, or ask a fluent speaker to export their pack after editing it locally. If you'd like a particular language prioritised for a built-in default, or want the editor to support editing other locales directly, please open a GitHub discussion or issue and mention it.

## Voice Setup: test your words

(*new in v1.7.1-pre2*)

**Voice Setup** shows every voice word as a big tile, so you can test each one with your own voice, your own mic and your own room. Open it from **Settings → Voice Control → Open Voice Setup**, from the link at the top of the voice command list (right-click a mic button or the Radio panel's **VOICE** key), or go to `/voice-setup`. Voice control must be turned on, and the Windows speech pack for the active language installed ([Enabling voice control](#enabling-voice-control)). **Teach Windows your voice first** ([Enabling voice control](#enabling-voice-control), step 7): untrained, most number words fail.

**Nothing is sent to the radio from this page.** It only listens and shows what it heard, so it's safe to test any word.

**Testing a word**

1. Click (or tab to and press Space on) a tile. A big **Say "fourteen"** appears, with a beep.
2. Say the word. You get three tries in a row, each up to 8 seconds. After each one the screen shows **✓ Heard**, **✗ Not heard**, **~ Nearly**, or the word it heard instead.
3. The tile then shows the result:
    - **Green ✓ Works**: all three tries were heard, and none was heard as a different word.
    - **Red ✗ Not heard**: at least one try was missed, or heard as another word. If it heard another word, the tile shows it ("heard: forty").
    - **Orange ~ Nearly**: the speech engine's best guess was the right word, but it wasn't sure enough to act on it (the tile shows how sure, for example "nearly (35%)"). Live voice control would ignore a try like that. Say the word a little more clearly or closer to the mic, or train Windows to your voice (below).
    - **Orange, Not tested**: not tried yet with this mic and language.

   The three dots on a tile are the last three tries: green for heard, orange for nearly, red for missed.

Each try is heard against all the words in the group, not just the one on the tile. That's how a near miss shows up: if you say "fourteen" and it hears "forty", you know those two sound too alike for this mic.

**The groups**

- **Numbers**: the words every frequency is made of: the whole MHz you can say (only those in the ham bands your radio tunes, see [What you can say](#what-you-can-say): no 144 or 430 MHz words on the IC-7300MK2), the digit words after the point ("zero" to "nine"), the decimal word ("point"), "megahertz" and the start words ("tune to"). "Twenty one" has no tile of its own: once "twenty" and "one" work, it does too.
- **Whole frequencies**: a few full frequencies said in one go, such as "tune to fourteen point zero seven four megahertz". Words that work alone can still fail in a run. If one fails, check the red Numbers tiles first. 2 m and 70 cm examples appear only on radios that tune those bands.
- **Modes**: one tile per mode word, in the same order as the mode list on the main page. Each tile is headed with the mode as the list names it (**DATA-U**, **RTTY-L**, **CW-L**), with the word to say underneath, such as "data upper" or "ritty". A mode with two words has two tiles. **WFM** appears only on the IC-7100, and **DV** on the IC-7100 and IC-9700.
- **Bands**: the words for each band, and the start word. Bands your radio can't tune are left out: "two metres" and "seventy centimetres" show only on a radio with 2 m and 70 cm, such as the IC-7100 or IC-9700. The IC-9700 has no HF, so its band tiles are 2 m and 70 cm only.

The tiles come from the active voice pack, so if you change a phrase in the **Voice Phrases** editor, or switch language, the tiles change too.

**The bar under the tiles**

- **Back** and **Next** move between pages. **Page 2 of 4** says where you are.
- **Test this page** tests every tile on the page that isn't green, one after another, so a switch user doesn't need to pick each tile. When the whole page is green it tests them all again. **Stop testing** (or **Stop** on the big panel, or Esc) stops after the current try; a word stopped part-way isn't saved.
- **Grid size** sets the number of columns and rows, each 1 to 6. 3 × 3 suits a tablet across the room; 5 × 5 suits a big monitor. The word text grows and shrinks with the tiles, and the page tells you if it's getting too small to read. The size is saved with your settings.
- **Hear tries** plays back what the speech engine heard on a tile's last try. Tap **Back to testing** when done.
- **Not for me** is for words you'll never say. Tap it, then tap each tile you won't use, such as "one seven metres" if you always say "seventeen metres". The tile goes, and the word leaves your voice words, so the speech engine stops listening for it and can't mishear something else as it. Tap **Back to testing** when done. See **Words you won't say** below.
- **Undo** brings back the last tile you hid, and its words.
- **Show hidden (3)** brings back every hidden tile and its words (tap twice to confirm).
- **Clear results** wipes the results for this language and mic (tap twice to confirm). Your voice words are not changed.

**Words you won't say**

You only need to test the words you'll use. **Not for me** takes a word out of your voice words only where something else still says the same thing, so every mode, band and frequency can always be said:

- **Modes and Bands**: the word leaves your voice words, unless it's the only word for that mode or band, or the only start word. Then the tile is only hidden, and a message says why.
- **Numbers**: the digit words, "point" and "megahertz" are in every frequency, so those tiles are only hidden. Other number words leave the frequency names that use them, where the number keeps another name: hiding "hundred" takes out "one hundred and forty four" but keeps "one forty four".
- **Whole frequencies**: only hidden.

Hidden tiles are kept per language, in `%APPDATA%\MM5AGM\Icom Web Control\Voice\setup-hidden.json`. To bring a word back by hand, add it again in the **Voice Phrases** editor.

Results are kept per language and per microphone, in `%APPDATA%\MM5AGM\Icom Web Control\Voice\setup-progress.json`, so a new mic starts a fresh set. No recordings are kept.

**If a word keeps failing**, try it a little louder or closer to the mic, or try a quieter room. You can add other words for it in the **Voice Phrases** editor (for example "niner" for nine) and test those. A later version will suggest other words on the page itself.

**If words still come up ~ Nearly or Not heard**, run the Windows voice training again ([Enabling voice control](#enabling-voice-control), step 7). Each run adds to what it has learned. Then test the failed words again here.
