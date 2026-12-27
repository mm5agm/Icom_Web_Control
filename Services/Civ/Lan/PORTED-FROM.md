# Ported code

Copied from wfview (GPLv3, https://wfview.org, https://gitlab.com/eliggett/wfview), rewritten in C#.
It is a copy, not a dependency: fixes made there do not arrive here by themselves.

| Our file | wfview files | Commit | Date | What was taken |
|---|---|---|---|---|
| `IcomUdpLink.cs` | `src/radio/icomudpbase.cpp`, `src/radio/icomudphandler.cpp`, `src/radio/icomudpcivdata.cpp`, `src/radio/icomudpaudio.cpp`, `include/packettypes.h`, `include/icomudpbase.h` | `e235b2729d7712afbf1dd25b975658073b8359f` | 2026-12-25 | Packet layouts, sign-in, token renewal, resends, the password table, and the audio packet's layout (from master, 2026-12-26), used both ways since 2026-12-27 |

wfview is Copyright 2017-2026 Elliott H. Liggett W6EL and Phil E. Taylor M0VSE, and credits
Kappanhang by HA2NON, ES1AKOS and W6EL.
