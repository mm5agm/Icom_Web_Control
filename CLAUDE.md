# CLAUDE.md

Guidance for Claude Code (claude.ai/code) when working in this repository.

> ## ⭐ START HERE
>
> **Icom Web Control (IWC)** is a browser-based control and monitoring interface
> for the **Icom IC-7300 MkII** over CI-V. It is a sibling of, and was cloned
> from, [Yaesu Web Control (YWC)](https://github.com/mm5agm/Yaesu_Web_Control) —
> but the carve is **done**: the Yaesu CAT layer is gone, replaced by a CI-V
> stack behind a protocol-free `IRadioController` seam.
>
> **v1.0.0 shipped on 2026-08-01** and controls the radio end-to-end. This is a
> working application, not scaffolding.
>
> - **Radio:** IC-7300 MkII, CI-V over the USB Type-C "Serial A" port.
>   Default **COM8, 19200 8N1**, radio address **B6** (`94` on the original
>   IC-7300), controller address **E0**. Manuals are in `docs/manuals/`
>   (local, git-ignored).
> - **Voice control is a required feature**, not optional — it exists for
>   partially-sighted operators. Treat regressions in it as release blockers.
> - **Separate repo from YWC** (`origin` = `mm5agm/Icom_Web_Control`). Keep YWC
>   concerns out of here and vice-versa. Where a comment still says "Yaesu", it
>   is almost always explaining *why the Icom code differs* — read before
>   "fixing".
> - **Roadmap:** [`docs/design/iwc-clone-split-plan.md`](docs/design/iwc-clone-split-plan.md).
>   Phases 0–5 are built (carve → CI-V transport → command roadmap → parity →
>   pseudo-dual receiver). Phase 6 (CW decode), Phase 7 (skins) and Phase 8
>   (settings backup/restore over CI-V) are open.

---

---

## Shared code lives in Radio_Web_Control_Core. This is a hard rule.

`core/` is a **git subtree** of
[Radio_Web_Control_Core](https://github.com/mm5agm/Radio_Web_Control_Core),
shared with Yaesu Web Control. It is not a vendored copy and it is not a snapshot.

**If code is radio-agnostic, it belongs in `core/`.** Not in this repo's own
tree "for now", not "until it settles", not "until the other app needs it".
The exception is code that genuinely cannot be shared - see the table.

**One exception, for now: Docker, macOS and Linux / Raspberry Pi host code.**
Colin's decision, 2026-11-05. That code stays in this repo's own tree until
Fabio has tested it and approved it on issue #111. It then moves to `core/`
together with YWC's matching code, and this paragraph is removed. Keep each such
file free of anything Icom-specific so the move is simple, and list it here with
the YWC commit it was copied from. IC-7100 tables and CI-V stay here for good,
like every other radio's. Waiting to move: nothing yet.

This rule exists because it was broken. The whole CW decoder - six services and
five test files - was authored inside `core/` and then sat in one branch of one
repo for weeks with no second copy anywhere, and the reader panel was written
straight into `wwwroot/js/ui/` where the other app could never see it. Nobody
decided that; it just never got pushed.

### Does it belong in core?

| goes in `core/` | stays in this repo |
|---|---|
| Signal processing, decoders, DSP | CAT / CI-V framing and addressing |
| Data models exchanged with other tools (ADIF, DX spots) | Anything reading a radio-specific register or code |
| Pure algorithms with no radio in them | Per-radio lookup tables and calibration numbers |
| Browser modules that only talk to an HTTP API | Anything touching this app's DI, hubs or Razor pages |
| Tests for all of the above | Tests for this app's own wiring |

The seam is the radio. `CwDecoderEngine` takes samples and a pitch, so it is
core. `YaesuIfWidth` maps a Yaesu SH code to Hz, so it is not - and Icom's
widths are a formula rather than a table, which is the proof that it never
could have been.

A shared browser module goes in `core/js/<area>/`. The `CopySharedCoreJs`
target copies `core\js\**\*.js` into `wwwroot\js\` preserving the subdirectory,
so `core/js/cw/x.js` is served at `/js/cw/x.js` with **no csproj change**. That
target also writes the `.gitignore` for what it generated, so the copies never
need a hand-written ignore rule either.

**Moving a JS file *into* `core/js/` can silently delete someone's work.** The
moment it moves, its old `wwwroot/js/...` path becomes a generated, gitignored
build artefact. Any branch still modifying that path then merges as
**modify/delete** - and resolving that as a delete, which is the tempting
reading now that the path is generated, drops the branch's change with no
conflict marker, no build error and nothing in the diff to notice. Before
moving a file into `core/js/`, run `gh pr list` and check for open PRs
touching it; if there are any, fold their changes into the `core/` copy first
and say so in the commit. This happened on 2026-08-27 in the other app, with
`audio-playback.js` and PR #112.

C# under `core/` is excluded from this project's compile globs
(`<Compile Remove="core\**" />` and friends) and consumed as a project
reference. That exclusion is mandatory - the Web SDK globs `**/*.cs`.

### The workflow, and the step that gets forgotten

Authoring happens **inside `core/` in whichever app you are working in**. The
push up to Radio_Web_Control_Core is a **separate command**, and it is the one
that gets missed.

```powershell
./scripts/core-sync.ps1 -Check   # is anything owed upstream?
./scripts/core-sync.ps1 -Push    # send core/ commits up (pulls first)
./scripts/core-sync.ps1 -Pull    # bring the sibling's core work down
```

`-Push` refuses on a dirty tree, because only committed content is sent and
uncommitted `core/` work would silently be left behind. It merges core main
into `core/`, then sends `core/` up as one commit on top of core main, naming
the app commits it carries. Seconds; it does not use `git subtree split`.

### Claude: your standing instructions

1. Before writing any new file, ask whether it is radio-agnostic. If it is, it
   goes under `core/`. Say so at the time rather than moving it later.
2. **Run `./scripts/core-sync.ps1 -Check` at the end of any session in which
   anything under `core/` changed.** Do not wait to be asked. The point of this
   rule is that Colin does not have to remember it.
3. If `-Check` reports work owed upstream, **push it without asking.** Colin
   gave standing authorisation for this on 2026-08-26, in as many words:
   *"I want ALL shared code to be in Radio_Web_Control_Core without me having
   to remember to specifically ask for that to happen."*
4. **This authorisation is narrow.** It covers pushing `core/` to
   Radio_Web_Control_Core and nothing else. Pushing this repo to its own
   origin, tagging, releasing and opening PRs all still need Colin's explicit
   word, as before.
5. After a successful `-Push`, run `-Pull` in Yaesu Web Control so both carry the
   same core. A push that only one app has is half a job.


### Claude: the connected radio - change anything, never transmit

Colin gave standing permission on 2026-10-22 for Claude to change any receive
or operating setting on the connected radio while testing, through the running
IWC (its API, its pages or the UI tests): frequency, band, mode, VFO, split,
filters and widths, PBT, AGC, NR/NB/notch, preamp and attenuator, AF/RF/SQL,
RIT, scope span and mode, memory recall, and stored levels such as RF power,
mic gain and compressor. Restore what you changed when you finish, and say what
you changed.

**Never transmit.** No exceptions, and not to "just check" something. That rules
out:

- `/api/cat/tx` (PTT), `/api/cat/atu/tune` (the tuner keys the radio),
  `/api/cat/cw/send` and `/api/cat/cw/messages` playback, voice macros or
  anything else that plays audio into the transmitter, and switching VOX on;
- raw CI-V that keys the radio: `1C 00` (TX), `1C 01` (tuner), `17` (send CW),
  `28` (voice TX), sent through `SendRawCommandAsync` or anything else;
- WSJT-X or any other program's TX path through IWC.

Also leave alone: `/api/cat/radiopower` (do not switch the radio off), and
writing or clearing memory channels (ask first). Choosing the TX VFO or split
is fine; it does not transmit. If you are not sure whether something keys the
radio, do not do it: ask Colin.


## Architecture Rules

Before making changes, read `.claude/rules.md` and `.claude/project-overview.md`.
They are non-negotiable and override default behaviour.

---

## Build & Run

**Targets:** .NET 10. `net10.0-windows` is what ships: x64, `OutputType=WinExe`,
`UseWindowsForms=true`, a WinForms host process running Kestrel. `net10.0` is the
Linux and macOS build, under test and not released: radio control only, no audio,
no Voice, and nothing there raises DTR or opens a port by itself until the lines
have been measured. See `docs/ic7100-cross-platform-plan.md`.

With two targets, `run` and `publish` have to name one:

```bash
dotnet build Icom_Web_Control.csproj -f net10.0-windows
dotnet run --project Icom_Web_Control.csproj -f net10.0-windows   # WinForms host + Kestrel on http://0.0.0.0:8080
dotnet publish -f net10.0-windows -c Release -r win-x64 --self-contained
```

There are **no automated tests** — `Tests/test-api.ps1` is a manual API-poking
script, not a suite. Verification is manual, in the browser at
`http://localhost:8080`, against the radio. When a change is protocol-level,
say so and let Colin bench-check it; do not report CI-V behaviour as verified
on the strength of a build succeeding.

User data lives in `%APPDATA%\MM5AGM\Icom Web Control\`:
`appsettings.user.json`, `radio_state.json`, `memories.json`,
`memory-banks.json`, `voice-phrases.json`, `logs\iwc-YYYYMMDD.log`.

---

## Release Process

Before releasing, bump the version in **all three** files — five sites in total:

- `Models/AppVersion.cs` — `Current` (and `ReleaseDate`)
- `installer.nsi` — `!define VERSION`
- `Icom_Web_Control.csproj` — `<Version>`, `<FileVersion>`, `<AssemblyVersion>`
  (the last two are four-part: `X.Y.Z.0`)

The csproj is easy to forget — it shipped on 1.0.2 through the whole v1.0.3
release. `finish-release.ps1` now refuses to run unless all five agree.

**Then update the documentation — mandatory, pre-releases included. See rules 13
and 14 in `.claude/rules.md`.**

- `RELEASE_HISTORY.md` — add the release-notes entry at the top, pre-releases
  included. `finish-release.ps1` lifts the notes from there into the GitHub release.
- `README.md` — **for a full release only**, never a pre-release, bump the
  download badge and replace the short summary and link under `## Release notes`.
  The notes themselves stay out of the README, so it stays short.
- The manual (`manual/`, never the `USER_MANUAL.md` stub) — bring every section the release touches in line with what
  the app now does, and re-capture any screenshot the change makes wrong.

`.\scripts\check-manual-links.ps1` checks all three for links that go nowhere
(an anchor with no heading, a missing file or picture, a bad anchor in another
.md) and for manual sections missing from the contents. `finish-release.ps1`
refuses to release while it fails, and the CI `test` job runs it on every PR.
Run it after any doc edit.

Do not start the git steps until both documents are done. The script helps with
the mechanical half — it rewrites the version strings in both documents, and
the download badge on a full release — but it refuses to release at all unless
you have written the `RELEASE_HISTORY.md` entry yourself, and it can only
*warn* that the manual looks stale, never judge whether a section is right.

```powershell
git add -A
git commit -m "Release vX.Y.Z: ..."
git checkout main
git merge develop --no-ff -m "Release vX.Y.Z"
git tag vX.Y.Z
git checkout develop
git push origin develop; git push origin main; git push origin vX.Y.Z
gh release create vX.Y.Z --title "vX.Y.Z" --notes "See RELEASE_HISTORY.md for full release notes."
```

**The `gh release create` step is required** — the build workflow triggers on
`release: [created]`, not on a tag push.

`.\scripts\finish-release.ps1 -Version vX.Y.Z` does all of the above, with the
version and documentation checks in front of it, and stops before tagging if
anything is wrong. Prefer it to the raw commands: run by hand, the merge can
conflict and leave `main` unmerged while the tag and release go out anyway,
which is exactly how v1.0.3 first shipped v1.0.0's code.

**Do not use `.\scripts\create-release.ps1`.** It is an older route to the same
place, it has none of those checks, and it generates release notes from git log.

**Install the hooks in every clone.** `.githooks/pre-push` refuses to push
`main` anything that is neither a release merge (a commit whose subject is
`Release vX.Y.Z`, which is what `finish-release.ps1` makes) nor a
documentation-only change (`README.md`, `RELEASE_HISTORY.md`, `manual/`, `docs/`,
`pictures/`, which is how manual and README corrections have always reached
`main` between releases). That guard was missing on 2026-09-19, when a
mistyped `cd` ran this repo's docs merge in YWC instead and pushed 31
unreleased commits to that repo's `main` -- branch protection permitted it,
because the push was a fast-forward, and then refused the force-push that
would have undone it. Hooks are not cloned, so each working copy needs it
switched on once:

```powershell
git config core.hooksPath .githooks
```

Override with `git push --no-verify` when you genuinely mean it.

---

## Backend Architecture

### The `IRadioController` seam — the one rule that matters most

`Services/IRadioController.cs` is the semantic seam IWC introduced and YWC
lacked. **Everything above it speaks radio concepts** — frequency in Hz, mode
as a display string ("USB", "CW-U"), S-meter units — and knows nothing about
the wire protocol. That includes `CatController` (touch UI), `IntentDispatcher`
(voice), `RigctldServer` (Hamlib/WSJT-X) and the Razor pages.

**Exactly one class below the seam emits bytes:**

- `CivRadioController` — the real one (~2,200 lines: connect, poll loop, all
  commands, scope assembly, pseudo-dual routing).
- `StubRadioController` — canned values, no hardware. Selected in `Program.cs`
  when no radio is configured, so the UI is developable without the rig.

The seam's **only** raw-bytes escape hatch is
`SendRawCommandAsync(IReadOnlyList<byte>)`, and it exists for user-defined
voice macros alone. It takes a command *body*; `CivRadioController` still
applies framing and addressing, so a shared phrase pack can neither forge a
radio address nor split a frame. **Anything else that wants to talk to the
radio gets a semantic member on the interface instead.**

### Service map

```
CivBusService (ICivClient) — owns the serial port
  ├─ binary reads via SerialPort.Read (never ReadExisting — it would corrupt
  │  the 0x00–0xFF payload as text)
  ├─ drops the CI-V bus echo (frames addressed To the radio, not To us)
  └─ DTR/RTS left de-asserted — on Icom's Serial A those lines can be PTT
       │
       ├─ CivFrameBuffer  — reassembles FE FE … FD frames from the byte stream
       ├─ CivFrame        — encode/decode, BCD helpers
       └─ CivScopeAssembler — concatenates 27 00 waveform segments into one
                              475-point sweep (BinCount = 475)

CivRadioController (IRadioController, IHostedService)
  ├─ poll loop: 150 ms (~6–7 Hz), backing off to 280 ms while the scope
  │  streams — the scope and the meters share one 19200-baud bus, so polling
  │  slower is how the trace stays smooth. Mode every 3rd loop, split every 4th.
  ├─ RadioStateService → SignalR (RadioHub) → browser
  └─ RadioStatePersistenceService → radio_state.json

RigctldServer (IHostedService)       — rigctld TCP for WSJT-X, Log4OM, etc.
WsjtxUdpService (IHostedService)     — WSJT-X UDP status/QSO feed
DxClusterService (IHostedService)    — cluster telnet feed → DX spot overlay
VoiceControlService (IHostedService) — SAPI recognition → IntentDispatcher
SystemTrayService (IHostedService)

CW reader — four singletons, no hosted service (nothing runs until the
operator presses Start):
  WaveInCwAudioSource   — one WinMM recording device → 480-sample frames
  CwReaderService       — drives Core's CwDecoderEngine, holds the text
  CwReaderModeService   — saves/applies/restores mode + IF width + APF
  CwQsoLogService       — suggests a QSO from the copy, writes iwc-log.adi
```

There is **no SDR subsystem**. The spectrum comes from the radio's own scope
over CI-V. `Services/Sdr/`, `Workers/Yaesu_Sdr_Worker/` and the SDRplay P/Invoke
layer were dropped in the carve; only the *names* survive on the wire (see
below), because renaming them would have churned the frontend for nothing.

### SignalR

One hub, `RadioHub` at `/radioHub`. Messages:

| Message | Payload |
|---|---|
| `RadioStateUpdate` | `{ property, value }` — all CAT state; routed by `property` in `ws-update-pipeline.js` |
| `SpectrumUpdate` | `{ sdrId, bins, centreHz, spanHz, mode }` — `sdrId` is `"A"` or `"B"` |
| `SdrStatus` | `{ sdrId, status }` — `streaming` / `outofrange` / `disconnected` / `unconfigured` |
| `VoiceStatusUpdate` | voice recogniser state |
| `InitializationStatus` | start-up overlay text |

`sdrId` and `SdrStatus` are **inherited names for the scope panels**, not SDR
hardware. `RadioHub.OnConnectedAsync` replays a full state snapshot to the
joining client and asks the controller to re-announce scope status, so a second
tab or another computer gets a populated UI immediately.

The hub also owns app lifetime: the main page heartbeats every 5 s, and when
the last heartbeating tab closes the app stops after a 30 s grace period.

### Spectrum over CI-V, and the pseudo-dual receiver

The IC-7300 has **one receiver and one scope**. `CivRadioController` broadcasts
each 475-bin sweep as `SpectrumUpdate`:

- **Normal:** one sweep → `sdrId: "A"`.
- **Pseudo-dual on, same band:** the Centre-mode sweep feeds the panel for the
  operating VFO; a window cropped around the watch VFO feeds the other. No extra
  CI-V, no scope-mode churn, and the audio VFO never moves.
- **Watch VFO outside the sweep:** that panel reports `outofrange` ("Off-screen").
- **Cross-band peek (opt-in):** the loop briefly retunes the receiver, routes the
  whole sweep to the watch panel, and dips audio ~0.4 s.

Scope on/off is `27 10` / `27 11`; a manual scope-off is honoured across
reconnects (`_operatorScopeOff`) so the app never switches it back on unasked.

**Refine** averages the sweeps before they are broadcast: core
`SpectrumRefiner` (per-bin EMA that follows the centre in whole bins and resets
on a new span, bin count, or a jump of over half a span). `CivRadioController`
runs two: `_refinePrimary` on every normal sweep, **before** the pseudo-dual
crop is cut (so the watch panel's crop is refined too), and `_refinePeek` on
cross-band peek sweeps, so a peek never resets the primary average. The scope
probe sees raw sweeps. The step is one setting, `ScopeRefineLevel` (index into
`ScopeRefine.Weights` = 1, .75, .6, .5, .4, .3; default 3), re-read on the slow
poll, served by `ScopeRefineController` at `/api/sdr/refine` (same route and
shape as YWC's; `sdrId` accepted and ignored). Every page that draws the
spectrum must carry the control from core `js/radio-panel/spectrum-refine.js`;
`RefineEveryViewTests` fails otherwise. Design note:
[core/docs/design/spectrum-refine.md](core/docs/design/spectrum-refine.md).

### Settings

`SettingsService` uses read-modify-write on `appsettings.user.json`.

**`Settings.cshtml.cs` gotcha:** `<Nullable>enable</Nullable>` puts an implicit
`[Required]` on every non-nullable string, which silently blocks saving an
*empty* value. Any setting where empty means "feature off" therefore needs a
`ModelState.Remove("Settings.X")` **before** `ModelState.IsValid`. Currently:
`DxClusterHost`, `DxClusterLoginCallsign`, `DxClusterPostLoginCommands`,
`TxToggleKey`. Add to that list when adding an optional string setting.

---

### CW reader — the decoder is shared, the capture and the radio are not

`core/Services/Cw/` (`CwDecoderEngine`, `CwToneDetector`, `CwElementDecoder`,
`CwZeroIn`, `CwQsoFields`, `CwTranscriptWriter`, `MorseTable`) and
`core/js/cw/` are shared with YWC and were reused **unchanged** — not one line
had to move to serve a second brand of radio. What is IWC-local is only the
wiring:

- **`Services/Cw/WaveInCwAudioSource`** — IWC has no audio subsystem at all
  (no `Services/Audio/`, no Remote Audio), so the reader opens a WinMM
  recording device directly via NAudio, which is already referenced for the
  voice output. Three non-obvious details: devices are stored **by name, not
  index** (WinMM renumbers on any USB plug/unplug); WinMM truncates names at
  **31 characters** (`MAXPNAMELEN`), hence the truncated-name fallback in
  `CwAudioDevices.IndexFor`; and a WinMM buffer is **not** a multiple of 480
  samples, so the carry buffer is load-bearing — without it the remainder is
  dropped from every buffer, a steady silent loss that looks exactly like a
  decoder that cannot copy. The bounded channel uses the
  `Channel.CreateBounded(options, itemDropped)` overload for the same reason:
  `DropOldest` discards silently, so that callback is the only way the status
  line can ever say frames were lost.
- **`Services/Cw/CwReaderModeService`** — CW mode, a narrow filter, APF, and
  the restore. **It contains no lookup table**, because
  `IRadioController.SetIfFilterWidthHzAsync` takes Hz and snaps internally,
  and `RadioStateService.CwPitch` is already Hz. YWC's equivalent is a page of
  per-model `SH` codes. **This is the proof that `YaesuIfWidth` could never
  have moved into `core/`:** the two radios do not have different numbers,
  one has numbers and the other has a formula. Order is mode → width → APF and
  is not cosmetic (both width and APF are per-mode). APF asks for **MID (2),
  not NAR** — NAR is ~80 Hz on SHARP and a 20 wpm dit's keying sidebands run
  to roughly ±17 Hz.
- **`POST /api/cw/zin`** — software zero-in. The IC-7300 has no `ZI`
  equivalent, so `CwZeroIn` computes the offset (in `core/` precisely so both
  apps agree about the sign) and the controller sets the frequency. Reads the
  VFO back rather than trusting the cache.
- **The reader UI** is the shared Core panel hosted from `Pages/Index.cshtml`;
  the dialog markup and the ZIN button are IWC-local.

**Reader Mode state lives on the server, deliberately.** Three fetch calls from
the browser work right up until the operator reloads the page, at which point
the record of what their filter used to be is gone with the tab and they are
left at 250 Hz with APF ringing and nothing to press. `CwReaderModeService`
**must stay a singleton** for the same reason.

**The tie-break differs from YWC's on purpose.** YWC breaks an exact width tie
wider; `FilterWidthCodec.HzToCode` here scans ascending keeping the first
match, so it breaks a tie narrower. It only bites at 275 Hz, and the Icom CW
ladder is 50 Hz steps to 500 Hz so every offered width is an exact rung.
Do not "fix" it — it would move the CI-V API's snapping and the width nudge
with it.

**Reader Mode and ZIN are protocol-level and have never seen an antenna.**
They write mode, `SH`-equivalent width, APF and frequency to the operator's
radio. A green build says nothing about them. See
`docs/design/cw-reader-plan.md` §4.17 in YWC for what has to be checked.

## Frontend Architecture

### Module map (`wwwroot/js/`)

```
websocket/
  ws-connection.js        — SignalR transport only
  ws-update-pipeline.js   — routes { property, value } to registered handlers

calibration/
  calibration-engine.js   — pure functions, no DOM, no side effects
  calibration-tables.js   — single source of truth for all scaling tables
  Ic7300Calibration.js

guages/                   — (sic: the folder name is misspelt; leave it alone
  gauge.js                   unless deliberately renaming — it is referenced by
  gaugeFactory.js            path in every importing module)
  meter-gauge.js
  meter-panel.js          — owns all meter DOM and canvas rendering
  smeter-history-panel.js
  update-engine.js        — performs gauge updates

orchestrators/
  Ic7300Meters.js         — wires websocket → calibration → MeterPanel; no logic of its own

sdr/
  sdr-spectrum-pipeline.js — SignalR transport for spectrum; no DOM
  spectrum-panel.js        — owns the spectrum canvas; DOM access intentional here

ui/
  site.js, meter-formatters.js, band-plan.js, a11y-labels.js, voice-control.js,
  memories.js, dx-spots-panel.js, freq-keyboard.js, calibration-editor.js,
  ic7300-if-width.js

cw/                       — GENERATED. Lives in core/js/cw/ and is copied here
  cw-reader-panel.js         by the CopySharedCoreJs target. Edit the core/ copy;
  cw-qso-form.js             the wwwroot one is a gitignored build artefact.
  cw-spectrum.js, cw-phasor.js, cw-tokens.js
```

### Value flow (strict — never bypass or reorder)

```
SignalR RadioStateUpdate
  → WsUpdatePipeline (route by property)
  → calibration-engine (pure transform)
  → Ic7300Meters (orchestrate)
  → MeterPanel.update()
  → gaugeFactory / update-engine
  → canvas
```

### Spectrum panels

`SdrSpectrumPipeline` opens its own SignalR connection and keeps per-`sdrId`
handler maps, dispatching `SpectrumUpdate` / `SdrStatus` to whichever
`SpectrumPanel` registered for that id. It also carries `FrequencyA`,
`FrequencyB`, `DxSpot`, `DxClusterStatus` and `DxAlert`.

`SpectrumPanel` takes a `vfo` ("A"/"B") in its constructor, which decides which
`/api/cat/frequency/{a|b}` endpoint click- and wheel-tune hit and which
`window.setMode('A'|'B', mode)` follows a click. Each panel tracks its own
`_vfoHz` from the matching frequency update.

`Pages/Index.cshtml` lays out `spectrumContainerA` / `spectrumContainerB` with
Stacked / Side-by-side and VFO A / VFO B / Both toggles (both persisted in
`localStorage`, both hidden unless two panels are showing). The outer container
hides itself when no scope source is configured.

**`Pages/Index.cshtml` is ~4,500 lines** — markup plus the page's own script
block. Most spectrum-control wiring lives there rather than in a module. That is
a known wart; prefer extending an existing block over adding a new global.

### Razor pages

`Index` (main control panel; `RadioState` exposes `RadioStateService` for
server-rendered initial values), `Settings`, `Diagnostics`, `Labels`
(accessibility label overrides), `Calibration`, `About`, `Memories`.

---

## Key Domain Facts

- **IC-7300 MkII:** single receiver, HF + 6 m (+ 4 m in EU). Up to **100 W**
  (25 W AM). Frequencies are **always Hz** in this codebase.
- **Scope:** CI-V `27 00` waveform, **475 points** per sweep, assembled from
  segments by `CivScopeAssembler`. Span is set with `27 15`; the eight UI
  buttons are ± half-widths, ±2.5 kHz … ±500 kHz.
- **CI-V is a bus.** The radio echoes our own transmission back before replying;
  echo frames are addressed to the radio, real replies to us.
- **Trusted voice-macro command set:** `05 06 07 0F 11 14 16 17 1A 1C 25 26 27`.
  `18` (power) is deliberately excluded — over USB CI-V a power-off drops the
  serial port with it, leaving nothing able to switch the radio back on.
  Advanced Mode bypasses the set entirely.
- **S-meter:** 0–255 raw → S0 to S9+60 dB via the calibration tables.
- **Poll rate:** ~6–7 Hz, dropping to ~3–4 Hz while the scope streams.

---

## Known dead / stale code

Do not treat these as authoritative when reading the codebase:

- `Pages/Labels.cshtml` advertises **28 keys no element carries** — the whole
  `controls.*` group (TX power, mic gain, AF gain, IF shift, AGC, NR, NB,
  notch, and the Yaesu-only IPO / roofing / antenna entries), plus
  `vfo.*.up/down/mode`, `meters.temp` and `spectrum.display`. Labels are bound
  strictly by `data-a11y-key`, and those elements have none, so editing those
  rows does nothing. The real controls need the attribute adding before the
  rows mean anything — worth doing, since voice/screen-reader support is a
  release blocker here.
- `bin/`, `obj/` and `Workers/Yaesu_Sdr_Worker/obj/` still hold
  `Yaesu_Web_Control.*` artefacts from before the rebrand. Git-ignored;
  `dotnet clean` clears them.

Cleared in the 2026-08-04 sweep, so do **not** go looking for them: the VC Tune
preselector UI and its `site.js` driver (a Yaesu-only control whose API
endpoints the carve had already removed), `scripts/collect-soapy-deps.ps1`,
`Yaesu_Web_Control.slnx`, the "No SDR" / "No SoapySDR" badge strings, and the
root `Plan.md` / `docs/VoiceControl/v1-plan.md` (both pure YWC planning docs
full of Yaesu CAT commands).

Cleared in the follow-up `CatController` sweep, likewise gone for good:
`ICatClient` / `NullCatClient` and the `_catClient` field (every call site is
now on the seam), `EnsureConnectedAsync` / `GetMainVfoAsync`, the contour and
IF-shift endpoints, the `/api/cat/ifwidth` pair (superseded by
`/api/radio/ifwidth`), the per-VFO antenna selector end-to-end (markup,
`setAntenna`, `RadioCapabilities.HasAntennaSelector`), and the dead
roofing-filter JS. **`CatController.cs` no longer contains a Yaesu code path.**
Where it still says "Yaesu", it is explaining why the Icom code differs.

Yaesu residue does survive elsewhere in comments and inherited names —
`CalibrationStorage.cs`, `RadioStateService.cs` NR notes, `AppMemory.RoofingCode`,
the `site.js` header and several FTdx10/FTdx101 anecdotes, plus the inherited
`ipo` route name (it drives the IC-7300 preamp) and `sdrId` on the hub. Names on
the wire are deliberate; the comments are simply unswept.

`Services/RadioCapabilities.cs` is **live**, not dead — `Index.cshtml` reads
`IsSingleReceiver` from it, and `IntentDispatcher` and `CatController` both
route per-VFO writes through `VfoIsB`. (`VfoP1` is gone: it returned the P1
*digit* of a Yaesu CAT command, and its last caller was the IF-width voice
nudge, which now goes through the seam.)
Every method returns the same answer for both supported models; that is
deliberate, so the assumption is stated in one place.
