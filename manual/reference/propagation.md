# Propagation

## Propagation

*New in v1.7.1-pre4.*

The Propagation page shows the solar and band-condition figures from N0NBH's free feed at [hamqsl.com](https://www.hamqsl.com/solar.html), the numbers behind the familiar solar banner. It is made for a second monitor or a quick look. Open it from **Propagation** at the top of the **Spot Map** ([9.6](spot-map.md#spot-map-psk-reporter)); it opens in a panel over the map, and **Pop out** moves it to a window of its own. (*v1.7.1-pre5: it is no longer in the Menu or the Classic menu bar.*)

**The figures table** shows each figure, its value now, and a few words on what it means:

- **Solar flux (SFI)**: higher is better for the high bands. Under 80, 10 m and 12 m are mostly closed; over 170, 10 m and even 6 m F2 are possible.
- **K index** and **A index**: how disturbed the Earth's magnetic field is. Low is quiet; a K of 5 or more is a storm (G1 to G5), which hurts HF, especially on polar paths.
- **X-ray**: the sun's X-ray class. An M or X flare can black out HF on the daylit side for minutes to hours.
- **Sunspots**, **Solar wind** (km/s), **Bz** (nT; strongly southward, below −5, makes storms likelier) and **Noise** (N0NBH's estimate of the band noise, in S units).
- **MUF**, when the feed has a figure.

**HF band conditions** gives N0NBH's Good, Fair or Poor for each group of bands, by day and by night. **VHF** says whether aurora or sporadic E is open. These are N0NBH's estimate for the whole world, not for your path, so treat them as a guide. The words are always written out as well as coloured.

**How fresh it is:** the line under the title gives the time N0NBH updated the figures and when IWC fetched them. N0NBH updates the feed every few hours. IWC fetches it at most once an hour, however many windows are open, and the page checks for new figures every 15 minutes. **Refresh** at the bottom asks again straight away, but you still get the hour-old copy until the hour is up.

**Notes:**

- The PC running IWC needs the internet. If it can't reach hamqsl.com, the page says so, keeps showing the last figures it had, and tries again.
- The page never touches the radio. Left open on its own, it keeps IWC running, like the main page does.
- Figures by Paul Herrman N0NBH, hamqsl.com.
