# Ten-Tec Web Control for the Jupiter (Model 538): feasibility and plan

Written 2026-12-22. Nothing has been changed in any repository; this is a reading of the code and of one manual.

Sources read:

- `Yaesu_Web_Control/docs/manuals/Ten Tec Pegasus 538 Programmers Reference Guide.pdf`. Despite the file name, its contents are the **Jupiter Model 538 Programmer's Reference Guide, Rev 1.1, firmware 1.18** (the native, "secondary" command set). Every Jupiter fact below comes from it.
- Icom Web Control (`develop` at 5f593130), its `core/` subtree (Radio_Web_Control_Core df9de04b), and Yaesu Web Control (`develop` at ed728f5e), for the precedents.

Nothing here has been tried on a Jupiter.

---

## 1. The short answer

**Feasible as a receive-and-monitor app, not as a full transceiver app.**

The Jupiter's documented PC command set controls the receiver only: frequency, mode, filter, PBT, AGC, RF gain, attenuator, squelch, volume, NB/NR/AN, memory store and recall, and reading the S-meter, forward and reflected power and firmware version. It has **no command to transmit, key CW, split, select a VFO, set power, or set any transmit setting**, and the radio sends nothing unless asked. More than half of IWC's features are about transmitting, so a Jupiter app is IWC with most of its transmit side taken away, plus a new radio layer underneath.

The shared-core architecture holds up well. Core already keeps the radio out ("if it needs to know what a radio is, it does not go here"). A third app fits as a third subtree consumer, with **three small core changes**: core's JS assumes the app is either `ywc` or `iwc`.

### Before any work: one question to settle

**Which radio, and which command set?** The Jupiter can also emulate the **Pegasus (Model 550)**, using a different command set (the Pegasus Programmer's Reference Guide, which is not in `docs/manuals`). In Pegasus mode the front panel is locked out. The manual warns never to mix the two sets. If the target user has a Pegasus 550, or wants Pegasus-mode control, this plan's protocol section does not apply, and the Pegasus guide is needed first. Everything below assumes a **Jupiter 538 using its native command set**, with the front panel still working.

---

## 2. The Jupiter's CAT, against what IWC expects

### Link

- RS-232, **57,600 baud, 8N1, fixed**, with **RTS/CTS hardware handshaking required**.
- Commands are two ASCII characters, then **binary** data, then CR (0x0D). Data bytes may themselves be 0x0D, so a reply can't be split on CR: each reply's length must be known from its command.
- No acknowledgement for most set commands ("response: none"). An unknown command answers `Z<cr>`. Invalid data is accepted silently, or replaced by a default.
- No auto-information or transceive mode: **everything is polled**.
- The manual says not to assume factory firmware: **read `?V` (e.g. `VER 1180-538`) at connect** and check the version.

### Commands, mapped to IWC's `IRadioController`

| Jupiter | Meaning | IWC method it fits | Notes |
|---|---|---|---|
| `*A`/`*B` + 4 bytes | VFO A/B frequency, Hz, binary, MSB first | `SetFrequencyHzAsync(vfo)` | Fits directly. |
| `?A` / `?B` | read VFO A / B | `GetFrequencyHzAsync` | **Conflict in the manual:** the quick list says `?B` is "query forward power", the Query section says "vfo B query". Must be checked on a radio. |
| `*M` a b | mode of **both** VFOs in one command: 0 AM, 1 USB, 2 LSB, 3 CW, 4 FM | `SetModeAsync(vfo)` | Changing one VFO means reading `?M` first and re-sending the other's mode. No DATA/RTTY/CW-R modes. |
| `*W` n | filter 0–33 = 8000 Hz down to 300 Hz (table in manual p.7) | `SetIfFilterWidthHzAsync` / `Nudge…` | Snap to the 34-step table. One filter for the receiver, not per VFO. |
| `*P` 2 bytes | PBT, ±8192 Hz, 0 = off | `Set/GetPbtInnerAsync` (one value) | IWC has Icom twin PBT (inner/outer, 0–255): replace with a single signed PBT in Hz. Sign format (two's complement?) not stated: verify. |
| `*G` | AGC 1 SLOW, 2 MED, 3 FAST | `SetAgcAsync` | **Order is the reverse of Icom's** (Icom 1 = FAST). |
| `*I` 0–127 | RF gain, **0 = full gain**, 127 = minimum | `SetRfGainAsync` (0–255) | Inverted and rescaled. |
| `*J` '0'/'1' | attenuator, about 15 dB | `SetAttenuatorAsync` | Fits. |
| `*H` 0–127 | squelch | `SetSquelchAsync` | Rescale. |
| `*U` 0–127 | speaker volume | `SetAfGainAsync` | Rescale. Manual mentions a "Line Level Audio" command but doesn't document it. |
| `*K` nb an nr | NB 0–7 (0 off), AN on/off, NR on/off, all in one command | `Set/GetNoiseBlanker`, `NbLevel`, `AutoNotch`, `NoiseReduction` | One command carries all three: a read-modify-write. NR has no level. |
| `*S` n / `*R` n | store A+B into / recall memory 0–127 | memories | **No command reads a memory's contents and none clears one.** |
| `?S` | S-meter as ASCII `S0356` = S3.56 | `ReadSMeterAsync` (0–255 raw) | Needs a mapping from S-units to the raw scale the calibration and meters expect. `?X`/`?Y` (DSP and analog parts) are in the quick list only. |
| `?B` / `?R` | forward / reflected power | Po and SWR meters | Only if the `?B` conflict resolves as power. Units not given. |
| `?V` | firmware version | `ModelId` / connect check | Use this, not `XX`, to detect the radio. |
| `XX` | **DSP restart** | none | Never send. It resets the radio, close to switching it off. |
| `*Z` | **Flash update mode** | none | Never send. Puts the radio into firmware-loading mode. |

### What's missing (no command in the documented set)

- **Transmit**: PTT, TUNE, CW keying or CW text, transmit status, split, TX VFO.
- **VFO handling**: which VFO is active, select A/B, swap, A=B.
- **Transmit settings**: power, mic gain, compression, VOX, monitor, keyer speed, pitch, break-in, CW weight, RTTY tones.
- **Receive extras**: preamp, manual notch, RIT/XIT, filter shape, RX tone, APF, CTCSS and repeater tone, band stacking.
- **Spectrum scope**: none (the radio has no scope).
- **Audio**: no USB audio; the radio has analogue audio only, so anything audio needs a sound card interface.
- **Memory contents**: can't read, list, name or clear a memory channel.
- **Notifications**: front-panel changes are seen only by polling.

The manual's quick list says firmware 1.18. A later firmware may add commands; the plan should read `?V` and keep a per-version command table, as YWC does for FTX-1 menus.

### Before trusting any of this: check against Hamlib

The manual gives most reply formats only as "formatted like the associated control parameter". YWC's FT-847 work took the missing reply layouts from Hamlib's driver (see `Services/Ft847Cat.cs`). Hamlib has a Jupiter backend (`tentec/tt538.c`, [check]); reading it is the cheapest way to settle the reply framing, the `?B` conflict, the PBT sign format and the S-meter scale before anyone touches a radio.

---

## 3. What can be reused, replaced or removed

IWC is about 62,000 lines of app C# and Razor plus about 11,000 lines of app JavaScript. Core is about 15,000 lines of C# and 33,000 of JavaScript.

### Reused unchanged: all of core

Everything in core is radio-agnostic by rule, so all of it carries over:

- DX cluster, RBN, spots, spot map, propagation, callsign lookup
- ADIF, the logger integrations (they need frequency and mode only)
- rotator
- memory bank service (the app's own memories)
- calibration engine, gauges, meters
- Flex workspace, radio-panel framework, dialogs, pop-outs
- CW decoder and reader, audio spectrum analyser, RTTY decode, recorder
- web access, HTTPS, update check, the SignalR hub client

### Reused from IWC with small changes (they already go through `IRadioController`)

| Part | Change |
|---|---|
| `RadioStateService`, `RadioState`, persistence | Drop transmit fields; add single PBT, NB level, Jupiter filter number. |
| `CatController` (78 endpoints) | Keep receive endpoints; transmit, tuner, menu and CW-send endpoints answer "not on this radio". |
| `RigctldServer` (WSJT-X, Hamlib clients) | Frequency and mode work; `T`/PTT refused. WSJT-X would key by VOX or its own PTT port. |
| `HrdServer`, DXLab Commander, N1MM, loggers | Read and set frequency and mode; already refuse transmit. |
| Voice control (`IntentDispatcher`, grammar) | Receive intents only; mode words cut to AM/USB/LSB/CW/FM. |
| Memories page and panel | App memories and "Export to Radio" (tune VFO, then `*S`). "Import from radio" can't exist. |
| Remote Audio, CW Reader, recorder, audio spectrum | Work through a sound card interface, as on any radio; no radio-specific code. |
| Classic, Flex and Radio Panel pages | Hide transmit and scope controls by capability flags (see 4.3). |

### Replaced (new code for the Jupiter)

| IWC part | Jupiter replacement |
|---|---|
| `Services/Civ/*` (bus, frames, guard, scope assembler, finder) | `Services/Jupiter/`: serial port with RTS/CTS, a length-aware reply reader, command codec, **allow-list guard** |
| `CivRadioController` (4,149 lines) | `JupiterRadioController`: poll loop and the `IRadioController` methods above |
| `RadioProfile` (Icom models, CI-V addresses) | `JupiterProfile`: one model, filter table, firmware version, capability flags |
| `StubRadioController` | Jupiter simulator speaking the real byte protocol (like YWC's `Ft847Simulator`), so the codec is tested end to end |
| `RadioFinder` (CI-V address scan) | Port scan at 57,600 sending `?V` only |
| `radio-panel-icom*.js`, `radio-window-icom.js`, `ic7300-if-width.js` | `radio-panel-jupiter*.js`: receive windows, filter table, single PBT |
| Icom S-meter, Po and SWR calibration defaults | Jupiter defaults from `?S` S-units |
| Settings, setup wizard, manual, installer, icons, names | Ten-Tec versions |

### Removed (no way to do it on this radio)

- Spectrum scope pages and feeds from the radio (`radio-spectrum-icom.js`, `spectrum-feed-icom.js`, scope refine). The **audio** spectrum from a sound card can take their place.
- Radio menus (`RadioMenu/*`, `RadioMenuController`): the Jupiter has no menu access over CAT.
- Transmit:
  - TX, TUNE and the ATU
  - power, mic, compressor, VOX and monitor
  - CW Send, keyer memories, the CW paddle and the key line
  - the radio voice keyer and the PC voice keyer
  - RTTY transmit and the RTTY Contest page
  - SWR stop, TX watchdog, TX alert, the tx-keepalive script
- Icom-only receive controls: preamp, manual notch, twin PBT, filter shape, APF, RIT/ΔTX, repeater tones, the IC-9700 sub band, the IC-7100 bank codec.

These are left out of the new app, not deleted from IWC.

---

## 4. Implementation plan

### 4.1 Repository and core (keeps the shared-core architecture)

1. **New repository**, e.g. `TenTec_Web_Control` [name to choose], made as a **copy of IWC `develop`**, the way IWC was made from YWC. Not a GitHub fork, so its issues, releases and history stay its own.
2. **Core stays a `git subtree` at `core/`** from Radio_Web_Control_Core, exactly as in YWC and IWC. The Jupiter app gets the same `scripts/core-sync.ps1`.
3. **Three core changes**, made the usual way (in an app's `core/`, then `-Push`, then `-Pull` into the other apps):
   - `core/js/ui/tuning-step.js`, `core/js/ui/voice-control.js` and `core/js/radio-panel/window-kit.js` accept only `data-app="ywc"` or `"iwc"`, with a fallback that guesses from `data-gauge-faces`. Accept any app id the page names (e.g. `twc`), with the same fallback.
   - Core's README, CLAUDE.md and `.csproj` description say "two apps"; make it three, including the rule that a core push is pulled into every app.
   - Each app's `core-sync.ps1` says to pull "into the sibling app"; make that "every other app".
4. **The cost to keep in mind:** every core change is then pulled into three apps, and tested in three. If the Jupiter app stays small, that is a few extra minutes per change.
5. Core's own rule bars wire protocols, so **no Jupiter code goes into core**. (Core already holds one exception, `VoiceKeyerCommands.IcomPlay`; the Jupiter app doesn't need it.)

### 4.2 The radio layer (new code; the main work)

1. **`JupiterCodec`**: build every command, and parse every reply by the length its command implies (not by CR). Unit tests for each command, from the manual's own examples (`*A 00 E4 E1 C0` = 15 MHz, `*P 03 E8` = 1000 Hz, `*K 05 00 01`, etc.).
2. **`JupiterCommandGuard`**: an **allow-list**, like `CivFrameGuard` and YWC's FTX-1 list. Only the documented `*` and `?` commands above may go out. **`XX` and `*Z` are never sent**; a test proves the guard refuses them. Nothing the guard refuses reaches the port.
3. **`JupiterPort`**: the serial port with RTS/CTS handshaking at 57,600.
   - **Safety: this is the one place the app must raise RTS.** YWC's FT-847 port holds RTS low on purpose, because some interfaces wire RTS to PTT or a CW key.
   - The Jupiter's own RS-232 port needs RTS for flow control, so it must be raised. Before the first try, the radio's owner confirms that the cable goes straight to the radio's serial port, and that nothing on RTS or DTR can key the transmitter. DTR stays low.
   - Colin decides whether this is acceptable (see section 6).
4. **`JupiterRadioController : IRadioController`**:
   - Connect: `?V`, check model 538 and the firmware version.
   - Poll loop: `?A`, `?B`, `?M`, `?W`, `?S` often; `?G`, `?I`, `?J`, `?H`, `?K`, `?P`, `?U` in rotation. This copies the shape of IWC's rotation (`PollNextRxControlAsync`).
   - Read-modify-write for `*M` and `*K`.
   - Unsupported methods return the "miss" value IWC already uses (-1, false, null) and never touch the port.
5. **Active VFO**: the Jupiter can't report it. Treat VFO A as the receive VFO and B as a second frequency slot. "Swap" and "A=B" are done app-side with `*A`/`*B`/`*M`. Check on a radio which VFO the receiver actually follows.
6. **Simulator** speaking the byte protocol, used by `TWC_USE_STUB_RADIO=1`, the unit tests and the UI suite.

### 4.3 Capabilities and pages

1. **`JupiterProfile` capability flags**: `CanTransmit = false`, `HasScope = false`, `HasRadioMenus = false`, `CanReadMemories = false`, `HasPreamp = false`, `SinglePbt = true`, filter table. The pages ask these; they don't test the model name. IWC already does this with `RadioProfile.TransmitBlocked` (IC-7100) and `HasScope`.
2. **Classic page, Flex workspace, Radio Panel**:
   - Keep VFO A/B, mode (5), filter (34 steps), PBT, AGC, RF gain, ATT, squelch, volume, NB level, AN and NR.
   - Keep the S-meter, and Po and SWR if `?B`/`?R` turn out to be power.
   - Keep memories, band buttons, DX spots and audio spectrum.
   - Hide everything else.
3. **Settings and the setup wizard**: one model; COM port only (57,600 is fixed); sound card for audio features; no CI-V address.
4. **Manual**: a new MkDocs site from IWC's, cut to what the radio can do, with a clear "what this app can't do on the Jupiter, and why" page.

### 4.4 Order of work, each step testable on its own

| Phase | Work | Done when |
|---|---|---|
| 0 | Settle section 1's question (Jupiter or Pegasus). Read Hamlib's driver for reply formats. Find a tester with a Jupiter. | Reply formats written down; a tester willing. |
| 1 | Codec, guard, simulator, unit tests. | Every documented command round-trips against the simulator; `XX`/`*Z` refused. |
| 2 | Repo copy from IWC; rename; core changes in 4.1.3 pushed and pulled into YWC and IWC. | All three apps build and pass their tests and UI suites. |
| 3 | `JupiterRadioController`, port, poll loop; transmit and scope features cut. | App runs on the simulator; Classic page tunes, changes mode and filter, meters move. |
| 4 | Pages, Radio Panel windows, settings, setup wizard, manual. | UI suite (cut down from IWC's 118 checks) passes on the simulator. |
| 5 | **Read-only first contact on a real Jupiter** (owner's station). `?V`, then `?A`/`?M`/`?S` polling only, no set commands. | Reply framing confirmed; `?B` conflict settled. |
| 6 | Set commands on the real radio, one at a time, owner watching the front panel. | Each control confirmed, with settings put back. |
| 7 | Logger, rigctld, HRD and voice control against the real radio; pre-release. | Pre-release published. |

---

## 5. Risks

| Risk | What could happen | How the plan handles it |
|---|---|---|
| RTS/CTS on an interface that keys on RTS | Unwanted transmit | Owner checks the cable first; DTR held low; RTS used for handshake only; Colin's decision, section 6. |
| `XX` or `*Z` sent by mistake | Radio restarts, or enters flash mode | Allow-list guard; tests; never in the command table. |
| Binary data containing 0x0D | Replies mis-split, wrong frequency | Length-based reader, tested with frequencies containing 0x0D bytes (e.g. 13 Hz offsets). |
| Firmware differs from 1.18 | Commands missing or different | `?V` at connect; refuse unknown versions until checked. |
| No transmit status | WSJT-X, loggers or meters can't tell the radio is transmitting | Use `?B` forward power, if that's what it is, as a "transmitting" sign; otherwise say so in the manual. |
| No Jupiter to test on | Everything unverified | The simulator and Hamlib cover the protocol; real-radio steps 5–7 need a tester. |
| Three apps to keep in step | Core changes cost more | Changes in 4.1.3 are small; the same core-sync scripts. |

## 6. Decisions for Colin

1. Go or no-go, given that it's a receive-only app.
2. Who tests: a Jupiter owner willing to run read-only checks first.
3. RTS: accept raising RTS for the Jupiter's hardware handshake, with the owner's cable check, as an exception to "never raise DTR/RTS".
4. Repository name and app short id (`twc`?), and whether to say "Ten-Tec" in the name (YWC/IWC already say "not affiliated with Yaesu or Icom").
5. Jupiter native set only, or the Pegasus set too (needs the Pegasus guide).
