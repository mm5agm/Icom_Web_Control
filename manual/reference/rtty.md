# RTTY tuner and reader

The **RTTY** button on the main control panel opens one panel with three parts in it: the **decoded text** and a **send** box down the left, and the **tuning scope** and its settings in a column on the right. One panel, because tuning a RTTY signal and reading it are the same job — you watch the cross and the text together, and what you change on one side you see on the other.

The scope is the crossed ellipse that RTTY operators have tuned by since the days of mechanical teleprinters. It listens to the radio's receive audio, picks out the two RTTY tones, and draws one against the other. When the signal is exactly on frequency the figure is a clean upright cross. When it is not, the arms lean and open out.

Drag the panel narrower than about 640 pixels and the two columns fold into one, scope on top, so it still works on a phone or squeezed into a corner of the screen.

Nothing here transmits. It does change three things on the receiver, all of them so that the figure can be believed, and all of them undone when you close it:

- **It puts the radio into your RTTY mode** (Settings, [RTTY Tuner](settings.md#rtty-tuner): RTTY by default, or a DATA mode for AFSK) if it was in a mode of another kind, holds it there while it is open, and puts your mode back afterwards ([What the tuner changes on your radio](#what-the-tuner-changes-on-your-radio)).
- **It opens the IF filter** if the filter is too narrow to carry both tones. How wide is wide enough depends on where your tones sit in the audio and not only on the shift, because this radio centres its RTTY passband midway between the tones of its own RTTY menu — so a station on another shift has a tone off to one side, and a 450 Hz station with the menu on 170 needs about 1 kHz of filter rather than the 550 Hz the usual rule-of-thumb suggests. If even the widest filter cannot reach both tones the status line says so and asks you to move the dial, which is the only thing that can fix it. Once Auto has centred a signal, in RTTY it narrows the filter to fit.
- **Auto moves the dial** to bring the signal onto the tones, when it is sure of what it heard, and says so ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)).

When you type a Mark or Shift, or pick one, it also puts the radio's own **RTTY Mark Frequency** and **Shift Width** menu in step, so its built-in decoder does not have to be set twice ([Mark, Shift, Speed and Rev](#mark-shift-speed-and-rev)). **Auto never does**: the radio transmits FSK on that shift, and a 425 written for a station you were only listening to would go out on your next call. Both of the automatic changes can be turned off on the Settings page, and fine-tuning by hand works exactly as it always did.

It **does** decode RTTY into text — that is the Decode pane, and [Decoding the text](#decoding-the-text) is all of it. The decoder has no Mark, Shift, Speed or Rev of its own: it uses the ones in the Tune column beside it, so getting the cross upright is the whole of putting the decoder on the signal. **Sending is not built** — the Send box is there so you can see where it will go, and [Sending](#sending) says why it is empty.

**You have a second decoder, in the radio.** The IC-7300 decodes RTTY by itself, with no PC and no software. Press **MENU » RTTY DECODE** on the radio and the decoded text appears on its screen, along with the radio's own tuning indicator and a waterfall. It will also log what it copies to the SD card, and it can send from eight stored messages. That is worth having as well as this one, and not only as a spare: when the two agree you can believe the copy, and when they disagree you are looking at a marginal signal and should trust neither very far. What the browser gives you is both the figure and the text in front of you, instead of leaning over to watch the radio's own display. PC software such as MMTTY or fldigi is tuned exactly the same way.

The scope and the decoder are both shared with my Yaesu app, so the two draw an identical figure and read identical text from identical audio. What differs is only where the audio comes from.

Opening the panel in CW, AM or FM puts the radio into **RTTY-L** instead of refusing — that is the mode switch above, and [What the tuner changes on your radio](#what-the-tuner-changes-on-your-radio) has the whole of it. The panel closes itself if VFO A *later* leaves the modes it works in and stays out for two seconds, which is what happens when you change mode yourself while it is open. It stays open in RTTY-L, RTTY-U, the DATA modes, LSB and USB, because in the DATA modes and SSB the tones come from your RTTY software. A screen reader hears "RTTY panel closed, mode is now ...". Closing the panel does not stop the decoder — it keeps running on the server, and the text is still there when you open it again.

**Size, tones only and its own window.** Drag the tuner's bottom-right corner to make it bigger or smaller; the scope stays square and fills the space, and the size is remembered. Once **Mark** is set, the **Tones only** button in the title bar hides the settings, the buttons, the status lines and the whole decode-and-send column, leaving just the scope, so the panel can be made very small. Press it again to bring them back. The **↗** button opens the tuner in a window of its own, which you can put on a second monitor ([Pop-out windows](main-panel.md#pop-out-windows)). That window doesn't close when the mode changes. It says it is paused, lets go of the audio, and starts again when you go back to RTTY, DATA, LSB or USB.

The tuner can be open in more than one place at once, for example the main page and a pop-out window, or a PC and a tablet. Closing it in one leaves it running in the others, and the audio is let go only when the last one closes.

## What the figure is telling you

Two narrow filters listen to the receive audio, one parked on the **mark** tone and one on the **space** tone. Mark drives the figure sideways and space drives it up, so each tone draws its own line:

![The RTTY Tuner dialog on a real signal: Mark 2125, Shift 170, Rev unticked, and a clean upright cross — a horizontal MARK ellipse crossing a vertical SPACE ellipse — with the status line reading "Mark 2125 Space 2295 Hz M -34 S -32 in -27 dBFS" and "Both tones in their filters - fine-tune for the thinnest cross (RTTY-L)"](../pictures/RTTY-Tuner.png)

That is the real thing: an amateur RTTY signal on 80m, 3598.3 kHz, standard 170 Hz shift with **Rev** unticked, caught with the radio's IF at 1800 Hz. Note the two figures are within 2 dB of each other in the status line — `M -34 S -32`. **Equal arms are the test.** One tone sitting steady while the other stays down is not RTTY at all, however bright the line looks; it is a single carrier, and a data mode such as PSK63 will do exactly that on a band full of RTTY.

| What you see | What it means |
|---|---|
| **A clean upright cross** | On tune. Both tones are landing squarely in their filters. This is what you are aiming for. |
| **Arms leaning over** | Off tune. The whole figure tilts towards the side that is too strong. Tune towards upright. |
| **Arms opening into a fat X or an ellipse** | Still off tune, and far enough out that the tones are catching the skirts of the wrong filters. Keep going the same way the lean is pointing. |
| **One strong line and one weak one** | Only one tone is arriving. Either the shift is wrong ([Mark, Shift, Speed and Rev](#mark-shift-speed-and-rev)), or **Auto** ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)) will tell you what it should be, or you are tuned so far off that only one tone is inside the filter. |
| **A blur with no shape** | No RTTY there — noise, an SSB signal, or the wrong audio device. Check the line under the figure is showing a signal level at all. |

On tune, mark lies flat and space stands upright at the same dial setting. Until v1.6.0 each arm leaned about 4 degrees even on tune, so straightening mark and then space could put the dial in two places about 50 Hz apart (Bruce VK2RT found it). The filters are now shaped so the other tone no longer tilts them.

The line under the figure reports what the two filters are actually hearing, in dB, along with the overall input level. It is the quickest way to tell "nothing is arriving" from "something is arriving and it is not RTTY".

## Mark, Shift, Speed and Rev

Four controls, and for ordinary amateur RTTY you will not touch any of them. If
you would rather not set them by hand at all, **Auto** will work all four out
from the signal ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)).

> **The speed box is not the radio's speed, and the radio has none.** The
> IC-7300's built-in decoder is fixed at **45.45 baud**, which is what amateur
> RTTY uses, and nothing can change it: **SET > Function** has exactly two RTTY
> items, Mark Frequency and Shift Width, the **RTTY DECODE SET** screen has
> none, and there is no CI-V command for speed. That limit is the radio's, not
> IWC's.
>
> **The scope does not need a speed either.** It is two narrow filters listening
> for two tones, and tones do not care how fast they are being keyed; the figure
> crosses just as cleanly on a 75-baud utility station as on amateur RTTY. The
> box is there because this dialog is where you say what you are listening to —
> it is what **Auto** measures, and it is what IWC's own decoding works from. So
> a 50-baud weather station is ordinary listening here, even though the radio's
> screen cannot read it.
>
> If you went looking on the Settings page and found **Baud Rate** there, that is
> the CI-V serial port between the PC and the radio ([Radio Connection](settings.md#radio-connection)).
> Different thing entirely, and changing it will not affect RTTY.

**Mark** — the mark tone's pitch in the receive audio, in Hz. **2125** is the near-universal amateur standard and the IC-7300's own default, so leave it there unless you know your setup says otherwise. The radio offers 1275, 1615 and 2125 Hz in **SET > Function > RTTY Mark Frequency**. You do not have to copy it across by hand in either direction: in RTTY the tuner and that menu are kept in step for you while the window is open.

**Shift** — how far apart the two tones are. **170 Hz** is standard amateur RTTY. Outside the amateur bands you will meet **200 Hz** on some military circuits, **425 Hz** on weather and press services, **450 Hz** on the German DWD weather stations, and **850 Hz** on military and aviation traffic. All five are offered, and so is anything **Auto** measures that is none of them.

> **Two of those shifts the radio cannot be set to, and it does not matter.** The radio's own menu stops at 170, 200 and 425. Pick 450 or 850 and the tuner uses it, the radio keeps its own setting, and the status line says so — because the tuner is two filters and IWC's decoding is arithmetic, and neither goes anywhere near that menu. The only thing that cannot be told about a 450 Hz station is the radio's *built-in* decoder, and nothing here depends on it.

**Speed** — how fast the station is sending. **45.45 baud** is amateur RTTY; **50** is most European weather and commercial traffic, with **75** and **100** on faster circuits. As above, the scope does not use this — it is for decoding, and for **Auto** to fill in.

**Rev** — for when **the other station** is sending reversed. Leave it unticked otherwise.

> **A figure in a box labelled “measured”** is one **Auto** worked out that is on no list — 452 Hz rather than 450, or 56.9 baud on a press circuit. It is used exactly as a standard one is. There is nothing to correct; it is what the station is actually doing, and rounding it to a familiar number would be the error.

### Keeping the radio in step, and the **From radio** button

**In RTTY, Mark and Shift are kept in step with the radio both ways round.**

*Radio to tuner:* while the tuner window is open it re-reads **SET > Function > RTTY Mark Frequency** and **RTTY Shift Width** every few seconds, so changing the shift on the radio changes the tuner with it and the two never quietly disagree. There is no CI-V message for a SET-menu change, so re-reading is the only way to notice; it costs two short reads every four seconds, and only while the window is open.

*Tuner to radio:* change Mark or Shift here and the radio's menu changes with you, so its built-in decoder does not have to be set a second time by hand. Three of the five shifts the tuner offers are ones the radio has; pick **450** or **850** and the tuner uses it while the radio keeps its own, and the status line tells you which. Mark is looser still: the menu holds 1275, 1615 and 2125 Hz only, so a mark you have typed off those three has nowhere to go — the tuner goes on using it, the radio's menu is left alone, and the status line says which of the two it could set. **Rev writes nothing**, because it is a statement about the station you are listening to and the radio has no setting for it.

**It follows, but it does not argue.** The moment you type your own Mark or Shift, the tuner stops replacing it and leaves your figure alone — for the rest of the session and across a page reload. That matters more than it sounds. The radio's menu describes the radio's own decoder, and it is routinely the wrong description of what you are listening to: a utility station on 425 Hz shift while the menu still says 170 is the ordinary case, not an exotic one, and a tuner that dragged you back to 170 every four seconds would be useless for exactly the signals this scope is best at.

**From radio** is how you hand control back. Press it and the tuner takes the radio's numbers again, and goes on following from there. (Typing a figure of your own is not undone by this — it is written to the radio, but the *following* stops until you press the button.) It tells you what it read, and says so when the two already match. It is also the only way to read the menu in an AFSK mode, where nothing is synced for you.

Two things about the reading itself are worth knowing:

- **It only describes FSK.** Those menu items belong to the radio's own RTTY mode. If you are running AFSK — DATA-L, DATA-U, LSB or USB, with MMTTY or fldigi making the tones — the radio's menu has nothing to do with what is arriving, which is why nothing is synced automatically in those modes and **nothing is written to the radio there either**. Those items also govern how the radio *transmits* RTTY, and a receive-side tuning aid has no business changing that on behalf of someone who is not using it. Pressing the button there is not refused: it reports the radio's values along with a note that you are not in FSK, and leaves the decision to you.
- **It reads the menu, not the air.** When the radio's *own* decoder is running (**MENU » RTTY DECODE**) it uses 2125 Hz and 170 Hz whatever the menu says — that is in Icom's manual, not a quirk of IWC. So on the rare setup with the menu set to something else, the tuner shows the menu and the radio is actually using the standard pair. Both are worth knowing; neither is worth guessing on your behalf.

**Rev is not read from the radio**, and that is deliberate. The obvious candidate, **RTTY Keying Polarity** in the same menu, is not the same thing at all: it sets whether a key closure from an external terminal unit means mark or space, which is a *transmit* setting. Which way up a received signal is depends on the mode, and the tuner already follows that.

> **Rev is not the RTTY-R switch, and ticking it for RTTY-R will break your copy.** The tuner reads the radio's mode for itself and works out which side of mark the space tone lands on, so putting the radio into RTTY-R is already allowed for. Tick Rev on top of that and you have reversed it twice, which puts the filters back exactly the wrong way round on a normal signal. Rev is the extra flip, for a station whose own tones are the wrong way up — common enough, and the reason the box is there.
>
> So: change mode on the radio and leave Rev alone; reach for Rev only when a signal will not resolve and you suspect the station rather than your own setup.
>
> **A name to watch out for**, since you will have both in front of you:
>
> | The radio's screen | IWC's mode dropdown | What it is |
> |---|---|---|
> | **RTTY** | **RTTY-L** | Normal |
> | **RTTY-R** | **RTTY-U** | Reverse |
>
> Both are handled for you. The table is here so that a disagreement between the two displays does not look like a fault.
>
> Nothing is wrong when they disagree — they are the same mode under two naming conventions, and CW does exactly the same thing (the radio's **CW-R** is IWC's **CW-L**). The suffixes are names rather than a statement about which sideband you are on; see [If CW is new to you](../explanation/machine-morse.md#if-cw-is-new-to-you) for the CW version of the same caution. If you are ever unsure which you are in, the radio's own display is the one to believe.

> **Which way round is it on this radio?** With the IC-7300 in plain **RTTY**, the space tone arrives **above** mark in the audio — 2125 and 2295 Hz at the standard 170 Hz shift — which is what **Rev unticked** expects. That is not guesswork: it was measured on an IC-7300 MkII by tuning a steady carrier, sweeping the tuner's own mark filter to find it at 2125 Hz, then moving the dial up 500 Hz and watching the tone move up 500 Hz with it. Audio that rises as the dial rises is the lower-sideband case, and it puts space above mark.
>
> The same measurement settled something else worth knowing: **in RTTY the dial reads the mark frequency.** Put the dial on a station's mark and you are on it.
>
> **In RTTY-R the dial shows the higher tone too**, and that is the tone which arrives at the top of the pair: 2295 Hz with the menu at 2125 / 170, because the radio's menu mark is the lower tone of the pair in both modes. So in RTTY-R the tuner's **Mark** reads 2295, **From radio** shows 2295, and typing 2295 writes 2125 to the radio's menu. Checked on DDK9 on 2026-10-28, where the tone the dial was on came out at 2126 Hz in RTTY and 2552 Hz in RTTY-R with the menu at 2125 / 425. Before then the tuner put RTTY-R's tones the wrong way up, and a click on RTTY Contest landed a shift away.
>
> If you are running AFSK instead — DATA-L, DATA-U, LSB or USB, where your software makes the tones and the radio is just an SSB transceiver — the same 2125 / 2295 defaults apply, because that is what RTTY software uses. The radio's RTTY MARK menu plays no part there.

## Auto: working out what you are listening to

Press **Auto** and the tuner listens for about four seconds, then fills in all
four settings from the signal itself — the two tones, the shift between them,
which way round they are, and the speed. It is the quickest way onto an
unfamiliar station, and it is the only practical way onto one whose parameters
you have no way of knowing, which outside the amateur bands is most of them.

It needs the signal tuned in well enough that both tones are inside the
receiver's audio, and not much better than that. It does **not** need a signal
strong enough to read: it is measuring the timing of the keying, not copying the
text, so a station too weak and ragged for a decoder is usually still well within
its reach. A narrow IF helps, for the same reason it helps the figure — 300 to
500 Hz on a 170 Hz shift, wider for a wide shift, because 2125 and 2575 Hz will
not both fit through a 500 Hz filter.

**If it cannot make sense of what it hears, it says so and changes nothing.**
That is deliberate, and it is the behaviour to rely on: you press Auto exactly
when you cannot tell what you are listening to, which is when a confident-looking
wrong answer would do the most harm — it would overwrite the settings you had and
leave you nothing to go back to. So pressing it on an empty band, on SSB, or on a
data mode that is not RTTY costs you nothing but the four seconds.

There are three different kinds of doubt, and the status line distinguishes them
because they call for different things:

| What it says | What to do |
|---|---|
| It could not make sense of it | Nothing was changed. Tune the signal in better, narrow the IF, and try again. If it keeps refusing, what you are hearing is probably not RTTY — PSK and the FT modes will never satisfy it. |
| It says **only one of the two tones was in range** | Nothing was changed. You are tuned so far off that one tone has fallen outside the audio the measurement works in, so there is no pair to measure. If it moved the dial towards the signal, press **Auto** again and it will measure it properly; otherwise tune closer first. |
| It gives you figures, and adds that **which tone is mark is a guess** | The speed and both tones are measured; only which of the two is mark is uncertain. Try it, and if the text does not come out, tick **Rev**. |
| It gives you figures with no warning | Use them. |

> **How it does it, for the curious.** Every RTTY character ends with a stop
> element one and a half bits long, and that element is always mark. So runs of
> *space* are always a whole number of bits and runs of mark never quite are — and
> that one asymmetry gives up both answers at once. Measuring which yardstick
> divides the space runs most exactly gives the speed, to about a percent; whether
> the tones have to be swapped to make that work gives which one is mark. A
> station that sends a one-bit stop element instead is still measured correctly for
> speed, but the asymmetry it leans on is then simply absent, and that is the case
> where it warns you about mark.

> **Why one tone out of range gets its own answer.** It is the one failure that
> does not look like one. With both tones present, a signal Auto cannot read
> gives a low score and is refused. With only one tone present, it measures that
> tone against the loudest thing left beside it — which is a piece of the same
> tone's own skirt — and the keying in it fits a speed beautifully, so the answer
> comes back *confident* and wrong: on the bench a true 450 Hz shift at 50 baud
> was reported as 115 Hz at 100 baud, and scored 0.92 out of 1. It used to
> overwrite your shift and speed with that. It no longer writes anything at all
> in this case, and says which case it is, because the dial correction it makes
> from the tone it can hear is usually enough that a second press gets it right.

Auto measures rather than choosing from a list, so a station on no standard shift
or speed is reported as it is, shown in the box labelled *measured*, and used
that way. It will also tick or untick **Rev** for you. It does **not** write the
mark or shift to the radio's own RTTY menu, as typing them does: the radio
transmits FSK on that shift, so a 425 written for a utility station you were
listening to would go out on your next contest call. When a station's shift is
not the menu's, the status line says so — *"This signal is 451 Hz shift and the
radio's RTTY menu is 170 Hz…"* — and the filter is opened to cover both tones.
Set the menu yourself, by typing the shift, if you want the radio's own
decoder on it. From radio puts the tuner back on the menu's figures.

**And when it is sure of what it heard, it tunes the signal in.** The dial moves
so that the mark tone arrives on the tuner's **Mark** — 2125 Hz unless you have
changed it — and the status line says which way it went and by how much:
*"Moved the dial 66 Hz down to put the mark on 2125 Hz - it was arriving at
2191 Hz."* The figure then redraws upright, because the signal is now where the
filters are.

This is the most useful thing Auto does, and it is not only about saving you the
tuning. A signal sitting off-centre in the receiver's filter arrives with one
tone quieter than the other, and the speed cannot be measured from keying whose
two halves are unequal — which is why a badly tuned station can give a steady,
correct shift and a different speed on every press. Putting the signal in the
middle of the filter fixes the figure, the speed and anything decoding it, all at
once.

What it will not do: move the mark further than your **IF filter is wide**, and
never less than **500 Hz** whatever the filter is set to — beyond the passband it
is more likely a different station than a mistuning. The limit used to be a flat
500 Hz, which refused a correction of 599 Hz on a signal sitting plainly inside a
1200 Hz filter; it is the filter you are listening through that decides what
counts as the same station. It will not move at all unless it is sure, or if the
answer is within about 25 Hz, which is the limit of what it can measure; move
while you are transmitting; or move the dial in **LSB, USB or the DATA modes**,
where your own RTTY software is making the tones and has its own tuning
indicator. The exception is a DATA mode the tuner itself is holding the radio
in (**RTTY mode** in Settings, or **MODE** on RTTY Contest): there Auto moves
the dial so the mark lands on the tuner's **Mark**, the same place a click puts
it, so set the Mark to match your RTTY software (1415 for MMTTY). Turn it off altogether with *Auto also tunes the signal in* on the
Settings page.

## Your first session, step by step

1. **Set the audio device first.** The tuner uses the CW Reader's audio-device setting on the Settings page — there is only one, and on a USB-connected IC-7300 it is the radio's own USB codec. If the CW Reader works, so will this. See [Choosing the audio device](cw-reader.md#choosing-the-audio-device).
2. **Tune roughly onto a signal.** RTTY lives just below the FT8 frequencies on most bands — 14.080–14.099 on 20m is the usual hunting ground. You do not have to put the radio in RTTY first: pressing **RTTY** puts it in your RTTY mode (Settings, [RTTY Tuner](settings.md#rtty-tuner)) and puts your mode back when you close the tuner ([What the tuner changes on your radio](#what-the-tuner-changes-on-your-radio)).
3. **The filter looks after itself, within reason.** The tuner opens the IF if it is too narrow for the shift you are set to, and in RTTY it narrows it to fit once **Auto** has centred a signal. Until then it will not narrow a wide one — a 2.4 kHz filter puts half the band into the tuner at once and the figure will never settle, so narrow it yourself to something like 300–500 Hz, or press **Auto** ([IF Width, IF Shape, Filter Slot, and AF Gain](receive-transmit.md#if-width-if-shape-filter-slot-and-af-gain)).
4. **Press RTTY.** The figure starts drawing within a second or so.
5. **If you do not know the station's shift or speed, press Auto** and let it work them out ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)). On amateur RTTY you can skip this — the defaults are already right.
6. **Tune slowly** — 10 Hz steps are about right — until the cross stands upright. On a strong signal this is unmistakable; on a weak one, aim for the most upright you can get and the most equal arm lengths. If you pressed **Auto** and it was sure, this is already done: it moves the dial itself and tells you it has.
7. **Press Start in the Decode pane** and read the text ([Decoding the text](#decoding-the-text)). You can do this at any point — before tuning, even — but it has the best chance once the cross is upright.
8. **Close the dialog when you are done.** The tuner lets go of the audio device a couple of seconds later, and it also stops on its own if the page stops asking it for sweeps.

The dialog can be dragged by its title bar, like the other panels.

## Decoding the text

The **Decode** pane prints what the software is making of the two tones. Press
**Start** and the text begins to arrive; press **Stop** and it stops. It keeps
running while the panel is closed, so shutting the panel and opening it again
does not lose the copy, and a second browser or a tablet sees the same text.

There is no Mark, Shift, Speed or Rev in the Decode pane, and that is
deliberate. It uses the ones in the **Tune** column next to it. Get the cross
upright, or press **Auto** and let it work them out
([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)), and the decoder
is already listening in the right place. Change the radio's mode between
**RTTY** and **RTTY-R** and it follows that too, with nothing for you to press.
One set of settings is one thing to get right, instead of two that can disagree.

| Control | What it does |
|---|---|
| **Start / Stop** | Starts and stops the decoder. |
| **Clear** | Empties the pane. It does not stop the decoder. |
| **Figures** | Which table to use for the figures case — **ITA2**, the international one, which is what amateur RTTY uses, or **US TTY**, the American variant. The letters are identical in both; only some punctuation differs. So if the numbers come out right and the punctuation is nonsense, try the other one. |
| **Auto-scroll** | Keeps the newest text in view. Turn it off to read back without being dragged to the bottom twice a second. |

Two lines sit under the pane. The first is a readout:

```
mark 2125  space 2295 Hz   45.45 baud   rev   signal 0.82
```

Those are the tuner's figures read back from the decoder itself, so the line is
the proof that the two are in step — and `rev` appears there when the tones are
being taken the other way round, so the figure and the decoder can never quietly
disagree about which is which.

**`signal` is the figure to watch.** About **0.8** or above is a real signal;
**a third or so is hiss**.

The second line is the status, and it says one of four things: *Stopped.*,
*Decoding.*, *Listening — nothing in the tones yet.* (the squelch is holding;
there is audio, but not enough of it in the two tones to be worth printing, and
that is the decoder declining to invent text rather than a fault), or the reason
the audio device could not be opened.

Those are two lines rather than one for a reason worth knowing if you use a
screen reader: the readout changes twice a second and is **not** announced,
while the status line is, so you are told when the decoder starts copying
without having the signal figure read out over the top of the text.

**What the text is worth.** This is a machine reading tones out of noise. On a
clean signal it is close to perfect. On a marginal one it prints
plausible-looking rubbish, and there is nothing in the text itself to tell you
which of the two you are looking at — which is exactly why the signal figure is
on screen next to it. A callsign copied once at `signal 0.35` is a guess; the
same callsign three times at 0.85 is a callsign.

If the copy is poor, the fix is almost always in the Tune column rather than
here: get the cross upright, narrow the IF filter to 300–500 Hz so a neighbour
is not getting in, and check **Rev**.

**Decoding does not touch the radio.** Mode, filter and dial belong to the tuner
([What the tuner changes on your radio](#what-the-tuner-changes-on-your-radio)); pressing Start and Stop
changes nothing at all on the receiver.

## Sending

The **Send** box is in the panel so you can see where it is going to go. **It is
not built, and it does not transmit** — the text box and the button are greyed
out, with a note on them saying so.

That is not laziness about the markup. Sending CW from this app is one CI-V
command: you hand the radio a string and it keys it for you
([CW Send](cw-send.md)). **There is no equivalent for RTTY** — CI-V `17` is CW
only, and the IC-7300 has no send-this-text command for FSK. Transmitting RTTY
from the PC means driving the radio's USB keying line in step with the bits, in
real time, for every character of every line. That is a different piece of work
from anything else in here, and getting it slightly wrong puts a malformed
signal on the air rather than simply not working, so it waits until it can be
done properly and tested.

Meanwhile the radio will send RTTY on its own: **MENU » RTTY DECODE** holds
eight stored messages, which covers a contest exchange.

## Running it alongside the CW Reader

Three things now listen to the receive audio — the tuning scope, the RTTY decoder and the **CW Reader** — and all three can run at once, off the one device. This is worth saying because it did not come free: IWC opens one recording device, and until the tuner arrived the CW Reader owned it outright — whoever stopped last would have closed it under the other one, leaving a reader that looked perfectly healthy and simply never decoded another letter. The device is now shared properly and stays open until the last panel using it has finished with it.

Tuning and decoding together is the normal way to use the RTTY panel. Running the CW Reader as well you will rarely want, since the radio can only be in one mode at a time — it matters when you are switching back and forth across a band.

## Troubleshooting

| Symptom | What to try |
|---|---|
| The figure never appears and the status line mentions the audio device | The recording device could not be opened. Check the CW Reader's audio-device setting on the Settings page ([Choosing the audio device](cw-reader.md#choosing-the-audio-device)); the same causes and cures apply to both panels. |
| A blur with no shape, and the input level is near silence | Nothing is reaching the sound card. Check the radio's USB audio output level, and that Windows has not muted or switched the input. |
| A blur with a healthy input level | There is audio, but it is not RTTY at those tones. Check you are actually on a RTTY signal, then check **Shift** matches it. |
| Only one arm draws | The shift is wrong, or you are tuned far enough off that only one tone is in the filter. Press **Auto** and let it measure the shift, or try the others by hand; 170 is standard amateur, the rest are utility stations. |
| **Auto** keeps saying it cannot make sense of it | It changed nothing, so you have lost nothing. Narrow the IF, centre the signal better and try again. If it still refuses, what you are hearing is most likely not RTTY — PSK and the FT modes have no mark and space for it to find. See [Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to). |
| **Auto** filled in a shift or speed that is not one of the standard figures | That is what it measured, and it is being used as measured — the box says *measured* to make clear nobody chose it from a list. Stations drift off the published figure, and some never used one. |
| It only crosses with **Rev** ticked, on a plain amateur RTTY signal | That station is sending reversed — common enough, and exactly what Rev is for. |
| *Every* signal needs **Rev**, including ones you know are normal | Something has been reversed twice. Untick Rev and change the radio's mode instead (**RTTY** ↔ **RTTY-R**) — the tuner follows the mode by itself, so Rev is not how you tell it about the radio. |
| The figure is restless and will not settle on a strong signal | The IF filter is too wide and a neighbour is getting in. Narrow it to 300–500 Hz ([IF Width, IF Shape, Filter Slot, and AF Gain](receive-transmit.md#if-width-if-shape-filter-slot-and-af-gain)). |
| It stops by itself after a while | It stops when nothing is asking it for sweeps — a minimised or backgrounded tab will do it. Bring the page back to the front and press **RTTY** again. |
| **The radio changed mode, or the filter widened, when I opened the tuner** | That is meant to happen, and it is put back when you close the tuner. [What the tuner changes on your radio](#what-the-tuner-changes-on-your-radio) says exactly what it does and how to turn it off. |
| **Auto** moved my dial | Also meant to happen, when it is sure of the signal: it puts the mark tone onto the tuner's Mark so the figure stands upright and the speed can be measured. It says what it moved. Turn it off with *Auto also tunes the signal in* on the Settings page ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)). |
| **Auto** changed the tuner's shift but the radio's menu still says 170 | Meant to happen. Auto never writes the radio's RTTY menu, because the radio transmits FSK on it ([Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to)). Type the shift if you want it there. |
| **Auto** said the figures but did not move the dial | It only moves in **RTTY-L** or **RTTY-U**, or in a DATA mode the tuner is holding the radio in — never in SSB, or in DATA you chose yourself, where your own software owns the tuning — and only when it is sure, the correction is more than about 25 Hz, no further than your IF filter is wide (and never less than 500 Hz), and you are not transmitting. |
| **The decoder prints nothing, and the status line says *nothing to decode*** | The squelch is holding because the two tones are not strong enough to be worth printing. Check the `signal` figure: a third or so is hiss. Tune for the cross, and narrow the IF filter so a neighbour is not sharing the passband. |
| **The decoder prints, but it is gibberish** | Something is wrong in the Tune column rather than the Decode pane. In order of likelihood: the cross is not upright, **Rev** is wrong (try it both ways — reversed RTTY is common), or the shift does not match. Press **Auto** and let it measure. A `signal` figure below about 0.5 will produce rubbish whatever the settings. |
| **Numbers decode correctly but punctuation does not** | Wrong figures table. Switch **Figures** between **ITA2** and **US TTY** ([Decoding the text](#decoding-the-text)). |
| **The Send box is greyed out** | Sending is not built. [Sending](#sending) says why. |
| The *spectrum* freezes while you are setting the tones on the radio | Expected. The radio stops sending scope data while its SET menu is open, and resumes a moment after you leave it — see [Common problems](../how-to/troubleshooting.md#common-problems). Setting Mark and Shift here instead writes them to the radio without the trip to the front panel. |

## What the tuner changes on your radio

The figure is drawn from whatever audio the receiver happens to be passing, and
it has no way of knowing that the audio is wrong. In CW with a 250 Hz filter it
will draw a perfectly convincing cross out of one tone and the *skirt* of the
other, and there is nothing in the picture to tell you so. That is worth knowing
because it cost a bench session: in CW mode on a narrow filter, **Auto** measured
a 450 Hz station's shift as about 100 Hz, confidently, and it was not wrong — it
was answering honestly about the only audio it was given.

So the tuner sets up what it needs, and puts it back:

| | |
|---|---|
| **Mode** | When the tuner starts, VFO A goes to your **RTTY mode** (Settings, [RTTY Tuner](settings.md#rtty-tuner)) from any other mode, the other sideband included. While it is open it puts it back if a band change or anything else moves it to another kind of mode, but a change to the other sideband (RTTY-U for RTTY-L, DATA-U for DATA-L) is left as you set it. Until now the other sideband was left alone when the tuner started too. The default is RTTY-L. |
| **Twin PBT** | Centred, because every width decision assumes the passband is where the noise sweep measured it. |
| **IF filter** | Widened if it is too narrow to have carried the pair, judged from the middle of the radio's passband ([RTTY Tuner](settings.md#rtty-tuner) says where that is). In RTTY, once **Auto** has found a signal and centred it, narrowed to the narrowest that carries it; before that, and always in DATA, only ever widened. |
| **The radio's RTTY menu** | Written when you type or pick a Mark or Shift in an FSK mode, so the radio's own decoder agrees. **Never by Auto**, and never restored, because it is yours: the radio transmits FSK on it. |
| **Putting it back** | Mode, filter and PBT, when the tuner stops (not a filter width you set by hand while it was open, until you press **AUTO** beside WIDTH, [RTTY Contest](rtty-contest.md#rtty-contest)) — closing the dialog, closing the tab, or the app shutting down. It is held on the server rather than in the browser, so reloading the page does not lose the record of what you had. |
| **Turning it off** | *Set RTTY mode when the tuner starts*, on the Settings page under **RTTY Tuner**. |

**The mode won't change while the tuner is open.** That is the tuner holding it. A box beside the mode buttons says so: *The RTTY tuner is open, so the mode stays in RTTY-L. Close the tuner to change mode.* It shows on every page with mode buttons, so you see it even when the tuner is open in another window. To keep the tuner open and choose the mode yourself, switch off **RTTY tuner sets and holds the mode** in [Quick settings](settings.md#quick-settings).

Whatever it changes, it tells you in the status line under the figure — *"Mode set
to RTTY-L. IF width 250 Hz was too narrow for 450 Hz shift; widened to 550 Hz."*
If you were already in RTTY with a sensible filter, it says nothing, because
nothing happened.

Auto's dial move is the third thing it changes, and it has its own switch:
[Auto: working out what you are listening to](#auto-working-out-what-you-are-listening-to).

## Contest Mode: the tuner on its own

If you are contesting, you almost certainly have a decoder already — MMTTY,
2Tone, or the one built into your logger — and the thing those cannot draw is
the crossed figure. **RTTY Contest Mode**, on the Settings page under **RTTY
Tuner**, gives you just that: the tone controls, the scope and its two readout
lines, in a narrow panel, with **Decode** and **Send** left out.

Two things come with it:

- **The panel stops changing size.** The two lines under the figure are the
  status line and the readouts, and their text changes length as the tuner
  reports — *"Stopped."* one moment and *"Auto: shift 450, 45.45 baud, moved
  −599 Hz"* the next. Each change used to reflow the panel and shift the scope
  under the mouse that was tuning it. In Contest Mode both lines keep two
  lines' worth of height whatever they say.
- **The decoder stops.** Hiding the **Decode** pane hides its **Stop** button
  with it, so turning Contest Mode on stops the decoder rather than leaving it
  running where nothing can stop it. Turn Contest Mode off and press **Start**
  again to get it back.

Everything else is unchanged: **Auto** and **From radio** are still there,
**Tones only** still shrinks it to the figure alone, and the panel still pops
out into a window of its own ([Pop-out windows](main-panel.md#pop-out-windows)) at whatever size
you leave it. The same switch, under the same name, is in Yaesu Web Control —
where there is no decode pane to leave out, so it hides the hint text and
steadies the two lines.
