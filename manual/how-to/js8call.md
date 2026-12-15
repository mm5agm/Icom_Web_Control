# Use JS8Call

## JS8Call

JS8Call controls the radio through IWC the same way WSJT-X does, so IWC keeps the COM port and JS8Call goes through it.

**Setup:**

1. Install JS8Call from [js8call.com](http://js8call.com/).
2. In IWC, open **Application Setup**. In the **Application 6** card, check the **Command Line** matches where JS8Call is installed (default: `"C:\Program Files\js8call\bin\js8call.exe"`), tick **Show** and click **Save**.
3. A **JS8Call** button appears in the top bar. Green = running, red = not running. Click it to launch.
4. In JS8Call, open **File → Settings → Radio** and set **Rig: Hamlib NET rigctl**, **Network Server: localhost:4532** and **PTT Method: CAT**. Click **Test CAT**; it should go green.
5. Under **Settings → Audio**, set **Input** and **Output** to the radio's **USB Audio CODEC**. IWC doesn't carry the audio: JS8Call sends it straight to the radio.

**No transmit audio?** Check that JS8Call's **Output** is still the USB Audio CODEC (a reinstall or a Windows update can change it), that the CODEC isn't muted or at zero in Windows **Sound settings**, and on the radio that **DATA MOD** is **USB** and **USB MOD Level** is above 0. Watch the ALC meter while transmitting.
