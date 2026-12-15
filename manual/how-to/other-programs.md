# Use other programs with IWC

Only one program can open the radio's CI-V port, and IWC has it. So other programs talk to IWC, and IWC passes their commands to the radio. Set each program to use IWC, not the radio's COM port. [How IWC works](../explanation/how-iwc-works.md#sharing-the-radio-with-other-programs) explains why.

Start IWC first, then the other program.

| Program | How it connects | Guide |
|---|---|---|
| WSJT-X, JTDX | Hamlib **NET rigctl**, `localhost:4532` | [Use WSJT-X](wsjt-x.md) |
| JTAlert | Through WSJT-X | [Use JTAlert](jtalert.md) |
| GridTracker | Through WSJT-X | [Use GridTracker](gridtracker.md) |
| JS8Call | Hamlib **NET rigctl**, `localhost:4532` | [Use JS8Call](js8call.md) |
| Log4OM | Hamlib **NET rigctl**, port 4532 | [Use Log4OM](log4om.md) |
| N1MM Logger+ | IWC's spot feed, port 7373 | [Use N1MM Logger+](n1mm.md) |
| HRD Logbook | IWC in place of HRD Rig Control, port 7809 | [Use HRD Logbook](hrd-logbook.md) |
| N3FJP Amateur Contact Log | IWC connects to its TCP API, port 1100 | [Use N3FJP](n3fjp.md) |
| DXLab DXKeeper, SpotCollector | IWC stands in for DXLab Commander | [Use DXLab](dxlab.md) |
| fldigi and others | Hamlib **NET rigctl**, `localhost:4532` | [Troubleshooting](troubleshooting.md) |

IWC can also start these programs for you from buttons on its pages: see [Application Setup](../reference/settings.md#application-setup).
