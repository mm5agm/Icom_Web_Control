# Make your own CAT buttons

A CAT button sends CI-V commands you choose to the radio, such as a set of filter, noise reduction and attenuator settings you use for one kind of operating. You can have up to 34, each with a name of your own. *New in v1.7.2.*

A button only changes receive and operating settings. It can't make the radio transmit, and it can't change the radio's memories or its SET menu (below).

## Setting them up

1. Open **Settings**, the **Radio** tab, and open **CAT Buttons**.
2. On a row, type a name for the button, such as `Quiet`, and its commands beside it, each ending with a semicolon: `16 40 01; 14 06 01 28;`.
3. Press **Save CAT buttons** under the rows. This card has its own Save: the Save Settings button at the foot of the page does not save it.

Empty rows are left out, and the buttons close up when you save. A button needs a name and at least one command.

### Writing a command

The commands are in your radio's **CI-V Reference Guide**, or the CI-V part of its manual, on Icom's website. Write the command number, the sub-command if it has one, and then the data, as pairs of figures and letters. Spaces are optional. Leave out the `FE FE`, the two addresses and the `FD`: IWC adds them.

These are from the IC-7300MK2's guide, and the other radios IWC works with have most of them:

| To do this | Write |
|---|---|
| Noise reduction on, off | `16 40 01;` `16 40 00;` |
| Noise reduction level at half | `14 06 01 28;` |
| Noise blanker on, off | `16 22 01;` `16 22 00;` |
| Preamp off, 1, 2 | `16 02 00;` `16 02 01;` `16 02 02;` |
| 20 dB attenuator on, off (IC-7300 and IC-7300MK2) | `11 20;` `11 00;` |
| USB data mode, filter 1 | `26 00 01 01 01;` |
| Tune to 14.074 MHz | `05 00 40 07 14 00;` |

Levels run from `00 00` to `02 55`. A frequency is written backwards, two figures at a time: 14.074000 MHz is 00 14 07 40 00, so it is sent as `00 40 07 14 00`.

A command has to set something. One with no setting after it, such as `16 40;`, only asks the radio a question, and isn't accepted.

### Second commands

The last box on a row is optional. It holds a second set of commands, which the button sends instead of the first when you press it another way: **Shift+click**, a **right-click**, or a **long press** (a little over half a second) on a touch screen. One button can then switch something on and off, such as `16 40 01;` in the first box and `16 40 00;` in the second. A button that has second commands shows **⇧** after its name.

Second commands follow the same rules as the first.

### Banks

Banks are named groups of your buttons, such as `SSB`, `WSJT-X` and `VarAC`, so that you see only the ones you want at the time. They are optional, and a button can be in as many as you like.

1. In the **CAT Buttons** card, type a name in the **Bank name** box and press **New bank**.
2. A tick box appears beside each button's name. Tick the ones to have in this bank.
3. Press **Save CAT buttons**.

To change a bank later, choose it in the **Bank** list, and change the ticks. **Rename** gives it the name in the box. **Delete bank** removes the bank and keeps its buttons. Both need **Save CAT buttons** to take effect. You can have up to 20 banks, and a bank with no buttons ticked is not kept.

To use them, choose a bank in the **BANK** list above the buttons. **All** shows every button. The list is there once you have a bank. The browser remembers your choice, and the Radio page, RTTY Contest and the buttons' own window start with the one chosen last. IWC never changes the bank for you when the mode or band changes.

### Commands for one band

A line that starts with a band and a colon is sent only on that band, after the lines with no band:

```
16 40 01;
20m: 05 00 40 07 14 00;
40m: 05 00 40 07 07 00;
```

The band is the one the VFO in use is on when you press the button. A button with a line for that band is lit, so the one for the band you are on stands out. A button that has only lines for other bands can't be pressed on this band.

### Commands that are not allowed

A button takes these commands only: frequency (05, 25), mode (06, 26), VFO (07), duplex and split (0D, 0F), tuning step (10), attenuator (11), receive antenna (12 00), speech (13), levels (14), functions (16), filter width, AGC time and data mode (1A 03, 04 and 06), tones (1B), RIT (21), and the scope's mode, span, edge, hold, level, speed and VBW (27 14 to 27 1D).

Anything else is refused when you save, and the card says which button and which command. That includes everything that could transmit or key the radio (1C, 17, 28, VOX and its levels, and break-in), the radio's memories and scans, its SET menu (1A 05), and its power switch. A command your radio doesn't have is refused when you press the button.

## Pressing them

- **Radio page:** press **CAT BUTTONS** under Windows. The window shows the first 12 buttons; **MORE…** shows all of them (all of the bank, if you have chosen one) and **FEWER** goes back. A later button for the band you are on shows without MORE. **EDIT…** opens the CAT Buttons card in Settings in a new tab. **⇱ WINDOW** in the title bar opens the buttons in a browser window of their own, which can go on another screen; **REATTACH** puts them back on the Radio page.
- **RTTY Contest:** press **CAT**, next to MEM. The same buttons drop down; **EDIT** opens the CAT Buttons card in Settings in a new tab. **⇱ WINDOW** opens the buttons in a browser window of their own; **REATTACH** in that window brings them back to the RTTY Contest page. **×**, Escape or CAT again closes the list.

The line under the buttons says how many commands were sent, or why nothing was. IWC waits for the radio's answer to each command, and stops at the first one the radio doesn't accept. Nothing is sent while the radio is transmitting, or while IWC is not connected to it. The screen catches up with what a button changed within a few seconds.
