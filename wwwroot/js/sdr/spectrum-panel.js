// Icom Web Control – Spectrum Panel
// UI module — DOM access is intentional and correct here.
// Owns a single <canvas> element that is divided into two rendering zones:
//   Top 45%  — spectrum trace (line graph of dBFS vs frequency)
//   Bottom 55% — waterfall  (scrolling time–frequency heatmap)
//
// Frequency axis labels are computed from the VFO frequency reported by
// SdrSpectrumPipeline so the display is always centred on the current band.

import { autoModeForHz } from '../ui/band-plan.js';
import { tuningStep } from '../ui/tuning-step.js';
import { formatTuningStep } from '../tuning/tuning-step-store.js';
import { sendCallToLogger } from '/js/loggers/logger-callsign.js';
import { forSpectrum, capSpots, onRbnSpectrumChange } from '/js/dx/rbn-spots.js';

// Drag-to-tune: CSS pixels a press may wander and still count as a click,
// and the shortest gap between frequency writes while dragging.
const TUNE_DRAG_DEADZONE_PX = 4;
const TUNE_DRAG_SEND_MS     = 60;

/** True when a and b are the same mode on opposite sidebands, for the pairs
 *  where that is an operator's choice rather than the band plan's: CW-U/CW-L
 *  and RTTY-L/RTTY-U. */
function sameModeReversed(a, b) {
    const base = m => (m === 'CW-U' || m === 'CW-L') ? 'CW'
                    : (m === 'RTTY-L' || m === 'RTTY-U') ? 'RTTY'
                    : null;
    return a !== b && base(a) !== null && base(a) === base(b);
}

export class SpectrumPanel {

    /**
     * @param {string} canvasId       ID of the <canvas> element to render into.
     * @param {string} containerId    ID of the wrapper element to show/hide.
     * @param {number} initialVfoHz   Starting VFO frequency in Hz.
     * @param {string} vfo            "A" or "B" — which VFO this panel represents.
     *                                Click-to-tune and wheel-tune target the
     *                                /api/cat/frequency/{a|b} endpoint accordingly.
     */
    constructor(canvasId, containerId, initialVfoHz = 14_074_000, vfo = 'A') {
        this._canvasId    = canvasId;
        this._containerId = containerId;
        this._vfo         = (vfo === 'B') ? 'B' : 'A';   // normalise + default
        this._vfoLower    = this._vfo.toLowerCase();      // "a"/"b" for URL paths
        this._vfoHz       = initialVfoHz;
        this._status      = 'unconfigured';

        // Waterfall state: ImageData that is scrolled down one row per frame.
        this._waterfallData = null;
        this._waterfallRows = 0;
        this._waterfallCols = 0;

        // Waterfall scroll speed — 1 scrolls a row every incoming FFT frame
        // (full speed, the original fixed behaviour); higher values skip
        // frames so the waterfall scrolls slower, e.g. 4 = one row every 4th
        // frame. The spectrum trace above it still updates every frame — this
        // only throttles the waterfall's fall-through rate. Requested by a
        // reporter who found the default too fast to read at a glance.
        // Persisted per-VFO like the split ratio.
        this._waterfallSpeed = this._loadWaterfallSpeed();
        this._waterfallFrameCounter = 0;

        // Waterfall brightness — a dB offset added to each bin before it is
        // mapped to a thermal colour. 0 = no lift (raw Low/High window); higher
        // values push weak signals further up the colour scale so a dark
        // waterfall brightens. This is YWC's old "gain" brightening as a
        // dedicated slider, independent of the spectrum trace. Persisted
        // per-VFO like the scroll speed and split ratio.
        this._wfBrightDb = this._loadWaterfallBrightness();
        this._look = this._loadLook();   // 'classic' or 'sharp' look (value 'audio'; see setLook)

        this._errorDetail = null;

        // Last received spectrum data; held so the canvas can be redrawn on resize.
        // This is the *averaged* trace (see _applyAveraging) — the raw IC-7300
        // sweep is too noisy frame-to-frame to display directly.
        this._lastBins    = null;
        this._lastCentreHz = 0;
        this._lastSpanHz   = 0;

        // Two-stage spectrum smoothing, because the raw IC-7300 sweep is both
        // jittery in time *and* grassy across frequency:
        //   1. Temporal (EMA) — blend each sweep into a running average to kill
        //      frame-to-frame flicker. _avgBins is that average; _specAvgWeight is
        //      the new-frame weight (1 = off, lower = smoother/slower).
        //   2. Spatial — a short moving average across adjacent bins that turns the
        //      noise-floor grass into a smooth curve. _specSmoothRadius is the
        //      half-window (0 = off, 2 = 5-bin window). Kept separate from the EMA
        //      so it doesn't compound over successive frames. _smoothOut is the
        //      reused output buffer.
        // Both reset cleanly on a retune so the old band never ghosts into the new.
        this._avgBins         = null;
        this._specAvgWeight   = SpectrumPanel.DEFAULT_SPEC_AVG;
        this._smoothOut       = null;
        this._specSmoothRadius = SpectrumPanel.DEFAULT_SPEC_SMOOTH;

        // DX cluster spots overlaid on the spectrum. Each entry is the JSON
        // shape from /api/dxcluster/spots — { callsign, frequencyHz, spotter,
        // comment, receivedUtc }. Only spots within the current span are
        // drawn; clicks within a few pixels of a spot QSY to it precisely.
        this._spots = [];
        onRbnSpectrumChange(() => this.redraw());

        // DX cluster connection status — shown as a small badge in the
        // top-right of the spectrum canvas. Updated by setDxStatus().
        this._dxStatus = 'off';
        this._dxDetail = '';

        // Crosshair state — null when mouse is outside the canvas.
        this._crosshairX  = null;
        this._crosshairY  = null;

        // Persistent cursor: a "bookmarked" frequency the operator dropped
        // with Shift+click. Stays on the spectrum until cleared even as
        // the user tunes elsewhere — useful for marking a station you want
        // to come back to. null when no cursor is set.
        this._pinnedCursorHz = null;

        // Band-plan segment data for marker overlay (CW / FT8 / SSB / RTTY etc.
        // tick marks under the spectrum). Set via setBandPlan(); shape is the
        // region-specific subset of BAND_PLANS, e.g. BAND_PLANS.Region1.
        this._bandPlan = null;

        this._resizeObserver = null;

        // Panel height. Off until enableHeightControl() is called, so a host
        // that sizes the container itself is left alone. See the panel-height
        // section below.
        this._heightPersist   = false;
        this._heightSaveTimer = null;
        this._onHeightChange  = null;

        // The height we last asked for, which is NOT always the height the
        // container measures: the whole panel is display:none until the SDR
        // streams (see setStatus), and a hidden element measures 0. Without
        // this, a saved height would read back as the default on every page
        // load, and the preset control would say "Normal" while the panel was
        // in fact set to 560.
        this._panelH = null;

        // The resize grip, once a page attaches one (attachResizeGrip).
        this._grip = null;

        // Spectrum/waterfall split ratio — fraction of canvas height given to
        // the spectrum trace (top zone); remainder goes to the waterfall.
        // Persisted per-VFO in localStorage so the operator can give the
        // spectrum more vertical room for low-signal work without losing
        // the setting on reload.
        this._splitRatio = this._loadSplitRatio();
        this._splitterDragging = false;

        // A watch panel refreshed only by cross-band peeks gets one waterfall
        // row per peek, so its waterfall stays all but empty: the trace takes
        // the whole panel instead (setWaterfallHidden). The split is kept.
        this._wfHidden = false;

        // dB range — vertical scale of the spectrum trace, in dBFS. These are the
        // actual render window; with auto-floor on (below) they are recomputed
        // every sweep. Default fallback only, used until the first frame arrives.
        this._dbMin = -120;
        this._dbMax = 0;

        // Auto noise-floor tracking. The IC-7300 scope streams a fixed 0–160
        // amplitude trace, so the meaningful thing to control is how tall the
        // *peaks* are, not where the absolute floor sits. With auto-floor on we
        // measure the noise floor each sweep and pin it a few dB above the bottom
        // edge; the operator's single "Range" control then sets how much dB of
        // headroom sits above it (smaller = taller peaks). This removes the old
        // Floor/Range coupling where widening the span slid the noise off-screen —
        // the floor now follows the noise no matter what Range is.
        //   _autoFloorDb  — the EMA-smoothed measured noise floor (null until the
        //                   first frame, and reset on retune so it snaps to the
        //                   new band rather than drifting across).
        //   _rangeDb      — dB span from the pinned floor to the top of the scale.
        this._autoFloor   = true;
        this._autoFloorDb = null;
        this._rangeDb     = SpectrumPanel.DEFAULT_SPEC_RANGE;

        // Garbage-collect the pre-v2.4.0 client-side dB-range persistence.
        // The server now owns this via /api/sdr/dsp/{vfo}; the old key would
        // just sit forever in users' browsers otherwise. Safe to remove
        // unconditionally — removeItem on a missing key is a no-op.
        try { localStorage.removeItem('iwc.spectrumDbRange.' + this._vfo); }
        catch (e) { /* localStorage may be unavailable */ }

        this._init();
    }

    // Load persisted split ratio for this VFO. Clamped to a reasonable band
    // so a corrupt value can't make either zone vanish entirely.
    _loadSplitRatio() {
        try {
            const raw = localStorage.getItem('iwc.spectrumSplit.' + this._vfo);
            const v = parseFloat(raw);
            if (isFinite(v) && v >= 0.15 && v <= 0.85) return v;
        } catch (e) { /* localStorage may be unavailable */ }
        return 0.45;
    }

    _saveSplitRatio() {
        try {
            localStorage.setItem('iwc.spectrumSplit.' + this._vfo, this._splitRatio.toFixed(3));
        } catch (e) { /* localStorage may be unavailable */ }
    }

    /** Hide the waterfall and give the trace the whole panel, or bring it back. */
    setWaterfallHidden(hidden) {
        hidden = !!hidden;
        if (hidden === this._wfHidden) return;
        this._wfHidden = hidden;
        this._splitterDragging = false;
        this._waterfallData = null;  // starts afresh when it comes back
        if (this._lastBins) this._render();
    }

    get waterfallHidden() { return this._wfHidden; }

    // ── Panel height ─────────────────────────────────────────────────────────
    //
    // The canvas takes its height from its container (see _sizeCanvas), so
    // "resize the panel" means "set the container's height and let the
    // ResizeObserver do the rest".
    //
    // This used CSS `resize: vertical` at first, letting the browser draw the
    // handle. That shipped to the bench and failed there: the browser puts its
    // handle in the bottom-right CORNER, which on a 1920x1080 window sits
    // below the fold at the default height and moves further off-screen every
    // time the panel is made taller — so growing the panel pushed its own
    // control out of reach, and shrinking it again meant hunting for an almost
    // invisible 16px triangle on a dark card. Miss it and you hit the canvas,
    // which is click-to-tune, so a missed grab moved the radio.
    //
    // attachResizeGrip replaces it with a grip we draw ourselves, the full
    // width of the panel, which can also take the keyboard. Note the verified
    // behaviour was never the resize itself — that always worked in both
    // directions; it was only ever reachability.
    //
    // Persistence is opt-in through enableHeightControl() rather than
    // automatic, because not every host wants it: a container sized to fill
    // its window has a height of its own already, and putting a saved pixel
    // height back would fight it.

    _clampPanelHeight(px) {
        const v = Math.round(Number(px));
        if (!isFinite(v)) return SpectrumPanel.DEFAULT_PANEL_H;
        return Math.max(SpectrumPanel.MIN_PANEL_H,
               Math.min(SpectrumPanel.MAX_PANEL_H, v));
    }

    _loadPanelHeight() {
        try {
            const v = parseInt(localStorage.getItem('iwc.spectrumHeight.' + this._vfo), 10);
            if (isFinite(v) && v >= SpectrumPanel.MIN_PANEL_H && v <= SpectrumPanel.MAX_PANEL_H) return v;
        } catch (e) { /* localStorage may be unavailable */ }
        return SpectrumPanel.DEFAULT_PANEL_H;
    }

    _savePanelHeight(px) {
        try {
            localStorage.setItem('iwc.spectrumHeight.' + this._vfo, String(this._clampPanelHeight(px)));
        } catch (e) { /* localStorage may be unavailable */ }
    }

    /** The canvas's container — the element whose height this panel occupies. */
    _panelWrap() {
        return document.getElementById(this._canvasId)?.parentElement ?? null;
    }

    // Debounced so a drag writes once when it settles rather than on every
    // frame of the drag. 250 ms is the same settle time the dialog
    // resize store uses.
    _queueHeightSave() {
        if (!this._heightPersist) return;
        clearTimeout(this._heightSaveTimer);
        this._heightSaveTimer = setTimeout(() => {
            const h = this.getPanelHeight();
            this._savePanelHeight(h);
            try { this._onHeightChange?.(h); } catch { /* handler's problem, not ours */ }
        }, 250);
    }

    /**
     * Put the operator's saved height back and start persisting changes to it.
     * Call once per panel, from the page that owns the resizable container.
     */
    enableHeightControl() {
        this._heightPersist = true;
        this.setPanelHeight(this._loadPanelHeight());
    }

    /**
     * Notified with the new height (px) shortly after the operator changes it,
     * however they changed it. Lets a page keep a preset control in step with
     * a height that was reached by dragging the corner instead.
     */
    setHeightChangeHandler(fn) { this._onHeightChange = fn; }

    /** Current panel height in px, clamped; the default if there is no container. */
    getPanelHeight() {
        const wrap = this._panelWrap();
        const h = wrap ? wrap.clientHeight : 0;
        if (h > 0) return this._clampPanelHeight(h);
        return this._panelH ?? SpectrumPanel.DEFAULT_PANEL_H;
    }

    /**
     * Set the panel height in px. The ResizeObserver installed in _init picks
     * the change up and does the canvas resize, waterfall rebuild, repaint and
     * save, so this deliberately does none of those itself.
     */
    setPanelHeight(px) {
        const h = this._clampPanelHeight(px);
        this._panelH = h;
        const wrap = this._panelWrap();
        if (!wrap) return;
        wrap.style.height = h + 'px';
    }

    /**
     * Make `grip` resize this panel: press and drag it, or focus it and use
     * the arrow keys. The element is expected to be a full-width strip under
     * the canvas, so there is nothing to hunt for and nothing to miss.
     *
     * Pointer events rather than mouse events, so a finger on a tablet works
     * the same as a mouse; pointer capture so the drag survives the pointer
     * leaving the strip, which it does immediately in practice.
     */
    attachResizeGrip(grip) {
        if (!grip) return;
        this._grip = grip;

        let activeId = null, startY = 0, startH = 0;

        const end = () => {
            if (activeId === null) return;
            try { grip.releasePointerCapture(activeId); } catch { /* already gone */ }
            activeId = null;
            grip.classList.remove('dragging');
            document.body.classList.remove('spectrum-resizing');
        };

        grip.addEventListener('pointerdown', (e) => {
            if (e.pointerType === 'mouse' && e.button !== 0) return;
            activeId = e.pointerId;
            // pageY, not clientY. Shrinking the panel makes the document
            // shorter, which makes the browser clamp the scroll position,
            // which slides the whole page down under a stationary pointer.
            // Measured in viewport coordinates each drag pixel is then partly
            // cancelled by that slide, so the panel crawls downward and feels
            // stuck — and only ever when shrinking, because growing the page
            // never clamps. pageY includes the scroll offset, so it stays
            // true no matter what the scroll position does mid-drag.
            startY   = e.pageY;
            startH   = this.getPanelHeight();
            try { grip.setPointerCapture(e.pointerId); } catch { /* not fatal */ }
            grip.classList.add('dragging');
            // Stops the drag selecting the page text it passes over.
            document.body.classList.add('spectrum-resizing');
            // preventDefault below suppresses the browser's default
            // mousedown behaviour, and giving this element the focus is part
            // of that behaviour — so without this line the grip can never be
            // focused by clicking it, and every key press goes to the page
            // instead. That is what made the arrow keys look dead and
            // PageUp/PageDown scroll the whole window.
            // preventScroll matters: focusing a partly-visible grip would
            // otherwise scroll it into view, and the drag maths is now tied to
            // the scroll position, so the panel would jump the moment it was
            // grabbed.
            grip.focus({ preventScroll: true });
            e.preventDefault();
        });

        grip.addEventListener('pointermove', (e) => {
            if (e.pointerId !== activeId) return;
            this.setPanelHeight(startH + (e.pageY - startY));
            this._syncGripAria();
        });

        grip.addEventListener('pointerup', end);
        grip.addEventListener('pointercancel', end);
        grip.addEventListener('lostpointercapture', end);

        // Keyboard, which the browser's own handle never offered. Voice and
        // screen-reader operators are a real part of this audience, so a
        // mouse-only control is not good enough on its own.
        grip.addEventListener('keydown', (e) => {
            const step = e.shiftKey ? 50 : 10;
            let h = null;
            switch (e.key) {
                case 'ArrowDown': h = this.getPanelHeight() + step; break;
                case 'ArrowUp':   h = this.getPanelHeight() - step; break;
                case 'PageDown':  h = this.getPanelHeight() + 100;  break;
                case 'PageUp':    h = this.getPanelHeight() - 100;  break;
                case 'Home':      h = SpectrumPanel.MIN_PANEL_H;    break;
                case 'End':       h = SpectrumPanel.MAX_PANEL_H;    break;
                default: return;
            }
            e.preventDefault();
            this.setPanelHeight(h);
            this._syncGripAria();
            this.ensureGripVisible();
        });

        // Double-click the grip to go back to the default height — the quick
        // way out of a size that turned out to be wrong.
        grip.addEventListener('dblclick', (e) => {
            e.preventDefault();
            this.setPanelHeight(SpectrumPanel.DEFAULT_PANEL_H);
            this._syncGripAria();
        });

        grip.setAttribute('aria-valuemin', String(SpectrumPanel.MIN_PANEL_H));
        grip.setAttribute('aria-valuemax', String(SpectrumPanel.MAX_PANEL_H));
        this._syncGripAria();
    }

    /**
     * Bring the grip back into view if a height change has pushed it off the
     * bottom of the window. A full-width grip is easy to see and easy to hit,
     * but it still lives at the bottom EDGE of the panel, so making the panel
     * taller moves it down — the same trap that made the browser's corner
     * handle unusable. Only for changes the operator made from somewhere else
     * (the preset box, the arrow keys): during a drag the pointer is already
     * on the grip, and scrolling under a live drag would be horrible.
     */
    ensureGripVisible() {
        const grip = this._grip;
        if (!grip) return;
        const r = grip.getBoundingClientRect();
        const margin = 8;
        if (r.bottom > window.innerHeight - margin || r.top < margin) {
            grip.scrollIntoView({ block: 'nearest', behavior: 'smooth' });
        }
    }

    /** Keep the grip's reported value in step with the height it controls. */
    _syncGripAria() {
        if (!this._grip) return;
        const h = this.getPanelHeight();
        this._grip.setAttribute('aria-valuenow', String(h));
        this._grip.setAttribute('aria-valuetext', h + ' pixels tall');
    }

    // Valid waterfall speed divisors — 1 (full speed) through 128 (1/128
    // speed). Index into this array (not the divisor itself) is what the
    // UI slider in Index.cshtml drags across, since the divisors themselves
    // aren't evenly spaced.
    static WATERFALL_SPEEDS = [1, 2, 4, 8, 16, 32, 64, 128];

    // Default temporal-averaging weight — the fraction of each new sweep blended
    // into the running average. Lower = calmer/slower. 1 disables it. Kept fairly
    // responsive (0.7) because the spatial stage below removes the grass, so the
    // EMA only has to take the edge off flicker rather than carry all the smoothing.
    static DEFAULT_SPEC_AVG = 0.7;

    // Default spatial-smoothing half-window, in bins. 0 = off; 2 = a 5-bin moving
    // average, enough to smooth the noise-floor grass without visibly widening
    // real signals across the 475-point sweep.
    static DEFAULT_SPEC_SMOOTH = 2;

    // Auto noise-floor parameters:
    //   DEFAULT_SPEC_RANGE   — dB of headroom above the pinned floor (the "Range"
    //                          slider's default); ~60 dB shows band noise plus
    //                          strong signals without clipping SSB peaks.
    //   AUTOFLOOR_PERCENTILE — which order-statistic of the sweep is taken as the
    //                          noise floor. Most bins are noise, so a low
    //                          percentile lands in it while ignoring signal peaks.
    //   AUTOFLOOR_MARGIN_FRAC— where the noise floor is parked, as a fraction of
    //                          the spectrum height up from the bottom edge. A
    //                          *fraction* (not a fixed dB) is what keeps the floor
    //                          in the same spot at any Range — a fixed dB margin
    //                          would shrink to a smaller slice as Range grows and
    //                          the floor would sink. 0.15 sits it just above the
    //                          frequency-axis labels, near the top of the waterfall.
    //   AUTOFLOOR_SMOOTH     — EMA weight for the floor estimate; low = calm scale
    //                          that doesn't bounce as the noise wanders sweep-to-sweep.
    static DEFAULT_SPEC_RANGE    = 60;
    static AUTOFLOOR_PERCENTILE  = 0.15;
    static AUTOFLOOR_MARGIN_FRAC = 0.05;
    static AUTOFLOOR_SMOOTH      = 0.1;

    // Height in px reserved at the bottom of the spectrum zone for the frequency-
    // axis labels. The trace maps into the area above this; _drawFrequencyAxis
    // paints its strip into it. Kept as one constant so the two never disagree.
    static AXIS_H = 20;

    /**
     * How much of a spectrum zone `specH` px tall to give the frequency axis.
     *
     * Zero once the zone is too short to spare it. The axis is a fixed 20px,
     * so on a very short panel it would take most of the spectrum zone and
     * leave the trace a sliver — labels nobody asked for, crowding out the
     * one thing the panel is for. Below twice its own height it steps aside
     * and the trace uses the whole zone; the axis is a convenience, the trace
     * is the point.
     */
    static axisHeightFor(specH) {
        return specH < SpectrumPanel.AXIS_H * 2 ? 0 : SpectrumPanel.AXIS_H;
    }

    // Panel height limits, in CSS pixels of canvas — the whole panel, trace and
    // waterfall together, which _splitRatio then divides between them.
    //
    // DEFAULT_PANEL_H is the height this panel was fixed at before it became
    // adjustable, so an operator who never touches the control sees exactly
    // what they saw before. MIN keeps the frequency-axis strip (AXIS_H) from
    // crowding out the trace above it.
    //
    // MAX is a guard rather than a measured limit. Both waterfall costs per
    // frame — the copyWithin row shift and the putImageData — are linear in
    // W x wfH, so dragging the panel to four times the height is four times
    // the per-frame pixel work. That is nothing on a desktop and may well be
    // something on the Pi/Docker rig, which is why there is a ceiling at all.
    // Requested by Bruce VK2RT on Yaesu Web Control (discussion #171), and
    // ported here unchanged.
    // The floor was 160, then 80, and is now 40: each time because the bench
    // found the panel would not go as short as an operator wanted, and a short
    // panel is a legitimate thing to want when the waterfall is only there to
    // be glanced at. What used to stop it was the frequency-axis strip — a
    // fixed 20px out of the spectrum zone, which at a short panel is most of
    // it. axisHeightFor now drops the axis when the zone is too small to spare
    // it, so the trace keeps its room and the panel can keep going down.
    static MIN_PANEL_H     = 40;
    static MAX_PANEL_H     = 1000;
    static DEFAULT_PANEL_H = 280;   // 126px spectrum + 154px waterfall at the default split

    // VFO marker colour. Magenta because it is the only hue this panel does not
    // already spend: the trace, the pinned cursor and the crosshair are all blue
    // or cyan, the FIX badge and band edges are amber, and the out-of-band shade
    // is red. A blue marker line is legible on a quiet sweep and lost on a busy
    // one, which is the opposite of when it is needed.
    static VFO_MARKER      = 'rgba(255, 60, 170, 0.95)';
    static VFO_MARKER_TEXT = '#ff9ed8';

    _loadWaterfallSpeed() {
        try {
            const v = parseInt(localStorage.getItem('iwc.waterfallSpeed.' + this._vfo), 10);
            if (SpectrumPanel.WATERFALL_SPEEDS.includes(v)) return v;
        } catch (e) { /* localStorage may be unavailable */ }
        return 1;
    }

    _saveWaterfallSpeed() {
        try {
            localStorage.setItem('iwc.waterfallSpeed.' + this._vfo, String(this._waterfallSpeed));
        } catch (e) { /* localStorage may be unavailable */ }
    }

    /**
     * Set how many incoming FFT frames the waterfall waits between scrolling
     * a new row — 1 = every frame (full speed), 4 = one row every 4th frame
     * (1/4 speed), etc. The spectrum trace is unaffected; it always updates
     * on every frame. Invalid values are ignored.
     * @param {number} divisor  One of SpectrumPanel.WATERFALL_SPEEDS.
     */
    setWaterfallSpeed(divisor) {
        const d = parseInt(divisor, 10);
        if (!SpectrumPanel.WATERFALL_SPEEDS.includes(d)) return;
        this._waterfallSpeed = d;
        this._waterfallFrameCounter = 0;
        this._saveWaterfallSpeed();
    }

    // ── View geometry ────────────────────────────────────────────────────────
    //
    // Every overlay maps Hz→x across the canvas, and they must all agree on
    // which slice of spectrum the canvas is showing. That slice is NOT always
    // centred on the VFO:
    //
    //   Centre mode  — the radio sweeps around the VFO but does NOT centre on
    //                  it. In SSB it centres on the passband, a fixed 1.5 kHz
    //                  off the carrier: measured 2026-08-30 as VFO-1500 on 40m
    //                  LSB and VFO+1500 on 20m DATA-U. The two readings had IF
    //                  widths of 3600 and 500 Hz, so the offset is the
    //                  sideband's carrier point and not half the filter. The
    //                  VFO marker is drawn at its true offset, which is why it
    //                  does not sit dead centre in SSB - correct, not a bug.
    //   Fixed/scroll — the sweep is a band segment that stays put while the VFO
    //                  moves inside it. The waveform header carries the segment's
    //                  own lower/upper edges, which CivScopeAssembler averages
    //                  into the sweep's centreHz.
    //
    // Drawing everything from _vfoHz pinned the VFO to the middle of the canvas
    // and slid the scale under it, which is exactly what a Fixed-mode operator
    // sees as "the scope shifts to keep the cursor centred". Read the centre
    // from the sweep and Fixed mode draws where the radio says it is.

    /**
     * Centre frequency of the window currently on the canvas, in Hz. Falls back
     * to the VFO until a sweep has reported a centre.
     */
    _viewCentreHz() {
        return this._lastCentreHz > 0 ? this._lastCentreHz : this._vfoHz;
    }

    /**
     * Frequency at the left edge of the canvas, in Hz.
     * @param {number} [spanHz] Span to use; defaults to the last sweep's.
     */
    _viewLeftHz(spanHz = this._lastSpanHz) {
        return this._viewCentreHz() - spanHz / 2;
    }

    /**
     * True when the window tracks the VFO, so tuning re-centres the display.
     * Fixed and the two scroll modes leave the window where it is.
     */
    _viewFollowsVfo() {
        return this._scopeMode === undefined || this._scopeMode === 'CENT';
    }

    /** Returns the current waterfall speed divisor (1 = full speed). */
    getWaterfallSpeed() { return this._waterfallSpeed; }

    // Waterfall brightness range, in dB of lift. 0 = off; MAX chosen so a
    // signal sitting on the noise floor can be pushed near full colour.
    static WATERFALL_BRIGHT_MAX = 60;

    // Look: 'classic' (the default) is the filled, smoothed trace. 'audio'
    // draws like the audio waterfall: a thin line with no spatial smoothing
    // and no fill, and a waterfall in the audio waterfall's black, blue,
    // yellow, red and white whose colours span the trace's own window.
    static LOOKS = ['classic', 'audio'];

    _loadLook() {
        try {
            const v = localStorage.getItem('iwc.spectrumLook.' + this._vfo);
            if (SpectrumPanel.LOOKS.includes(v)) return v;
        } catch (e) { /* localStorage may be unavailable */ }
        return 'audio';   // Sharp is the default; Classic stays a choice
    }

    /** 'classic' or 'audio'; anything else is ignored. Saved per VFO. */
    setLook(look) {
        if (!SpectrumPanel.LOOKS.includes(look)) return;
        this._look = look;
        try { localStorage.setItem('iwc.spectrumLook.' + this._vfo, look); } catch (e) { /* unavailable */ }
        if (this._lastBins) this._render();
    }

    getLook() { return this._look; }

    _loadWaterfallBrightness() {
        try {
            const v = parseInt(localStorage.getItem('iwc.waterfallBright.' + this._vfo), 10);
            if (isFinite(v) && v >= 0 && v <= SpectrumPanel.WATERFALL_BRIGHT_MAX) return v;
        } catch (e) { /* localStorage may be unavailable */ }
        return 0;
    }

    _saveWaterfallBrightness() {
        try {
            localStorage.setItem('iwc.waterfallBright.' + this._vfo, String(this._wfBrightDb));
        } catch (e) { /* localStorage may be unavailable */ }
    }

    /**
     * Set the waterfall brightness lift, in dB (0 … WATERFALL_BRIGHT_MAX).
     * Only the waterfall's colour mapping is affected — the spectrum trace is
     * unchanged. Takes effect on the next scrolled-in rows (history keeps its
     * existing colours, same as a scroll-speed change).
     * @param {number} db  dB of lift; clamped to the valid range.
     */
    setWaterfallBrightness(db) {
        const v = parseInt(db, 10);
        if (!isFinite(v)) return;
        this._wfBrightDb = Math.max(0, Math.min(SpectrumPanel.WATERFALL_BRIGHT_MAX, v));
        this._saveWaterfallBrightness();
    }

    /** Returns the current waterfall brightness lift in dB (0 = off). */
    getWaterfallBrightness() { return this._wfBrightDb; }

    /**
     * Set the spectrum dB range. Called by the Low/High slider handler in
     * Index.cshtml whenever the user moves a slider. Persistence is handled
     * server-side via /api/sdr/dsp/{vfo}; this method just rescales the
     * canvas y-axis so the visual change is immediate.
     * @param {number} dbMax  Top of the scale (High slider value).
     * @param {number} dbMin  Bottom of the scale (Low slider value).
     */
    setDbRange(dbMax, dbMin) {
        if (!isFinite(dbMax) || !isFinite(dbMin) || dbMax <= dbMin) return;
        this._dbMax = dbMax;
        this._dbMin = dbMin;
        if (this._lastBins) this._render();
    }

    /**
     * Set the vertical scale height in dB (the "Range" control) while auto-floor
     * keeps the noise pinned near the bottom. Smaller = taller peaks (more gain);
     * larger = flatter. The floor never moves as a result — that's the whole point
     * of auto-floor. Out-of-range values are ignored.
     * @param {number} db  dB of headroom above the tracked noise floor.
     */
    setSpectrumRange(db) {
        const r = parseFloat(db);
        if (!isFinite(r) || r < 5 || r > 160) return;
        this._rangeDb = r;
        // Re-apply against the current floor so the change is visible immediately,
        // without waiting for the next sweep.
        if (this._autoFloorDb != null) this._applyAutoFloorWindow();
        if (this._lastBins) this._render();
    }

    /** Returns the current vertical-scale height in dB (the Range control). */
    getSpectrumRange() { return this._rangeDb; }

    /**
     * Track the noise floor from a smoothed sweep and set the render window to
     * [floor − margin, floor − margin + range]. A low percentile of the bins is a
     * robust noise-floor estimate (most bins are noise); it is EMA-smoothed so the
     * scale stays calm as the noise wanders. No-op when auto-floor is off.
     * @param {ArrayLike<number>} bins  The smoothed sweep.
     */
    _updateAutoFloor(bins) {
        if (!this._autoFloor || !bins || !bins.length) return;
        // Float32Array.sort() is numeric by default (unlike Array.prototype.sort).
        const sorted = Float32Array.from(bins).sort();
        const idx = Math.min(sorted.length - 1,
            Math.max(0, Math.floor(sorted.length * SpectrumPanel.AUTOFLOOR_PERCENTILE)));
        const measured = sorted[idx];
        if (this._autoFloorDb == null) this._autoFloorDb = measured;
        else this._autoFloorDb += SpectrumPanel.AUTOFLOOR_SMOOTH * (measured - this._autoFloorDb);
        this._applyAutoFloorWindow();
    }

    // Set the render window [dbMin, dbMax] from the tracked floor and Range so the
    // noise floor lands at a *fixed screen fraction* (AUTOFLOOR_MARGIN_FRAC) up
    // from the bottom, independent of Range. Because the trace height fraction is
    // (v − dbMin)/range, parking the floor at fraction f means dbMin = floor − f·range;
    // Range then only stretches the peaks above it, never the floor's position.
    _applyAutoFloorWindow() {
        this._dbMin = this._autoFloorDb - SpectrumPanel.AUTOFLOOR_MARGIN_FRAC * this._rangeDb;
        this._dbMax = this._dbMin + this._rangeDb;
    }

    // ── Public API ───────────────────────────────────────────────────────────

    /** Update the spectrum/waterfall with a new frame of FFT data. */
    update({ bins, centreHz, spanHz, mode }) {
        // Hold mode (set via setHold(true)) freezes the display at the
        // last received frame so the operator can inspect a fleeting signal
        // without it scrolling off the waterfall. Incoming frames are
        // dropped — _lastBins / _lastCentreHz / _lastSpanHz are not
        // updated so a forced re-render shows the frozen frame.
        if (this._hold) return;
        // Smooth this sweep before anything else uses it, so the trace, waterfall
        // and crosshair readout all see the calmed data. Stage 1 (temporal) must
        // see the span change *before* _lastSpanHz is updated, to detect a retune.
        const retuned  = (spanHz !== this._lastSpanHz);
        const averaged = this._applyAveraging(bins, spanHz);   // temporal (EMA)
        this._lastBins    = this._look === 'audio' ? averaged : this._spatialSmooth(averaged);     // spatial (moving avg)
        // Auto noise-floor: recompute the vertical window from the tracked floor.
        // Snap (don't drift) to the new band's floor on a retune.
        if (retuned) this._autoFloorDb = null;
        this._updateAutoFloor(this._lastBins);
        this._lastCentreHz = centreHz;
        this._lastSpanHz   = spanHz;
        // Radio scope mode (CENT / FIX / SCROLL-C / SCROLL-F) for the corner
        // badge, read from the 27 00 waveform header. Left undefined until a
        // sweep carrying it arrives, which the badge treats as "nothing to
        // show" rather than guessing a mode.
        if (mode !== undefined) {
            const modeChanged = mode !== this._scopeMode;
            this._scopeMode = mode;
            // Let the page label its Centre/Fixed button from the mode the radio
            // is actually in, rather than from what we last asked for.
            if (modeChanged && typeof this.onScopeModeChange === 'function') {
                this.onScopeModeChange(mode);
            }
        }

        // Only scroll the waterfall every Nth frame per _waterfallSpeed;
        // the spectrum trace above it still redraws every frame regardless.
        const shouldScrollWaterfall = (this._waterfallFrameCounter % this._waterfallSpeed) === 0;
        this._waterfallFrameCounter++;

        this._render(shouldScrollWaterfall);
    }

    /**
     * Exponential moving average of the incoming sweep. Returns the (mutated-in-
     * place) running-average buffer. Re-seeds — i.e. shows the raw sweep with no
     * lag — on the first frame, a bin-count change, or a span change (retune), so
     * the previous band never bleeds into the new display.
     * @param {number[]} bins    Raw sweep bins (dBFS-ish).
     * @param {number}   spanHz  Span of this sweep; compared to the previous
     *                           frame's span to detect a retune.
     * @returns {Float32Array} The averaged trace.
     */
    _applyAveraging(bins, spanHz) {
        const a = this._specAvgWeight;
        if (a >= 1 || !this._avgBins
            || this._avgBins.length !== bins.length
            || spanHz !== this._lastSpanHz) {
            this._avgBins = Float32Array.from(bins);
            return this._avgBins;
        }
        const avg = this._avgBins;
        for (let i = 0; i < bins.length; i++)
            avg[i] += a * (bins[i] - avg[i]);
        return avg;
    }

    /**
     * Stage 2: spatial smoothing — a moving average of half-window
     * _specSmoothRadius across adjacent bins, into a reused output buffer so the
     * temporal average (stage 1) is left untouched. Radius 0 passes through.
     * @param {ArrayLike<number>} src  The temporally-averaged bins.
     * @returns {ArrayLike<number>} The spatially-smoothed trace.
     */
    _spatialSmooth(src) {
        const r = this._specSmoothRadius;
        if (r <= 0) return src;
        const n = src.length;
        let out = this._smoothOut;
        if (!out || out.length !== n) out = this._smoothOut = new Float32Array(n);
        for (let i = 0; i < n; i++) {
            const lo = i - r < 0 ? 0 : i - r;
            const hi = i + r >= n ? n - 1 : i + r;
            let sum = 0;
            for (let j = lo; j <= hi; j++) sum += src[j];
            out[i] = sum / (hi - lo + 1);
        }
        return out;
    }

    /**
     * Set the temporal-averaging weight (0 < w ≤ 1). Lower = smoother/slower;
     * 1 disables averaging (raw sweeps). Out-of-range values are ignored.
     * @param {number} weight
     */
    setSpectrumAveraging(weight) {
        const w = parseFloat(weight);
        if (!isFinite(w) || w <= 0 || w > 1) return;
        this._specAvgWeight = w;
    }

    /** Returns the current temporal-averaging weight (1 = averaging off). */
    getSpectrumAveraging() { return this._specAvgWeight; }

    /**
     * Set the spatial-smoothing half-window in bins (0 = off). Values are
     * floored to an integer; negatives are ignored.
     * @param {number} radius
     */
    setSpectrumSmoothing(radius) {
        const r = parseInt(radius, 10);
        if (!isFinite(r) || r < 0) return;
        this._specSmoothRadius = r;
    }

    /** Returns the current spatial-smoothing half-window (0 = off). */
    getSpectrumSmoothing() { return this._specSmoothRadius; }

    /**
     * Freeze (true) or resume (false) the display. While held the spectrum
     * and waterfall stop scrolling and the panel ignores incoming sweeps.
     * Click-to-tune, wheel-tune, and cursor tracking still work — only
     * automatic updates are paused.
     * @param {boolean} hold
     */
    setHold(hold) {
        this._hold = !!hold;
        // Force a re-render so the "Held" overlay (if any) shows immediately.
        if (this._lastBins) this._render();
    }

    /** Returns the current hold state (true = frozen, false = streaming live). */
    isHeld() { return !!this._hold; }

    /**
     * The scope mode the radio last reported ('CENT', 'FIX', 'SCROLL-C',
     * 'SCROLL-F'), or undefined until a sweep carries one. Undefined means
     * "not known yet", not "Centre" — don't let a control claim otherwise.
     */
    get scopeMode() { return this._scopeMode; }

    /**
     * Ask the radio for Centre (true) or Fixed (false) scope mode. The panel
     * doesn't set _scopeMode itself: the badge and any button follow the mode
     * the next sweep reports, so a refused change never shows as applied.
     * @param {boolean} center
     */
    setScopeMode(center) {
        fetch(`/api/cat/scopemode/${center ? 'center' : 'fixed'}`, { method: 'POST' })
            .catch(() => { /* ignore network errors */ });
    }

    /**
     * Flip between Centre and Fixed. The single entry point behind both the
     * corner badge and the panel header's Centre/Fixed button. Anything that
     * isn't Centre (including the two scroll modes) goes back to Centre, which
     * is the mode the frequency axis is built around.
     */
    toggleScopeMode() {
        this.setScopeMode(this._scopeMode !== 'CENT' ? true : false);
    }

    /** Store the latest error detail string for display alongside status overlays. */
    setError(detail) {
        this._errorDetail = detail;
        // "blocked" is a standing condition, not a blip — the operator has to go
        // and change a radio menu before anything will ever arrive. If we are
        // already sitting on that overlay, repaint so the reason appears without
        // waiting for another status announce.
        if (this._status === 'blocked') this._drawStatusOverlay(this._status);
        this._syncBlockedNotice();
    }

    /**
     * Mirror a "blocked" reason into real DOM text below the panel.
     *
     * The overlay drawn by _drawStatusOverlay is the only other place this
     * sentence appears, and canvas text is pixels: it cannot be selected,
     * cannot be copied into a bug report, and a screen reader gets nothing from
     * it at all. That last point decides it — several of the operators this app
     * is built for are partially sighted, and "the radio refused, here is the
     * menu to change" is precisely the message they most need and were the only
     * ones not getting (GitHub #47).
     *
     * Only "blocked" is mirrored. The other overlay states are transient or
     * self-evident from the badge; this one is a standing condition that needs
     * the operator to walk to the radio, so it earns permanent text.
     */
    _syncBlockedNotice() {
        const container = document.getElementById(this._containerId);
        if (!container) return;

        const id = `${this._canvasId}-blocked-notice`;
        let el = document.getElementById(id);
        const show = this._status === 'blocked' && this._errorDetail;

        if (!show) {
            el?.remove();
            return;
        }

        if (!el) {
            el = document.createElement('div');
            el.id = id;
            el.className = 'alert alert-warning py-2 px-3 mt-2 mb-0 small';
            // status, not alert: it is already on screen as an overlay and as a
            // badge, so an assertive interruption would be the third telling.
            el.setAttribute('role', 'status');
            const canvas = document.getElementById(this._canvasId);
            const anchor = canvas?.parentElement;
            if (anchor && anchor.parentElement) anchor.insertAdjacentElement('afterend', el);
            else container.appendChild(el);
        }

        const heading = `Band scope ${this._vfo}: the radio refused to send scope data.`;
        if (el.dataset.detail !== this._errorDetail) {
            el.dataset.detail = this._errorDetail;
            el.textContent = '';
            const strong = document.createElement('strong');
            strong.textContent = heading;
            el.appendChild(strong);
            el.appendChild(document.createTextNode(' ' + this._errorDetail));
        }
    }

    /**
     * Update the DX cluster connection status. Drives the small badge in
     * the top-right of the spectrum canvas.
     * @param {string} status  "off" | "connecting" | "connected" | "disconnected"
     * @param {string} detail  Optional human-readable detail / error message
     */
    setDxStatus(status, detail) {
        this._dxStatus = status || 'off';
        this._dxDetail = detail || '';
        if (this._lastBins) this._render();
    }

    /**
     * Provide the region-specific band plan so the spectrum can draw marker
     * ticks at the standard CW / FT8 / SSB / RTTY activity centres. The data
     * is the region subset of BAND_PLANS (e.g. BAND_PLANS.Region1), keyed by
     * band name → { CW: {freq, label}, FT8: ..., ... }.
     */
    setBandPlan(planForRegion) {
        this._bandPlan = planForRegion || null;
        if (this._lastBins) this._render();
    }

    /**
     * Provide region-specific band edges (lo/hi frequency limits per band).
     * Used to draw the red dashed guard-rail lines on the spectrum.
     * Falls back to the class-static SpectrumPanel.BAND_EDGES (worldwide
     * broadest envelope) if not set.
     * @param {Array<{name:string, lo:number, hi:number}>} edgesForRegion
     */
    setBandEdges(edgesForRegion) {
        this._bandEdges = Array.isArray(edgesForRegion) ? edgesForRegion : null;
        if (this._lastBins) this._render();
    }

    /**
     * Force a re-render with the existing spectrum/state — used when an
     * external setting (e.g. the "only watched" filter toggle in the DX Watch
     * popup) changes and we want the overlay to update immediately rather
     * than wait for the next FFT frame.
     */
    redraw() {
        if (this._lastBins) this._render();
    }

    /** Replace the full DX spots array (used on page load when fetching /api/dxcluster/spots). */
    setSpots(spots) {
        this._spots = Array.isArray(spots) ? spots.slice() : [];
        if (this._lastBins) this._render();
    }

    /** Add or update a single spot — used when SignalR pushes a new DxSpot. */
    addSpot(spot) {
        if (!spot || !spot.callsign) return;
        // De-duplicate by callsign + frequency: a re-spot replaces the older entry.
        const i = this._spots.findIndex(s =>
            s.callsign === spot.callsign && Math.abs(s.frequencyHz - spot.frequencyHz) < 100 && !s.isRbn === !spot.isRbn);
        if (i >= 0) this._spots[i] = spot;
        else        this._spots.unshift(spot);
        // Cap memory: no more than 500 cluster and 500 RBN spots client-side.
        capSpots(this._spots, 500);
        // The next sweep draws an RBN spot; they come too fast to draw each.
        if (this._lastBins && !spot.isRbn) this._render();
    }

    /** Receive the current VFO frequency so the axis labels stay accurate. */
    setVfoFrequency(hz) {
        this._vfoHz = hz;
        if (this._lastBins) this._render();
        // Keep data-reading on the canvas current so the hover live region can announce it.
        const canvas = document.getElementById(this._canvasId);
        if (canvas) canvas.dataset.reading = 'centred on ' + (hz / 1e6).toFixed(6) + ' MHz';
    }

    /**
     * Respond to scope lifecycle state changes.
     * @param {string} status  One of: "unconfigured" | "connecting" | "streaming"
     *                                 | "disconnected" | "outofrange"
     */
    setStatus(status) {
        this._status = status;

        const container = document.getElementById(this._containerId);
        if (!container) return;

        // "unconfigured" used to hide the card outright — inherited from YWC,
        // where it meant "no SDR device for this VFO", a permanent condition. On
        // IWC the trace comes from the radio's own band scope, so it means
        // "the scope isn't streaming", which is usually just "it's switched
        // off" — and the Scope switch lives inside this very card. Hiding it
        // trapped the operator on a blank page (GitHub #1). Show the card and
        // let the overlay say so instead; Index.cshtml's
        // updateContainerVisibility() runs immediately after this and still has
        // the last word on which panels belong on screen.
        container.style.display = '';
        this._drawStatusOverlay(status);
        this._syncBlockedNotice();
    }

    // ── Initialisation ───────────────────────────────────────────────────────

    _init() {
        const container = document.getElementById(this._containerId);
        if (container) container.style.display = 'none';   // hidden until streaming

        const canvas = document.getElementById(this._canvasId);
        if (!canvas) return;

        // Size the canvas to match its CSS layout width.
        this._sizeCanvas(canvas);

        // Rebuild waterfall buffer whenever the canvas is resized. This fires
        // for height changes as readily as width ones, which is the whole
        // mechanism behind the resizable panel — every route to a new height
        // (the grip, the arrow keys, the preset box, the window getting
        // wider) lands here and everything downstream follows.
        this._resizeObserver = new ResizeObserver(() => {
            this._sizeCanvas(canvas);
            this._waterfallData = null;  // force rebuild on next frame
            if (this._lastBins) this._render();
            this._queueHeightSave();
            this._syncGripAria();
        });
        this._resizeObserver.observe(canvas.parentElement ?? canvas);

        // Tune VFO A to the clicked frequency.
        canvas.addEventListener('click', (e) => this._onCanvasClick(e));

        // Mouse-wheel tunes this VFO up/down by the current tuning step.
        // { passive: false } required so preventDefault() suppresses page scroll.
        canvas.addEventListener('wheel', (e) => this._onCanvasWheel(e), { passive: false });

        // Right-click picks the step size. The browser's own context menu is
        // no use over a canvas, and this is the only place the wheel step is
        // discoverable without hunting the DSP bar.
        canvas.addEventListener('contextmenu', (e) => this._onCanvasContextMenu(e));

        // Splitter drag — mousedown on the handle starts a drag; subsequent
        // mousemove updates while the button is held are tracked on window
        // so the drag continues even if the cursor leaves the canvas.
        canvas.addEventListener('mousedown', (e) => {
            const y = this._canvasYFromEvent(e, canvas);
            if (this._isOnSplitter(y, canvas.height)) {
                this._splitterDragging = true;
                e.preventDefault();
                if (this._lastBins) this._render();
                return;
            }
            this._beginTuneDrag(e);
        });

        window.addEventListener('mousemove', (e) => {
            if (this._tuneDrag) { this._moveTuneDrag(e); return; }
            if (!this._splitterDragging) return;
            const c = document.getElementById(this._canvasId);
            if (!c) return;
            const y = this._canvasYFromEvent(e, c);
            const ratio = Math.max(0.15, Math.min(0.85, y / c.height));
            this._splitRatio = ratio;
            if (this._lastBins) this._render();
        });

        window.addEventListener('mouseup', () => {
            if (this._tuneDrag) { this._endTuneDrag(); return; }
            if (!this._splitterDragging) return;
            this._splitterDragging = false;
            this._saveSplitRatio();
            if (this._lastBins) this._render();
        });

        // Crosshair tracking + splitter-hover cursor change.
        canvas.addEventListener('mousemove', (e) => {
            const rect = canvas.getBoundingClientRect();
            this._crosshairX = (e.clientX - rect.left) * (canvas.width  / rect.width);
            this._crosshairY = (e.clientY - rect.top)  * (canvas.height / rect.height);

            // Swap cursor to row-resize over the splitter and to a pointer over
            // the clickable scope-mode badge, so each affordance is obvious
            // before the user tries to interact.
            canvas.style.cursor = this._tuneDrag?.moved
                ? 'grabbing'
                : this._isOnSplitter(this._crosshairY, canvas.height)
                    ? 'row-resize'
                    : (this._isOnScopeModeBadge(this._crosshairX, this._crosshairY) ? 'pointer' : 'crosshair');

            if (this._lastBins) this._render();
            // Announce cursor frequency to screen readers via a live region (debounced to 1 s).
            if (this._lastSpanHz > 0 && this._viewCentreHz() > 0) {
                clearTimeout(this._announceTimer);
                this._announceTimer = setTimeout(() => {
                    const canvas2 = document.getElementById(this._canvasId);
                    if (!canvas2) return;
                    const W = canvas2.width;
                    const leftHz = this._viewLeftHz();
                    const cx = this._crosshairX;
                    if (cx == null) return;
                    const freqHz = leftHz + (cx / W) * this._lastSpanHz;
                    const freqLabel = (freqHz / 1e6).toFixed(6) + ' MHz';
                    this._announceToScreenReader('Spectrum cursor at ' + freqLabel);
                }, 1000);
            }
        });
        canvas.addEventListener('mouseleave', () => {
            this._crosshairX = null;
            this._crosshairY = null;
            clearTimeout(this._announceTimer);
            if (this._lastBins) this._render();
        });

        canvas.style.cursor = 'crosshair';
    }

    // Convert a mouse event's clientY to internal-canvas pixel coordinates.
    _canvasYFromEvent(e, canvas) {
        const rect = canvas.getBoundingClientRect();
        return (e.clientY - rect.top) * (canvas.height / rect.height);
    }

    // Hit test for the splitter — ±6 internal pixels of the boundary.
    _isOnSplitter(canvasY, canvasH) {
        if (this._wfHidden) return false;
        const splitY = Math.floor(canvasH * this._splitRatio);
        return Math.abs(canvasY - splitY) <= 6;
    }

    // Hit test for the scope-mode badge (canvas-internal pixels). Null-safe:
    // the badge only exists while a CI-V scope mode is known.
    _isOnScopeModeBadge(canvasX, canvasY) {
        const b = this._scopeModeBadgeRect;
        if (!b || canvasX == null || canvasY == null) return false;
        return canvasX >= b.x && canvasX <= b.x + b.w &&
               canvasY >= b.y && canvasY <= b.y + b.h;
    }

    // -- Drag to tune ---------------------------------------------------------
    //
    // Grab the spectrum and slide it: the signals follow the pointer, the way
    // other SDR programs do it, so dragging right tunes DOWN (Bruce VK2RT,
    // 2026-10-01). The target is always worked out from where the drag
    // started, never from the dial the radio has echoed back since, so the
    // spectrum recentring under the pointer cannot make the drag run away.
    // A press that moves less than TUNE_DRAG_DEADZONE_PX is still a click.
    // A drag never changes mode; a click does, from the band plan.
    //
    // Ported from Yaesu Web Control v2.5.3-pre4 (38cea30e). Two things differ
    // here: a press on the scope-mode badge never starts a drag, because that
    // badge is a button only this app has; and the writes are paced against a
    // 19200-baud CI-V bus that is already carrying the scope, so the 60 ms
    // floor is doing more work here than it does on a Yaesu.

    _beginTuneDrag(e) {
        if (e.button !== 0 || e.shiftKey) return;
        if (!this._lastBins || this._lastSpanHz <= 0 || this._vfoHz <= 0) return;

        const canvas = document.getElementById(this._canvasId);
        if (!canvas) return;
        const rect = canvas.getBoundingClientRect();
        if (rect.width <= 0) return;
        const cx = (e.clientX - rect.left) * (canvas.width / rect.width);
        if (this._isOnScopeModeBadge(cx, this._canvasYFromEvent(e, canvas))) return;

        this._tuneDrag = {
            startClientX: e.clientX,
            startHz:      this._vfoHz,
            spanHz:       this._lastSpanHz,
            moved:        false,
            pendingHz:    null,
            sendTimer:    null,
        };
    }

    _moveTuneDrag(e) {
        const d = this._tuneDrag;
        const canvas = document.getElementById(this._canvasId);
        if (!canvas) return;
        const dxCss = e.clientX - d.startClientX;
        if (!d.moved && Math.abs(dxCss) < TUNE_DRAG_DEADZONE_PX) return;
        if (!d.moved) {
            d.moved = true;
            canvas.style.cursor = 'grabbing';
            e.preventDefault();
        }
        const rect = canvas.getBoundingClientRect();
        if (rect.width <= 0) return;
        const hz = Math.round((d.startHz - (dxCss / rect.width) * d.spanHz) / 10) * 10;
        d.pendingHz = Math.max(30_000, Math.min(75_000_000, hz));
        // At most one CI-V write per TUNE_DRAG_SEND_MS; the last one wins.
        if (!d.sendTimer) {
            d.sendTimer = setTimeout(() => {
                d.sendTimer = null;
                this._sendTuneDrag(d);
            }, TUNE_DRAG_SEND_MS);
        }
    }

    _endTuneDrag() {
        const d = this._tuneDrag;
        this._tuneDrag = null;
        if (!d.moved) return;   // a plain click; let the click handler tune
        clearTimeout(d.sendTimer);
        d.sendTimer = null;
        this._sendTuneDrag(d);
        // The browser still fires click after mouseup at the drop point. It
        // fires before any timer, so the flag cannot outlive this mouseup and
        // swallow a later real click when the drop was off the canvas.
        this._suppressNextClick = true;
        setTimeout(() => { this._suppressNextClick = false; }, 0);
        const canvas = document.getElementById(this._canvasId);
        if (canvas) canvas.style.cursor = 'crosshair';
    }

    _sendTuneDrag(d) {
        if (d.pendingHz == null) return;
        const hz = d.pendingHz;
        d.pendingHz = null;
        fetch(`/api/cat/frequency/${this._vfoLower}`, {
            method:  'POST',
            headers: { 'Content-Type': 'application/json' },
            body:    JSON.stringify({ frequencyHz: hz }),
        }).catch(() => {});
    }

    _onCanvasClick(e) {
        if (this._suppressNextClick) { this._suppressNextClick = false; return; }
        if (!this._lastBins || this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;

        const canvas = document.getElementById(this._canvasId);
        // Clicks on the splitter handle are for resizing, not tuning.
        if (this._isOnSplitter(this._canvasYFromEvent(e, canvas), canvas.height)) return;

        const rect   = canvas.getBoundingClientRect();
        const x      = e.clientX - rect.left;
        const W      = canvas.width;

        // Clicks on the scope-mode badge toggle the radio between Center and
        // Fixed rather than tuning. Clicking a green CENT badge flips to Fixed,
        // an amber FIX badge back to Center. The badge only appears once a sweep
        // has reported a mode.
        if (this._isOnScopeModeBadge(x * (W / rect.width), this._canvasYFromEvent(e, canvas))) {
            this.toggleScopeMode();
            return;
        }

        // Click-to-tune is active across the whole panel — both the live
        // spectrum (top ~45%) and the waterfall (bottom ~55%). Clicking a
        // signal trail in the waterfall QSYs to that column's frequency.

        // Convert canvas-relative x (CSS pixels) to canvas-internal pixels.
        const canvasX = x * (W / rect.width);
        const leftHz  = this._viewLeftHz();
        const clickHz = Math.round(leftHz + (canvasX / W) * this._lastSpanHz);

        // Shift+click → drop / toggle a persistent cursor at the click freq
        // instead of tuning. The operator can mark a station to come back to
        // while tuning around with normal clicks.
        if (e.shiftKey) {
            // If shift-click lands within 8 internal-pixels of the existing
            // pinned cursor, treat that as "remove the cursor". Otherwise
            // (re-)pin at the click frequency.
            if (this._pinnedCursorHz != null) {
                const px = ((this._pinnedCursorHz - leftHz) / this._lastSpanHz) * W;
                if (Math.abs(px - canvasX) <= 8) {
                    this._pinnedCursorHz = null;
                    if (this._lastBins) this._render();
                    return;
                }
            }
            this._pinnedCursorHz = clickHz;
            if (this._lastBins) this._render();
            return;
        }

        // If the click is within 8 internal-pixels of a spot's marker, snap
        // to that spot's exact frequency. Otherwise tune to the click x.
        let targetHz = clickHz;
        for (const s of forSpectrum(this._spots)) {
            const sx = ((s.frequencyHz - leftHz) / this._lastSpanHz) * W;
            if (Math.abs(sx - canvasX) <= 8) {
                targetHz = s.frequencyHz;
                // The spot's call goes to the logger too (Log4OM, when switched on).
                if (s.callsign) sendCallToLogger(s.callsign);
                break;
            }
        }

        fetch(`/api/cat/frequency/${this._vfoLower}`, {
            method:  'POST',
            headers: { 'Content-Type': 'application/json' },
            body:    JSON.stringify({ frequencyHz: targetHz }),
        }).catch(() => { /* ignore network errors */ });

        // Follow the click with a best-guess mode change. Most operators expect
        // jumping from 14.074 (FT8) to 14.284 (SSB) to also flip the radio to
        // USB rather than leave it stuck in DATA-U. window.setMode is defined
        // by site.js and uses the same CAT path the mode buttons use.
        //
        // But not between a mode and its reverse. An operator in CW-R (the app
        // shows it as CW-L) has chosen that side to dodge QRM, and the band
        // plan cannot know it; clicking the next signal must not kick them
        // back to CW normal. Found on the CW reader bench on 2026-09-11, when
        // every CW-R zero-in test turned out to have run in CW-U because the
        // click that tuned the signal had reset the mode first. Same for
        // RTTY-R. The USB/LSB and DATA flips are left alone - they are what
        // the follow is for.
        const targetMode  = autoModeForHz(targetHz);
        const currentMode = document.getElementById(`modeSelect${this._vfo}`)?.value || '';
        if (targetMode && window.setMode && !sameModeReversed(currentMode, targetMode)) {
            try { window.setMode(this._vfo, targetMode); } catch { /* ignore */ }
        }

        // Snap the live crosshair to the canvas centre so it visually
        // "follows" the clicked frequency once the spectrum recentres on
        // the new VFO. Without this the user's mouse hasn't moved but the
        // frequency under it has shifted left/right, so the crosshair label
        // would briefly show the wrong frequency until the next mousemove.
        // The next real mousemove resets _crosshairX to wherever the mouse
        // actually is, so this is a one-shot visual fixup, not persistent.
        //
        // Only in Centre mode. A Fixed-mode window does not move when the VFO
        // does, so the frequency under the mouse is still the one that was
        // clicked and moving the crosshair would invent an error.
        if (this._viewFollowsVfo()) this._crosshairX = Math.floor(W / 2);
    }

    _onCanvasWheel(e) {
        e.preventDefault();   // stop the page from scrolling
        if (!this._lastBins || this._vfoHz <= 0) return;

        // One tuning step per notch — accumulate on _wheelTargetHz so rapid
        // scrolling compounds correctly before the radio confirms the new
        // frequency. The step is whatever this VFO is currently set to (1 kHz
        // until the operator changes it), shared with the frequency display's
        // selected digit and the voice nudge step — see ui/tuning-step.js.
        const step = tuningStep.get(this._vfo);
        const direction = e.deltaY > 0 ? -1 : 1;   // scroll up = higher freq
        this._wheelTargetHz = Math.max(30_000, Math.min(75_000_000,
            (this._wheelTargetHz ?? this._vfoHz) + direction * step));

        // Debounce: send once scrolling pauses for 60 ms.
        clearTimeout(this._wheelTimer);
        this._wheelTimer = setTimeout(() => {
            const hz = this._wheelTargetHz;
            this._wheelTargetHz = null;
            fetch(`/api/cat/frequency/${this._vfoLower}`, {
                method:  'POST',
                headers: { 'Content-Type': 'application/json' },
                body:    JSON.stringify({ frequencyHz: hz }),
            }).catch(() => {});
        }, 60);
    }

    // ── Step-size context menu ─────────────────────────────────────

    // Right-click anywhere on the spectrum to pick how far one wheel notch
    // moves the dial. Built on demand rather than rendered into the page: two
    // panels would otherwise mean two hidden menus in the DOM for a control
    // most sessions never open.
    _onCanvasContextMenu(e) {
        e.preventDefault();
        this._closeStepMenu();

        const current = tuningStep.get(this._vfo);

        const menu = document.createElement('div');
        menu.className = 'spectrum-step-menu';
        menu.setAttribute('role', 'menu');
        menu.setAttribute('aria-label', `VFO ${this._vfo} tuning step`);

        const heading = document.createElement('div');
        heading.className = 'spectrum-step-menu-title';
        heading.textContent = `VFO ${this._vfo} step`;
        menu.appendChild(heading);

        const items = [];
        for (const hz of tuningStep.steps) {
            const item = document.createElement('button');
            item.type = 'button';
            item.className = 'spectrum-step-menu-item' + (hz === current ? ' active' : '');
            item.setAttribute('role', 'menuitemradio');
            item.setAttribute('aria-checked', hz === current ? 'true' : 'false');
            item.textContent = formatTuningStep(hz);
            item.addEventListener('click', () => {
                tuningStep.set(this._vfo, hz);
                this._closeStepMenu();
            });
            menu.appendChild(item);
            items.push(item);
        }

        // Positioned against the viewport, then nudged back inside it once the
        // real size is known — a right-click near the bottom of a short window
        // would otherwise open a menu that runs off the screen.
        menu.style.left = `${e.clientX}px`;
        menu.style.top  = `${e.clientY}px`;
        document.body.appendChild(menu);

        const rect = menu.getBoundingClientRect();
        if (rect.right  > window.innerWidth)  menu.style.left = `${Math.max(0, window.innerWidth  - rect.width  - 4)}px`;
        if (rect.bottom > window.innerHeight) menu.style.top  = `${Math.max(0, window.innerHeight - rect.height - 4)}px`;

        // Keyboard: the menu takes focus so Up/Down/Escape work for anyone who
        // opened it with the context-menu key rather than a mouse.
        const focusIndex = Math.max(0, tuningStep.steps.indexOf(current));
        items[focusIndex]?.focus();

        menu.addEventListener('keydown', (ev) => {
            const here = items.indexOf(document.activeElement);
            if (ev.key === 'Escape') { ev.preventDefault(); this._closeStepMenu(); this._focusCanvas(); }
            else if (ev.key === 'ArrowDown') { ev.preventDefault(); items[(here + 1 + items.length) % items.length]?.focus(); }
            else if (ev.key === 'ArrowUp')   { ev.preventDefault(); items[(here - 1 + items.length) % items.length]?.focus(); }
            else if (ev.key === 'Home')      { ev.preventDefault(); items[0]?.focus(); }
            else if (ev.key === 'End')       { ev.preventDefault(); items[items.length - 1]?.focus(); }
        });

        // Dismiss on the next click anywhere else. Registered on the next tick
        // so the click that opened the menu doesn't immediately close it.
        this._stepMenu = menu;
        this._stepMenuDismiss = (ev) => {
            if (!menu.contains(ev.target)) this._closeStepMenu();
        };
        setTimeout(() => {
            document.addEventListener('mousedown', this._stepMenuDismiss);
            document.addEventListener('contextmenu', this._stepMenuDismiss);
        }, 0);
    }

    _closeStepMenu() {
        if (this._stepMenuDismiss) {
            document.removeEventListener('mousedown', this._stepMenuDismiss);
            document.removeEventListener('contextmenu', this._stepMenuDismiss);
            this._stepMenuDismiss = null;
        }
        this._stepMenu?.remove();
        this._stepMenu = null;
    }

    _focusCanvas() {
        document.getElementById(this._canvasId)?.focus?.();
    }

    _sizeCanvas(canvas) {
        const parent = canvas.parentElement;
        const w = parent ? parent.clientWidth || 800 : 800;

        // Height follows the container, the same way the width always has, so
        // the operator can make the panel taller by dragging it or by picking
        // a size. A container with no height of its own falls back to the
        // height this panel was fixed at before, so nothing that does not opt
        // in changes at all.
        const h = (parent && parent.clientHeight)
                  || this._panelH
                  || SpectrumPanel.DEFAULT_PANEL_H;

        canvas.width  = w;
        canvas.height = h;
    }

    // ── Rendering ────────────────────────────────────────────────────────────

    // @param {boolean} scrollWaterfall  Whether to advance the waterfall by
    //   one row this frame. Defaults to FALSE so the many cosmetic forced
    //   redraws (crosshair on mousemove, cursor, hold, resize, dB/Bright
    //   changes) repaint the spectrum WITHOUT scrolling the waterfall — moving
    //   the mouse must not make the waterfall march. Only update(), fed by a
    //   real FFT frame, passes true (throttled by _waterfallSpeed). The
    //   !_waterfallData guard below still lets the very first paint build the
    //   buffer regardless.
    _render(scrollWaterfall = false) {
        const canvas = document.getElementById(this._canvasId);
        if (!canvas || !this._lastBins) return;

        // Out of range (Phase 5 pseudo-dual: the watch VFO has moved outside the
        // shared sweep) — the last frame is stale and meaningless, so keep the
        // "off-screen" overlay instead of repainting it. Without this, any
        // mouse-driven re-render (crosshair tracking on hover) would paint the
        // stale trace over the overlay and the message would vanish.
        if (this._status === 'outofrange') {
            this._drawStatusOverlay('outofrange');
            return;
        }

        const ctx         = canvas.getContext('2d');
        const W           = canvas.width;
        const H           = canvas.height;
        const specH       = this._wfHidden ? H : Math.max(1, Math.floor(H * this._splitRatio));
        const wfH         = Math.max(1, H - specH);
        const bins        = this._lastBins;
        const centreHz    = this._lastCentreHz;
        const spanHz      = this._lastSpanHz;

        this._drawSpectrum(ctx, bins, W, specH);
        this._drawOutOfBandShade(ctx, W, specH);
        this._drawFrequencyAxis(ctx, bins, W, specH, centreHz, spanHz);
        this._drawBandEdges(ctx, W, specH);
        this._drawBandMarkers(ctx, W, specH);
        this._drawSpots(ctx, W, specH);
        this._drawVfoMarker(ctx, W, specH, spanHz);
        this._drawDxBadge(ctx, W);
        this._drawScopeModeBadge(ctx);
        if (!this._wfHidden && (scrollWaterfall || !this._waterfallData)) this._scrollWaterfall(ctx, bins, W, specH, wfH);
        this._drawPinnedCursor(ctx, W, specH);
        this._drawCrosshair(ctx, W, specH, spanHz);
        this._drawHoldOverlay(ctx, W, specH);
        if (!this._wfHidden) this._drawSplitterHandle(ctx, W, specH);
    }

    // Horizontal handle the user can grab to resize the spectrum vs waterfall.
    // Drawn on top of everything so it stays visible against the waterfall.
    _drawSplitterHandle(ctx, W, specH) {
        ctx.save();
        ctx.fillStyle = this._splitterDragging ? 'rgba(0, 200, 255, 0.85)'
                                                : 'rgba(120, 140, 160, 0.55)';
        ctx.fillRect(0, specH - 1, W, 2);
        // Centre grip indicator — two short bars so the affordance is obvious.
        const gripW = 28, gripH = 2, cx = Math.floor(W / 2);
        ctx.fillStyle = this._splitterDragging ? 'rgba(0, 200, 255, 1)'
                                                : 'rgba(200, 210, 220, 0.85)';
        ctx.fillRect(cx - gripW / 2,     specH - 3, gripW, gripH);
        ctx.fillRect(cx - gripW / 2,     specH + 1, gripW, gripH);
        ctx.restore();
    }

    // ── VFO marker ───────────────────────────────────────────────────────────
    //
    // Where the operator is actually listening. Drawn over the top of every
    // other overlay, because in Fixed mode it is the only thing on the canvas
    // that says where you are inside the window, and it has to survive a busy
    // 20 m sweep with band markers and DX spots all over it. In Centre mode it
    // lands in the middle and is nearly redundant — that is fine.
    //
    // The frequency label rides with the line instead of sitting centred at the
    // top of the canvas. A number printed above the axis is read as pointing at
    // the frequency beneath it, whatever it was intended as.
    _drawVfoMarker(ctx, W, specH, spanHz) {
        if (this._vfoHz <= 0 || spanHz <= 0) return;

        // On a short panel there is no axis strip (axisHeightFor), so the
        // marker runs to the bottom of the zone.
        const tickY0 = specH - SpectrumPanel.axisHeightFor(specH);
        const leftHz = this._viewLeftHz(spanHz);
        const vfoX   = ((this._vfoHz - leftHz) / spanHz) * W;
        const label  = (this._vfoHz / 1e6).toFixed(6) + ' MHz';

        // Fixed mode can put the VFO outside the window entirely. Park the
        // readout against the edge it left by, with an arrow, rather than
        // silently dropping it — "no marker" and "marker off to the left" must
        // not look the same.
        const onScreen = vfoX >= 0 && vfoX <= W;
        const offLeft  = !onScreen && vfoX < 0;

        ctx.save();
        ctx.font = '12px monospace';

        const text = onScreen ? label
                   : offLeft  ? '◀ ' + label
                              : label + ' ▶';
        const boxH = 17;
        const boxW = ctx.measureText(text).width + 10;

        if (onScreen) {
            ctx.strokeStyle = SpectrumPanel.VFO_MARKER;
            ctx.lineWidth   = 1.5;
            ctx.beginPath();
            ctx.moveTo(vfoX, boxH + 1);
            ctx.lineTo(vfoX, tickY0);
            ctx.stroke();

            // Arrowhead into the axis strip, so the marker reads as pointing at
            // one frequency on the scale rather than shading a region.
            ctx.beginPath();
            ctx.moveTo(vfoX - 4, tickY0);
            ctx.lineTo(vfoX,     tickY0 + 6);
            ctx.lineTo(vfoX + 4, tickY0);
            ctx.closePath();
            ctx.fillStyle = SpectrumPanel.VFO_MARKER;
            ctx.fill();
        }

        // Clamped so a VFO near either edge still shows its frequency whole.
        let boxX = onScreen ? vfoX - boxW / 2 : (offLeft ? 2 : W - boxW - 2);
        boxX = Math.max(2, Math.min(W - boxW - 2, boxX));

        // Same magenta whether the VFO is in the window or off the side of it —
        // the arrow in the label does that job. One colour, one meaning.
        ctx.fillStyle = 'rgba(70, 0, 40, 0.88)';
        ctx.fillRect(boxX, 1, boxW, boxH);
        ctx.strokeStyle = SpectrumPanel.VFO_MARKER;
        ctx.lineWidth   = 1;
        ctx.strokeRect(boxX, 1, boxW, boxH);

        ctx.fillStyle    = SpectrumPanel.VFO_MARKER_TEXT;
        ctx.textAlign    = 'left';
        ctx.textBaseline = 'alphabetic';
        ctx.fillText(text, boxX + 5, 14);
        ctx.restore();
    }

    // ── Persistent (pinned) cursor ───────────────────────────────────────────
    //
    // A "bookmark" cursor the operator dropped with Shift+click. Distinct
    // visual from the live mouse crosshair: solid cyan vertical line plus a
    // boxed frequency label so it stands out. Shift+click on or very near
    // the existing cursor clears it.
    _drawPinnedCursor(ctx, W, specH) {
        if (this._pinnedCursorHz == null || this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;
        const leftHz = this._viewLeftHz();
        const rightHz = leftHz + this._lastSpanHz;
        if (this._pinnedCursorHz < leftHz || this._pinnedCursorHz > rightHz) return;

        const x = ((this._pinnedCursorHz - leftHz) / this._lastSpanHz) * W;
        // Through the helper, not a hardcoded 20: on a short panel the axis
        // strip is not drawn at all, and the cursor has to reach the bottom
        // of the zone rather than stopping 20px short of it.
        const specTop = specH - SpectrumPanel.axisHeightFor(specH);

        ctx.save();

        // Solid cyan vertical line spanning the whole panel (spectrum + waterfall)
        // so the marker is visible even when the operator is studying the waterfall.
        ctx.strokeStyle = '#00d4ff';
        ctx.lineWidth = 1.5;
        ctx.beginPath();
        ctx.moveTo(x + 0.5, 0);
        ctx.lineTo(x + 0.5, specH);
        ctx.stroke();

        // Frequency label in a boxed background near the top of the spectrum.
        const label = (this._pinnedCursorHz / 1e6).toFixed(6) + ' MHz';
        ctx.font = 'bold 11px monospace';
        const padX = 4, padY = 2;
        const textWidth = ctx.measureText(label).width;
        const boxW = textWidth + padX * 2;
        const boxH = 16;
        // Prefer the label to the right of the cursor; flip to left near the right edge.
        const boxX = (x + boxW + 8 < W) ? x + 4 : x - boxW - 4;
        const boxY = 24;

        ctx.fillStyle = 'rgba(0, 60, 90, 0.9)';
        ctx.fillRect(boxX, boxY, boxW, boxH);
        ctx.strokeStyle = '#00d4ff';
        ctx.lineWidth = 1;
        ctx.strokeRect(boxX + 0.5, boxY + 0.5, boxW - 1, boxH - 1);

        ctx.fillStyle = '#ffffff';
        ctx.textAlign = 'left';
        ctx.textBaseline = 'top';
        ctx.fillText(label, boxX + padX, boxY + padY);

        ctx.restore();
    }

    // ── Hold overlay ─────────────────────────────────────────────────────────
    //
    // When setHold(true) freezes the spectrum, paint a subtle banner so the
    // operator sees the display isn't live. The status badge in the panel
    // header also says "Hold" (yellow), and the canvas is intentionally
    // not faded — operators want to study what's frozen, not look at
    // greyed-out data.
    _drawHoldOverlay(ctx, W, specH) {
        if (!this._hold) return;
        ctx.save();
        ctx.font         = 'bold 12px sans-serif';
        ctx.textAlign    = 'left';
        ctx.textBaseline = 'top';
        const label = 'HOLD';
        const padX = 6, padY = 3;
        const textWidth = ctx.measureText(label).width;
        ctx.fillStyle = 'rgba(200, 140, 0, 0.85)';
        ctx.fillRect(4, 4, textWidth + padX * 2, 20);
        ctx.fillStyle = '#000000';
        ctx.fillText(label, 4 + padX, 4 + padY);
        ctx.restore();
    }

    // ── Out-of-band dimming ──────────────────────────────────────────────────
    // The IC-7300's scope is a fixed ± window centred on the VFO, so on most
    // bands it spills past the amateur allocation (e.g. on 20 m the sweep runs
    // below 14.000 and above 14.350). Rather than crop — which would change the
    // horizontal scale per band and break every overlay's hz→x maths — we lay a
    // translucent dark veil over the out-of-band columns so the in-band section
    // clearly stands out while adjacent activity stays visible (just greyed).
    // Drawn between the trace and the axis/edge lines so those render crisp on
    // top. Same edge data as _drawBandEdges.
    _drawOutOfBandShade(ctx, W, specH) {
        if (this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;
        const leftHz  = this._viewLeftHz();
        const rightHz = leftHz + this._lastSpanHz;
        const edges = this._bandEdges ?? SpectrumPanel.BAND_EDGES;
        if (!edges || !edges.length) return;

        // In-band intervals overlapping the visible window, clipped to it.
        const inBand = [];
        for (const edge of edges) {
            const lo = Math.max(edge.lo, leftHz);
            const hi = Math.min(edge.hi, rightHz);
            if (hi > lo) inBand.push([lo, hi]);
        }
        inBand.sort((a, b) => a[0] - b[0]);

        const hzToX = (hz) => ((hz - leftHz) / this._lastSpanHz) * W;

        ctx.save();
        ctx.fillStyle = 'rgba(0, 0, 0, 0.6)';   // dim veil over out-of-band

        // Shade every gap: window-start → first band, between bands, last band →
        // window-end. If no band overlaps the window the whole thing is shaded.
        let cursor = leftHz;
        for (const [lo, hi] of inBand) {
            if (lo > cursor) {
                const x0 = hzToX(cursor);
                ctx.fillRect(x0, 0, hzToX(lo) - x0, specH);
            }
            if (hi > cursor) cursor = hi;
        }
        if (cursor < rightHz) {
            const x0 = hzToX(cursor);
            ctx.fillRect(x0, 0, hzToX(rightHz) - x0, specH);
        }
        ctx.restore();
    }

    // ── Band-edge guard rails ────────────────────────────────────────────────
    // Vertical red lines at the lower and upper edges of each amateur band
    // visible in the current spectrum window. Makes it visually obvious if
    // the operator tunes (deliberately or accidentally) outside the amateur
    // allocation. Edges are the broadest amateur envelopes (worldwide), so a
    // line at e.g. 7.300 MHz on 40m might be lenient in a Region 1 country
    // where the band ends at 7.200 — but it's never wrong (no transmission
    // is legal beyond these limits in any region).
    _drawBandEdges(ctx, W, specH) {
        if (this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;
        const leftHz  = this._viewLeftHz();
        const rightHz = leftHz + this._lastSpanHz;

        // Per-region edges (set by Index.cshtml from BAND_EDGES[region]) take
        // priority over the class-static worldwide envelope. Fall back if no
        // region-specific data has been supplied.
        const edges = this._bandEdges ?? SpectrumPanel.BAND_EDGES;

        ctx.save();
        ctx.strokeStyle = '#ff4040';
        ctx.lineWidth   = 1.5;
        ctx.setLineDash([4, 3]);   // dashed so it's clearly a "guard" not a "marker"

        for (const edge of edges) {
            for (const hz of [edge.lo, edge.hi]) {
                if (hz < leftHz || hz > rightHz) continue;
                const x = ((hz - leftHz) / this._lastSpanHz) * W;
                ctx.beginPath();
                ctx.moveTo(x, 0);
                ctx.lineTo(x, specH - 2);
                ctx.stroke();
            }
        }
        ctx.restore();
    }

    // ── Band-plan marker ticks ───────────────────────────────────────────────
    // Vertical ticks at the standard CW / FT8 / FT4 / RTTY / SSB activity
    // frequencies for the current region's band plan. Helps orient newer
    // operators who don't yet have the watering holes memorised.
    //
    // Labels are staggered across up to three rows when they would overlap
    // (e.g. FT8 at 14.074 and RTTY at 14.080 are only 6 kHz apart and would
    // collide at any reasonable span).
    _drawBandMarkers(ctx, W, specH) {
        if (!this._bandPlan || this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;

        const leftHz  = this._viewLeftHz();
        const rightHz = leftHz + this._lastSpanHz;

        // Collect all in-window markers with their pixel x and label width.
        const markers = [];
        for (const bandName in this._bandPlan) {
            const segments = this._bandPlan[bandName];
            for (const segKey in segments) {
                const seg = segments[segKey];
                if (!seg || typeof seg.freq !== 'number') continue;
                if (seg.freq < leftHz || seg.freq > rightHz) continue;
                const x     = ((seg.freq - leftHz) / this._lastSpanHz) * W;
                const label = seg.label || segKey;
                markers.push({ x, label });
            }
        }
        if (markers.length === 0) return;
        markers.sort((a, b) => a.x - b.x);

        ctx.save();
        // Band-plan segment marker font: bumped from 11px → 13px for
        // accessibility (Colin 2026-06-13 — the original size required a
        // magnifying glass to read the FT8/CW/SSB labels above the
        // spectrum).
        ctx.font        = '13px sans-serif';
        ctx.textAlign   = 'center';
        ctx.lineWidth   = 1;
        ctx.strokeStyle = '#80c0ff';
        ctx.fillStyle   = '#80c0ff';

        // Stagger labels across up to three rows so closely-spaced markers
        // (FT8 + RTTY on 20m being the worst case) remain readable.
        const rowGap       = 12;   // vertical spacing between label rows
        const maxRows      = 3;
        const minLabelGap  = 4;
        const rowRightEdge = new Array(maxRows).fill(-Infinity);

        for (const m of markers) {
            const halfWidth = ctx.measureText(m.label).width / 2;
            const leftEdge  = m.x - halfWidth;
            const rightEdge = m.x + halfWidth;

            let row = 0;
            for (let r = 0; r < maxRows; r++) {
                if (leftEdge >= rowRightEdge[r] + minLabelGap) { row = r; break; }
                row = r;
            }
            rowRightEdge[row] = rightEdge;

            // Tick mark — same position regardless of which row the label is on.
            ctx.beginPath();
            ctx.moveTo(m.x, specH - 18);
            ctx.lineTo(m.x, specH - 4);
            ctx.stroke();

            // Label — rendered above the tick, pushed up by `row` × rowGap
            // so overlapping labels stack vertically instead of overwriting.
            const labelY = specH - 20 - row * rowGap;
            ctx.fillText(m.label, m.x, labelY);
        }
        ctx.restore();
    }

    // ── DX cluster status badge ──────────────────────────────────────────────
    _drawDxBadge(ctx, W) {
        const label = `DX: ${this._dxStatus}`;
        let bg, fg;
        switch (this._dxStatus) {
            case 'connected':    bg = '#1e7e34'; fg = '#ffffff'; break;
            case 'connecting':   bg = '#b58900'; fg = '#000000'; break;
            case 'disconnected': bg = '#a03030'; fg = '#ffffff'; break;
            default:             bg = '#3a3a3a'; fg = '#aaaaaa'; break;
        }

        ctx.save();
        ctx.font         = 'bold 14px sans-serif';
        ctx.textBaseline = 'top';
        const padX = 8;
        const padY = 5;
        const textWidth = ctx.measureText(label).width;
        const w = textWidth + padX * 2;
        const h = 24;
        const x = W - w - 4;
        const y = 4;
        ctx.fillStyle = bg;
        ctx.fillRect(x, y, w, h);
        ctx.fillStyle = fg;
        ctx.textAlign = 'left';
        ctx.fillText(label, x + padX, y + padY);
        ctx.restore();
    }

    // Small badge in the top-left showing the radio's live scope mode
    // (CENT / FIX / SCROLL-C / SCROLL-F), read from the 27 00 waveform header.
    // _scopeMode stays undefined until a sweep carries one, so the badge is
    // drawn only when a mode is actually known.
    //
    // The axis no longer assumes Centre — it is drawn from the window centre the
    // sweep header reports (see _viewCentreHz) — so amber is no longer a
    // "the scale may be wrong" caution. Fixed mode was checked against an
    // IC-7300 MkII on 2026-08-13: on 20 m the radio reported 14.000–14.350 and
    // the trace, axis, band-plan markers and DX spots all lined up. Amber now
    // just distinguishes the mode at a glance; the two scroll modes share it
    // because they decode through the same lower/upper-edge path.
    _drawScopeModeBadge(ctx) {
        const mode = this._scopeMode;
        if (!mode) { this._scopeModeBadgeRect = null; return; }

        const aligned = (mode === 'CENT');
        const bg = aligned ? '#1e7e34' : '#b58900';
        const fg = aligned ? '#ffffff' : '#000000';

        ctx.save();
        ctx.font         = 'bold 14px sans-serif';
        ctx.textBaseline = 'top';
        const padX = 8;
        const padY = 5;
        const w = ctx.measureText(mode).width + padX * 2;
        const h = 24;
        const x = 4;
        const y = 4;
        ctx.fillStyle = bg;
        ctx.fillRect(x, y, w, h);
        ctx.fillStyle = fg;
        ctx.textAlign = 'left';
        ctx.fillText(mode, x + padX, y + padY);
        ctx.restore();

        // Remember the hit rect (canvas-internal pixels) so a click here toggles
        // the radio's scope mode instead of tuning.
        this._scopeModeBadgeRect = { x, y, w, h };
    }

    // ── DX cluster spot overlay ──────────────────────────────────────────────
    //
    // Draws a small downward-pointing tick at each spot's frequency with the
    // callsign label above. Spots outside the current span are skipped. When
    // multiple spots fall within ~50 px of each other their labels are
    // staggered vertically so they don't overlap.
    _drawSpots(ctx, W, specH) {
        if (!this._spots.length || this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;

        const leftHz  = this._viewLeftHz();
        const rightHz = leftHz + this._lastSpanHz;
        // When the user has ticked "Show only watched callsigns" in the DX
        // Watch popup, hide every spot that isn't flagged isWatched. The flag
        // is set by DxClusterService on the backend, so we just respect it.
        const onlyWatched = !!window.dxOnlyWatched;

        // Build a list of (x, spot) for spots in range, sorted left-to-right.
        const drawList = [];
        for (const s of forSpectrum(this._spots)) {
            if (s.frequencyHz < leftHz || s.frequencyHz > rightHz) continue;
            if (onlyWatched && !s.isWatched) continue;
            const x = ((s.frequencyHz - leftHz) / this._lastSpanHz) * W;
            drawList.push({ x, spot: s });
        }
        if (drawList.length === 0) return;
        drawList.sort((a, b) => a.x - b.x);

        ctx.save();
        ctx.font      = 'bold 13px sans-serif';
        ctx.textAlign = 'center';
        ctx.lineWidth   = 1.5;

        // Stagger labels across multiple rows so they don't overlap. For each
        // candidate label, measure its actual rendered width and find the
        // first row whose previous label's right edge is far enough left.
        // If no row has space, drop the label rather than overlap. Newer
        // spots are drawn last so they win when crowded — drawList is sorted
        // by x but spots are most-recent-first within the same x.
        //
        // Watched callsigns are drawn in bright red instead of yellow so the
        // operator can spot them at a glance amongst the regular cluster
        // traffic.
        const rowHeight    = 16;
        const maxRows      = 5;
        const minLabelGap  = 4;   // px between adjacent labels in the same row
        const rowRightEdge = new Array(maxRows).fill(-Infinity);

        for (const { x, spot } of drawList) {
            const halfWidth = ctx.measureText(spot.callsign).width / 2;
            const leftEdge  = x - halfWidth;
            const rightEdge = x + halfWidth;

            let row = -1;
            for (let r = 0; r < maxRows; r++) {
                if (leftEdge >= rowRightEdge[r] + minLabelGap) { row = r; break; }
            }
            if (row < 0) continue; // crowded — skip this label rather than overlap
            rowRightEdge[row] = rightEdge;
            const labelY = 14 + row * rowHeight;

            // Colour per spot — bright red for watched callsigns, yellow otherwise.
            const colour = spot.isWatched ? '#ff4040' : '#ffcc33';
            ctx.fillStyle   = colour;
            ctx.strokeStyle = colour;

            // Callsign label.
            ctx.fillText(spot.callsign, x, labelY);

            // Tick mark dropping from the label to mid-spectrum.
            const tickTop = labelY + 2;
            const tickBot = tickTop + 6;
            ctx.beginPath();
            ctx.moveTo(x, tickTop);
            ctx.lineTo(x, tickBot);
            ctx.stroke();
        }

        ctx.restore();
    }

    // ── Spectrum trace ───────────────────────────────────────────────────────

    _drawSpectrum(ctx, bins, W, specH) {
        const N      = bins.length;
        const dbMin  = this._dbMin;
        const dbMax  = this._dbMax;
        const range  = dbMax - dbMin;

        // The bottom AXIS_H px of the spectrum zone are reserved for the frequency
        // labels (drawn later by _drawFrequencyAxis). Map the trace, grid and dB
        // scale into the area *above* that strip so the noise floor can sit right on
        // top of the labels instead of hiding behind them — that's what removes the
        // dead space the operator saw between the floor and the waterfall.
        const H = Math.max(1, specH - SpectrumPanel.axisHeightFor(specH));

        // Background — fill the whole zone (incl. the axis strip's backing) so no
        // gap shows; the axis strip repaints its own darker band over the bottom.
        ctx.fillStyle = '#0a0a14';
        ctx.fillRect(0, 0, W, specH);

        // Horizontal grid lines at a "nice" dB step chosen for the current range,
        // aligned to round multiples so the scale reads cleanly at any Range.
        const dbStep = this._niceDbStep(range);
        ctx.strokeStyle = '#1e2030';
        ctx.lineWidth   = 1;
        for (let db = Math.ceil(dbMin / dbStep) * dbStep; db <= dbMax; db += dbStep) {
            const y = H - ((db - dbMin) / range) * H;
            ctx.beginPath();
            ctx.moveTo(0, y);
            ctx.lineTo(W, y);
            ctx.stroke();
        }

        // Build the trace path
        ctx.beginPath();
        for (let i = 0; i < N; i++) {
            const x = (i / N) * W;
            const y = H - Math.max(0, Math.min(1, (bins[i] - dbMin) / range)) * H;
            if (i === 0) ctx.moveTo(x, y);
            else         ctx.lineTo(x, y);
        }

        // Close path to the bottom of the trace area (top of the axis strip) to fill
        ctx.lineTo(W, H);
        ctx.lineTo(0, H);
        ctx.closePath();

        const audio = this._look === 'audio';
        if (!audio) {
            ctx.fillStyle = 'rgba(0, 140, 255, 0.18)';
            ctx.fill();
        }

        // Redraw the outline on top of the fill
        ctx.beginPath();
        for (let i = 0; i < N; i++) {
            const x = (i / N) * W;
            const y = H - Math.max(0, Math.min(1, (bins[i] - dbMin) / range)) * H;
            if (i === 0) ctx.moveTo(x, y);
            else         ctx.lineTo(x, y);
        }
        ctx.strokeStyle = audio ? '#4fc3f7' : '#00aaff';
        ctx.lineWidth   = audio ? 1 : 1.5;
        ctx.stroke();

        // dB scale down the right edge — shows the exact values the Range window
        // spans, including the true top and bottom, so the vertical scale is
        // readable at a glance. Confined to the trace area (above the axis strip).
        this._drawDbScale(ctx, W, H, dbMin, dbMax, range, dbStep);

        // The VFO frequency readout used to be centred here, as plain text that
        // was never meant to indicate a position. That reasoning does not survive
        // contact with Fixed mode: a frequency printed at the top of the canvas
        // sits directly above a point on the axis, so it reads as a label for
        // that point no matter what it was intended as. On a 14.000–14.350
        // window it announced "14.075000 MHz" over the 14.175 mark. It now
        // travels with the marker — see _drawVfoMarker.
    }

    // Pick a "nice" dB grid step (5/10/20/25/50/100) that yields roughly half a
    // dozen gridlines across the current vertical range, so the scale stays
    // legible whether the Range slider is at 20 dB or 140 dB.
    _niceDbStep(range) {
        const steps = [5, 10, 20, 25, 50, 100];
        const target = 6;
        return steps.find(s => range / s <= target) ?? steps[steps.length - 1];
    }

    // Draw the dB scale down the right edge: a label at each nice gridline level
    // plus the exact top and bottom of the window, each on a dark backing strip so
    // it stays readable over the trace. This is the "what dB is it set to" readout.
    _drawDbScale(ctx, W, H, dbMin, dbMax, range, step) {
        if (range <= 0) return;

        // Nice multiples inside the window, plus the true endpoints.
        const levels = new Set();
        for (let db = Math.ceil(dbMin / step) * step; db <= dbMax; db += step)
            levels.add(db);
        levels.add(dbMin);
        levels.add(dbMax);

        ctx.save();
        ctx.font         = '12px monospace';
        ctx.textAlign    = 'right';
        ctx.textBaseline = 'alphabetic';
        for (const db of levels) {
            // Clamp so the top/bottom labels sit fully on-screen rather than being
            // clipped at the very edge.
            let y = H - ((db - dbMin) / range) * H;
            y = Math.max(12, Math.min(H - 3, y));

            // Round for display. The "nice" gridline levels are whole numbers,
            // but dbMin/dbMax are the raw auto-noise-floor endpoints, so the top
            // and bottom labels were rendering as "-117.75503294890567".
            const shown = Math.round(db);
            const text  = db === dbMax ? `${shown} dB` : `${shown}`;
            const tw   = ctx.measureText(text).width;

            ctx.fillStyle = 'rgba(6, 8, 16, 0.72)';
            ctx.fillRect(W - tw - 10, y - 12, tw + 10, 14);

            ctx.strokeStyle = 'rgba(120, 140, 170, 0.55)';
            ctx.lineWidth   = 1;
            ctx.beginPath();
            ctx.moveTo(W - tw - 12, y - 5);
            ctx.lineTo(W - tw - 7,  y - 5);
            ctx.stroke();

            ctx.fillStyle = '#9fb3cc';
            ctx.fillText(text, W - 4, y - 2);
        }
        ctx.restore();
    }

    // ── Frequency axis ───────────────────────────────────────────────────────

    _drawFrequencyAxis(ctx, bins, W, specH, centreHz, spanHz) {
        const axisH  = SpectrumPanel.axisHeightFor(specH);
        if (!axisH) return;                 // too short to spare the strip
        const tickY0 = specH - axisH;       // top of axis strip
        const labelY = specH - 4;           // baseline for text

        ctx.fillStyle = '#111118';
        ctx.fillRect(0, tickY0, W, axisH);

        // Only skip labels when FrequencyA has never been set (C# long default = 0).
        // Any non-zero persisted frequency is treated as valid; FTdx101MP range is 30 kHz–75 MHz.
        if (this._viewCentreHz() <= 0) {
            ctx.fillStyle = '#667799';
            ctx.font = '10px monospace';
            ctx.textAlign = 'center';
            ctx.fillText('No VFO frequency available', W / 2, labelY);
            return;
        }

        // First tick at the next multiple of stepHz above the left edge. The
        // window's own centre, not the VFO — see _viewCentreHz.
        const leftHz = this._viewLeftHz(spanHz);

        // The VFO marker is NOT drawn here. It used to be, and at 40% alpha in
        // very nearly the trace's own blue it was then painted over by the band
        // edges, band markers and DX spots that follow this call — invisible on
        // a busy 20 m sweep, which is exactly where Fixed mode needs it most.
        // It is drawn last instead: see _drawVfoMarker.

        // Choose a "nice" tick interval that gives roughly 6–12 ticks across the span.
        // Candidate steps in Hz: 50k, 100k, 200k, 250k, 500k, 1M, 2M, 5M, 10M
        const steps = [50e3, 100e3, 200e3, 250e3, 500e3, 1e6, 2e6, 5e6, 10e6];
        const targetTicks = 8;
        const stepHz = steps.find(s => spanHz / s <= targetTicks) ?? steps[steps.length - 1];

        const firstHz = Math.ceil(leftHz / stepHz) * stepHz;

        // Frequency-axis tick label font: bumped from 10px → 13px for
        // accessibility (Colin 2026-06-13 — the MHz numbers under the
        // tick marks were unreadable without a magnifying glass).
        // 13px fits within the existing 20px axisH (label baseline at
        // specH-4 leaves room for glyphs above).
        ctx.font      = '13px monospace';
        ctx.textAlign = 'center';

        for (let tickHz = firstHz; tickHz <= leftHz + spanHz; tickHz += stepHz) {
            const x = ((tickHz - leftHz) / spanHz) * W;

            // Tick line
            const isVfo = Math.abs(tickHz - this._vfoHz) < stepHz * 0.01;
            ctx.strokeStyle = isVfo ? SpectrumPanel.VFO_MARKER : '#334466';
            ctx.lineWidth   = 1;
            ctx.beginPath();
            ctx.moveTo(x, tickY0);
            ctx.lineTo(x, tickY0 + 4);
            ctx.stroke();

            // Label — skip if too close to edge or below 0 Hz
            if (x < 24 || x > W - 24 || tickHz <= 0) continue;

            const mhz    = tickHz / 1e6;
            const label  = mhz.toFixed(6);

            ctx.fillStyle = isVfo ? '#44aaff' : '#8899bb';
            ctx.fillText(label, x, labelY);
        }
    }

    // ── Crosshair overlay ────────────────────────────────────────────────────

    _drawCrosshair(ctx, W, specH, spanHz) {
        if (this._crosshairX === null || this._lastSpanHz <= 0 || this._viewCentreHz() <= 0) return;

        const x = this._crosshairX;
        const y = this._crosshairY;

        // Only draw inside the spectrum area (above the axis strip), and
        // through the helper because on a short panel there is no strip.
        const specTop = specH - SpectrumPanel.axisHeightFor(specH);
        if (y < 0 || y > specTop) return;

        // Vertical line
        ctx.save();
        ctx.strokeStyle = 'rgba(255, 255, 255, 0.5)';
        ctx.lineWidth   = 1;
        ctx.setLineDash([4, 4]);
        ctx.beginPath();
        ctx.moveTo(x, 0);
        ctx.lineTo(x, specTop);
        ctx.stroke();

        // Horizontal line
        ctx.beginPath();
        ctx.moveTo(0, y);
        ctx.lineTo(W, y);
        ctx.stroke();
        ctx.setLineDash([]);

        // Frequency at cursor
        const leftHz  = this._viewLeftHz(spanHz);
        const freqHz  = leftHz + (x / W) * spanHz;
        const label   = (freqHz / 1e6).toFixed(6) + ' MHz';

        // Crosshair frequency readout font: bumped from 11px → 14px for
        // accessibility (Colin 2026-06-13, same release as the axis-label
        // bumps). Background box height grew from 16px → 20px and the
        // y-offset from -12 to -15 to fit the larger glyphs cleanly.
        ctx.font      = '14px monospace';
        const pad     = 4;
        const tw      = ctx.measureText(label).width;

        // Position label to the right of cursor, flip left near the right edge.
        const lx = (x + tw + pad * 2 + 6 < W) ? x + pad : x - tw - pad * 2;
        const ly = Math.max(17, Math.min(y - pad, specTop - 4));

        ctx.fillStyle = 'rgba(0, 0, 0, 0.6)';
        ctx.fillRect(lx, ly - 15, tw + pad * 2, 20);

        ctx.fillStyle = '#ffffff';
        ctx.textAlign = 'left';
        ctx.fillText(label, lx + pad, ly);

        ctx.restore();
    }

    // ── Waterfall ────────────────────────────────────────────────────────────

    _scrollWaterfall(ctx, bins, W, specH, wfH) {
        // Lazily allocate or reallocate when the canvas size changes.
        if (!this._waterfallData || this._waterfallCols !== W || this._waterfallRows !== wfH) {
            this._waterfallCols = W;
            this._waterfallRows = wfH;
            this._waterfallData = ctx.createImageData(W, wfH);
            // Initialise to black.
            this._waterfallData.data.fill(0);
            for (let p = 3; p < this._waterfallData.data.length; p += 4)
                this._waterfallData.data[p] = 255;   // alpha = 255
        }

        const data = this._waterfallData.data;
        const N    = bins.length;

        // Shift all existing rows down by one pixel (4 bytes per pixel, W pixels per row).
        const rowBytes = W * 4;
        data.copyWithin(rowBytes, 0, data.length - rowBytes);

        // Draw new row at the top.
        for (let x = 0; x < W; x++) {
            const binIdx = Math.floor((x / W) * N);
            const [r, g, b] = this._dbToColor(bins[binIdx]);
            const p = x * 4;
            data[p + 0] = r;
            data[p + 1] = g;
            data[p + 2] = b;
            data[p + 3] = 255;
        }

        ctx.putImageData(this._waterfallData, 0, specH);
    }

    // ── Status overlay ───────────────────────────────────────────────────────

    _drawStatusOverlay(status) {
        const canvas = document.getElementById(this._canvasId);
        if (!canvas) return;

        const ctx = canvas.getContext('2d');
        const W   = canvas.width;
        const H   = canvas.height;

        if (status === 'streaming') {
            // Clear any previous overlay; the next data frame will paint correctly.
            return;
        }

        // If we have a previous frame and this is just a brief transition
        // (span change, radio reconnect), keep the existing spectrum visible
        // instead of wiping to a "connecting…" message. The status badge in
        // the panel header carries the state info; blanking out a working
        // spectrum for a 3-second reconnect is jarring.
        if ((status === 'connecting' || status === 'disconnected') && this._lastBins) {
            this._render();
            return;
        }

        const messages = {
            connecting:   'Waiting for the radio’s band scope…',
            disconnected: 'Radio unavailable — retrying every 5 s',
            unconfigured: 'Band scope is off — switch it on above the panel',
            // With X-Watch on (Index wireCrossBandWatch), the next peek fills it.
            outofrange:   window.__iwcWatchOn?.() ? 'Waiting for data' : 'Watch VFO is off-screen — widen the scope span, or switch X-Watch on',
            blocked:      'The radio refused to send scope data',
        };

        const line1 = messages[status] ?? `Scope status: ${status}`;
        const detail = (status === 'disconnected' || status === 'blocked') && this._errorDetail
            ? this._errorDetail
            : null;

        ctx.fillStyle = '#0a0a14';
        ctx.fillRect(0, 0, W, H);

        ctx.textAlign = 'center';

        // The "blocked" reason is a couple of sentences of instructions (which
        // radio menu to change, and to what), so it has to wrap. The other
        // details are short enough that one line has always been fine, and
        // wrapping them costs nothing.
        ctx.font = '11px sans-serif';
        const lines = detail ? this._wrapText(ctx, detail, W - 32) : [];

        const lineH = 15;
        // Centre the whole block — heading plus however many wrapped lines.
        const top = H / 2 - (lines.length * lineH) / 2;

        ctx.fillStyle = '#8899bb';
        ctx.font = '14px sans-serif';
        ctx.fillText(line1, W / 2, top);

        ctx.font      = '11px sans-serif';
        ctx.fillStyle = '#cc6655';
        lines.forEach((l, i) => ctx.fillText(l, W / 2, top + 18 + i * lineH));
    }

    /** Greedy word-wrap for overlay text. Returns an array of lines. */
    _wrapText(ctx, text, maxWidth) {
        const words = String(text).split(/\s+/).filter(Boolean);
        const lines = [];
        let line = '';
        for (const w of words) {
            const next = line ? line + ' ' + w : w;
            if (line && ctx.measureText(next).width > maxWidth) {
                lines.push(line);
                line = w;
            } else {
                line = next;
            }
        }
        if (line) lines.push(line);
        return lines;
    }

    // ── Accessibility ────────────────────────────────────────────────────────

    /** Announce text to screen readers via the shared ARIA live region in site.js. */
    _announceToScreenReader(text) {
        let lr = document.getElementById('_sr_live');
        if (!lr) {
            // Fallback: create a local live region if site.js hasn't run yet.
            // assertive (matching site.js's primary live region) so new
            // cursor announcements interrupt rather than queue.
            lr = document.createElement('div');
            lr.id = '_sr_live';
            lr.setAttribute('aria-live', 'assertive');
            lr.setAttribute('aria-atomic', 'true');
            lr.style.cssText = 'position:absolute;left:-9999px;width:1px;height:1px;overflow:hidden;';
            document.body.appendChild(lr);
        }
        lr.textContent = '';
        requestAnimationFrame(() => { lr.textContent = text; });
    }

    // ── Color mapping ────────────────────────────────────────────────────────

    /**
     * Maps a dBFS value to an RGB thermal colour: black → blue → cyan →
     * green → yellow → red.
     *
     * The waterfall uses a FIXED reference window (−120 … 0 dBFS), deliberately
     * independent of the Low/High trace sliders, so "Bright = Off" always means
     * the same dark baseline. The Bright slider (_wfBrightDb) is the only thing
     * that lifts weak signals up the colour scale — it's YWC's old "gain"
     * brightening, as a dedicated waterfall control. Instance method (not
     * static) so it can read the per-panel brightness.
     */
    _dbToColor(db) {
        // The Sharp look: the audio waterfall's colours over the trace's window.
        if (this._look === 'audio') {
            const span = Math.max(1, this._dbMax - this._dbMin);
            const v = Math.max(0, Math.min(255, Math.round((db - this._dbMin + this._wfBrightDb) / span * 255)));
            return SpectrumPanel.audioColour(v);
        }
        // Bright slider adds _wfBrightDb of lift before mapping into the fixed
        // 120 dB window; at Off (0) the mapping is the original dark baseline.
        const t = Math.max(0, Math.min(1, (db + this._wfBrightDb + 120) / 120));
        if (t < 0.2)  return [0,                   0,                   Math.round(t * 5 * 180)];
        if (t < 0.4)  return [0,                   Math.round((t - 0.2) * 5 * 200), 180];
        if (t < 0.6)  return [0,                   200,                 Math.round(180 - (t - 0.4) * 5 * 180)];
        if (t < 0.8)  return [Math.round((t - 0.6) * 5 * 255), 200,    0];
        return               [255,                 Math.round(200 - (t - 0.8) * 5 * 200), 0];
    }
}

// The audio waterfall's colours (radio-audio-waterfall.js), by level 0-255.
SpectrumPanel.AUDIO_STOPS = [[0, 0x000000], [60, 0x00008C], [120, 0x00AADC], [170, 0xF0E600], [215, 0xE61E00], [255, 0xFFFFFF]];
SpectrumPanel.audioColour = (v) => {
    const s = SpectrumPanel.AUDIO_STOPS;
    let i = 1;
    while (i < s.length - 1 && v > s[i][0]) i++;
    const [p0, c0] = s[i - 1], [p1, c1] = s[i];
    const f = (v - p0) / (p1 - p0);
    const ch = (c, k) => (c >> k) & 255;
    return [16, 8, 0].map(k => Math.round(ch(c0, k) + (ch(c1, k) - ch(c0, k)) * f));
};

// Amateur band envelopes in Hz — the broadest worldwide limits, used to draw
// red guard-rail lines at the edges of each band on the spectrum. These are
// not per-region; a Region-1 operator may see a guard rail at 7.300 MHz where
// the legal limit is actually 7.200, but the inverse is never true (no region
// permits TX beyond these envelopes).
SpectrumPanel.BAND_EDGES = [
    { name: '160m', lo:   1800000, hi:   2000000 },
    { name:  '80m', lo:   3500000, hi:   4000000 },
    { name:  '60m', lo:   5250000, hi:   5450000 },
    { name:  '40m', lo:   7000000, hi:   7300000 },
    { name:  '30m', lo:  10100000, hi:  10150000 },
    { name:  '20m', lo:  14000000, hi:  14350000 },
    { name:  '17m', lo:  18068000, hi:  18168000 },
    { name:  '15m', lo:  21000000, hi:  21450000 },
    { name:  '12m', lo:  24890000, hi:  24990000 },
    { name:  '10m', lo:  28000000, hi:  29700000 },
    { name:   '6m', lo:  50000000, hi:  54000000 },
    { name:   '4m', lo:  70000000, hi:  70500000 },
    { name:   '2m', lo: 144000000, hi: 148000000 },
];
