# CLAUDE.md

Icom Web Control (IWC): a browser-based control and monitoring program for Icom
transceivers over CI-V. The bench radio is an IC-7300 MkII; the IC-7300 and
IC-9700 are supported too, and the IC-7100 is under test (IWC doesn't transmit
on it yet). It was cloned from Yaesu Web Control (YWC,
`mm5agm/Yaesu_Web_Control`) and is a separate app: IWC stays Icom-only. Where a
comment still says "Yaesu" it is nearly always explaining why the Icom code
differs, so read it before "fixing" it.

This file holds the rules for every session. Detail lives elsewhere; read it
**when the work calls for it**:

| Before you… | Read |
|---|---|
| change any code | [.claude/rules.md](.claude/rules.md) (non-negotiable) and [.claude/project-overview.md](.claude/project-overview.md) |
| work on a subsystem or a release | that section of [.claude/reference.md](.claude/reference.md) |
| change anything in `core/` | [core/CLAUDE.md](core/CLAUDE.md) |

## Never transmit

Claude may change any receive or operating setting on the connected radio
while testing, through the running IWC (standing permission, 2026-10-22):
frequency, band, mode, VFO, split, filters and widths, PBT, AGC, NR/NB/notch,
preamp, attenuator, AF/RF/SQL, RIT, scope, memory recall, and stored levels
such as RF power, mic gain and compressor. Put back what you changed and say
what it was.

**Never transmit.** No exceptions, and not to "just check" something. That
rules out:

- `/api/cat/tx` (PTT), `/api/cat/atu/tune` (the tuner keys the radio),
  `/api/cat/cw/send`, `/api/cat/cw/messages` playback, voice macros or anything
  else that plays audio into the transmitter, and switching VOX on;
- raw CI-V that keys the radio, by any route: `1C 00` (TX), `1C 01` (tuner),
  `17` (send CW), `28` (voice TX);
- WSJT-X's or any other program's TX path through IWC.

Leave alone: `/api/cat/radiopower`, and writing or clearing memory channels;
ask first. Choosing the TX VFO or split is fine. If unsure whether something
keys the radio, ask Colin.

## Working rules

- **Work on `develop`**, on a branch, through a PR. `main` only gets releases
  and documentation fixes. Never `git stash`.
- **Merge only with `./scripts/merge-pr.ps1 <number>`.** It refuses unless every
  check has passed; cancelled or still running is not passed. (`-CheckOnly` to
  look first.) A contributor's PR needs Colin's go, then `-ContributorApproved`.
- **The radio seam.** Everything above `Services/IRadioController.cs` speaks Hz,
  mode names and S-units; exactly one class below it sends bytes
  (`CivRadioController`; `StubRadioController` fakes it). A feature that needs
  the radio gets a new member on the interface, in both classes. Never a raw
  send: `SendRawCommandAsync` is for users' voice macros only.
- **Radio-agnostic code goes in `core/`, from the start.** `core/` is a git
  subtree of Radio_Web_Control_Core, shared with YWC. Ask the question before
  writing any new file.
  - `./scripts/core-sync.ps1 -Check` at the end of any session that touched
    `core/`; if work is owed, `-Push` **without asking** (standing permission,
    2026-08-26), then `-Pull` in YWC.
  - `core/js` is copied into `wwwroot/js` by the build. Edit the `core/` copy.
  - Moving a JS file *into* `core/js` can silently lose an open PR's work:
    check `gh pr list` first.
  - `core/` targets `net10.0` only: nothing Windows-only, no ASP.NET.
  - **Exception:** Docker, macOS and Linux host code stays out of `core/` until
    Fabio has tested and approved it on issue #111.
- **Never in IWC:** Radio Display / Remote Video, and VC Tune.
- **Fixing a bug here? Check whether YWC has it too.**
- Protocol-level changes need a check on a real radio. A passing build, unit
  test or stub radio is not that; say which it was.
- Pre-releases are batched: a serious fault, a user waiting on the fix, or
  several fixes together. Close an issue once its fix is in a build people can
  download, and say "reply here and I'll reopen it". Public text needs Colin's
  yes.

## Build, test, run

```powershell
dotnet build Icom_Web_Control.csproj -f net10.0-windows
dotnet test Tests/IcomWebControl.Tests/IcomWebControl.Tests.csproj
dotnet test core/tests/RadioWebControl.Core.Tests/RadioWebControl.Core.Tests.csproj -c Release
node --test "tests/js/*.test.mjs"                          # run from core/
./scripts/check-manual-links.ps1                           # after any doc edit
dotnet run --project Icom_Web_Control.csproj -f net10.0-windows   # http://localhost:8080
```

- Two targets: `net10.0-windows` (the Windows product) and `net10.0` (macOS,
  Linux, Docker: no Voice). `run` and `publish` must name one.
- `IWC_USE_STUB_RADIO=1` runs with a simulated radio and no COM port.

## Releasing

1. `./scripts/bump-version.ps1 -Version X.Y.Z`, and check
   `Icom_Web_Control.csproj`: `<Version>`, `<FileVersion>`, `<AssemblyVersion>`.
2. Write the `RELEASE_HISTORY.md` entry (pre-releases too) and bring `manual/`
   up to date (never the `USER_MANUAL.md` stub). See rules 14 and 15.
3. `./scripts/finish-release.ps1 -Version vX.Y.Z`. Not the raw git commands,
   and never `create-release.ps1`.

Each clone needs `git config core.hooksPath .githooks` once; it stops
unreleased code being pushed to `main`.

## Traps

- **Optional string settings:** `ModelState.Remove("Settings.X")` must come
  before `ModelState.IsValid` in `Settings.cshtml.cs`, or saving an empty value
  is silently blocked.
- **There is no SDR.** `sdrId`, `SdrStatus` and `wwwroot/js/sdr/` are inherited
  names for the radio's own scope panels. `wwwroot/js/guages/` is misspelt.
  Leave them all.
- **Serial port:** leave DTR and RTS alone (on the Icom they can be PTT), and
  never read it as text.
- **Scope and meters share one CI-V bus**, so polling slows while the scope runs.
- **Frequencies are always Hz.**
- **Voice control is for partially-sighted operators.** Breaking it blocks a
  release (rule 16).
- `CwReaderModeService` must stay a singleton: it remembers the operator's filter.
