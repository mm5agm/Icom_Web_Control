// The Remote Audio page (/remote-audio). The session, capture and playback are
// the shared core/js/audio, by Fabio Valente CS7CDC for YWC; this is IWC's own
// page around them.
//
// The server lets the microphone through to the radio only while IWC's TX
// button holds transmit, so the microphone can be live here with TX off.
import { createAudioSession } from './audio-session.js?v=1';
import { supportsWebCodecsOpus } from './audio-protocol.js?v=1';

const MIC_KEY = 'iwc.remoteAudio.mic';
const LISTEN_KEY = 'iwc.remoteAudio.listenOnly';
const CODEC_KEY = 'iwc.remoteAudio.codec';
// IWC's sound capture arrives 50 ms at a time, so the buffer is deeper than YWC's.
const JITTER = { maxFrames: 16, prefillFrames: 8 };

const load = (key) => { try { return localStorage.getItem(key) || ''; } catch { return ''; } };
const save = (key, value) => { try { localStorage.setItem(key, value); } catch { /* private window */ } };

export function startRemoteAudioPage() {
  const $ = (id) => document.getElementById(id);
  const ui = {
    start: $('raStart'), stop: $('raStop'), status: $('raStatus'), tx: $('raTx'), vfo: $('raVfo'),
    micMute: $('raMicMute'), rxMute: $('raRxMute'), rxMeter: $('raRxMeter'), txMeter: $('raTxMeter'),
    rxGain: $('raRxGain'), txGain: $('raTxGain'), mic: $('raMic'), codec: $('raCodec'), listen: $('raListenOnly'),
    problem: $('raProblem'), warning: $('raWarning'),
  };

  let session = null;
  let starting = false;
  let enabled = false;
  let transmitDevice = null;
  let listenLocked = false; // full network operation with transmitting over the network off, so no microphone
  let noMic = false;        // this session is listening only
  let transmitting = false;
  let holding = false;      // this page turned transmit on
  let txBusy = false;
  let gainTimer = null;

  const show = (el, text) => { el.textContent = text || ''; el.hidden = !text; };
  const live = () => !!session?.running;

  function refresh() {
    ui.start.disabled = !enabled || starting || live();
    ui.stop.disabled = !starting && !live();
    ui.rxMute.disabled = !live();
    ui.micMute.disabled = !live() || noMic;
    ui.listen.disabled = listenLocked || starting || live();
    ui.mic.disabled = ui.txGain.disabled = ui.listen.checked;
    $('raListenNote').hidden = !listenLocked;
    // Off is always allowed; on needs a microphone path to the radio.
    ui.tx.disabled = txBusy || !(transmitting || (live() && transmitDevice && !noMic));
    ui.tx.setAttribute('aria-pressed', String(transmitting));
    ui.tx.textContent = transmitting ? 'TX ON - press to stop' : 'TX';
  }

  async function json(url, options) {
    const res = await fetch(url, { cache: 'no-store', ...options });
    const body = await res.json().catch(() => ({}));
    if (!res.ok) throw new Error(body.error || `IWC answered ${res.status}.`);
    return body;
  }
  const post = (url, body, extra) => json(url, {
    method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body), ...extra,
  });

  // --- transmit ---------------------------------------------------------
  async function setTx(on) {
    if (txBusy) return;
    txBusy = true;
    refresh();
    // No more "still here" from now on: if this request fails, the server
    // turns transmit off by itself 8 s after the last one.
    if (!on) window.__txKeepAlive?.stop();
    try {
      const d = await post('/api/cat/tx', { transmit: on });
      transmitting = !!d.transmitting;
      holding = on && transmitting;
      if (on && !transmitting) show(ui.problem, 'The radio did not go to transmit.');
    } catch (e) {
      show(ui.problem, on ? `Couldn't turn transmit on: ${e.message}` : `Couldn't turn transmit off: ${e.message}`);
    } finally {
      txBusy = false;
      refresh();
    }
    // The audio stopped while the radio was being keyed.
    if (holding && !live()) await releaseTx();
  }

  /** Transmit off, if this page turned it on. */
  async function releaseTx() {
    if (!holding) return;
    holding = false;
    await setTx(false);
  }

  async function pollTx() {
    if (txBusy) return;
    try {
      const d = await json('/api/cat/tx');
      if (txBusy) return;
      transmitting = !!d.transmitting;
      if (!transmitting) holding = false;
      $('raVfo').textContent = `VFO ${d.txVfo === 1 ? 'B' : 'A'}`;
      refresh();
    } catch { /* the next poll tells */ }
  }

  // --- audio ------------------------------------------------------------
  function setMuted(button, muted, offText, onText) {
    button.setAttribute('aria-pressed', String(muted));
    button.textContent = muted ? onText : offText;
  }
  function resetMutes() {
    setMuted(ui.micMute, false, 'Mute microphone', 'Microphone muted');
    setMuted(ui.rxMute, false, 'Mute radio sound', 'Radio sound muted');
  }

  async function start() {
    if (starting || live()) return;
    starting = true;
    show(ui.problem, '');
    ui.status.textContent = 'Connecting...';
    const mine = createAudioSession({
      onStatus: (status) => {
        if (session !== mine || status !== 'disconnected') return;
        // The network or IWC went away: never leave the radio keyed.
        session = null;
        ui.status.textContent = 'Connection lost';
        show(ui.problem, 'The connection to IWC was lost. Press Start audio to try again.');
        ended();
      },
      onLevels: (rx, tx) => { ui.rxMeter.value = rx; ui.txMeter.value = tx; },
      onError: (message) => show(ui.problem, message),
    });
    session = mine;
    refresh();
    try {
      await readStatus();
      noMic = ui.listen.checked;
      await mine.start({ listenOnly: noMic, deviceId: ui.mic.value, preferredCodec: ui.codec.value, jitter: JITTER });
      if (session !== mine) { await mine.stop(); return; }   // Stop was pressed meanwhile
      ui.status.textContent = 'Connected';
      resetMutes();
      fillMics();
      if (!noMic) checkTransmit();
    } catch (e) {
      await mine.stop();
      if (session !== mine) return;
      session = null;
      ui.status.textContent = 'Not connected';
      show(ui.problem, e.name === 'NotAllowedError'
        ? 'The browser refused the microphone. Allow it for this page, or tick Listen only, then press Start audio again.'
        : e.name === 'NotFoundError' || e.name === 'OverconstrainedError'
          ? 'That microphone is not there. Choose another one, or tick Listen only, then press Start audio again.'
          : e.message);
    } finally {
      if (session === mine || session === null) starting = false;
      refresh();
    }
  }

  async function stop() {
    const old = session;
    session = null;
    starting = false;
    ui.status.textContent = 'Not connected';
    // Transmit off first, then the sound.
    const off = releaseTx();
    ended();
    await off;
    await old?.stop();
    refresh();
  }

  function ended() {
    ui.rxMeter.value = ui.txMeter.value = 0;
    resetMutes();
    show(ui.warning, '');
    releaseTx();
    refresh();
  }

  async function checkTransmit() {
    try {
      const { warnings } = await json('/api/audio/transmit-check');
      if (live()) show(ui.warning, warnings.join('\n'));
    } catch { /* only advice */ }
  }
  // While something is wrong, look again, so the warning goes when it's put right.
  setInterval(() => { if (live() && !noMic && !ui.warning.hidden && !transmitting) checkTransmit(); }, 5000);

  // --- settings ---------------------------------------------------------
  function gainText() {
    $('raRxGainText').textContent = `${ui.rxGain.value}%`;
    $('raTxGainText').textContent = `${ui.txGain.value}%`;
  }
  function gainChanged() {
    gainText();
    const gain = { rx: ui.rxGain.value / 100, tx: ui.txGain.value / 100 };
    session?.setGain(gain);
    clearTimeout(gainTimer);
    gainTimer = setTimeout(() => post('/api/audio/gain', gain).catch(() => { }), 400);
  }

  async function readStatus() {
    const s = await json('/api/audio/status');
    enabled = s.enabled;
    transmitDevice = s.transmitDevice;
    listenLocked = s.fullNetwork && !s.networkTransmit;
    ui.listen.checked = listenLocked || load(LISTEN_KEY) === '1';
    $('raDisabled').hidden = enabled;
    $('raRxDevice').textContent = s.receiveDevice || 'Windows default input (choose the radio under CW Reader in Settings)';
    $('raTxDevice').textContent = s.transmitDevice || (s.fullNetwork ? 'nowhere: transmitting over the network is switched off' : 'no USB sound device found for the radio (choose it on the Voice Keyer page)');
    return s;
  }

  async function fillMics() {
    try {
      const mics = (await navigator.mediaDevices.enumerateDevices())
        .filter(d => d.kind === 'audioinput' && d.deviceId && d.deviceId !== 'default');
      const wanted = load(MIC_KEY);
      ui.mic.length = 1;
      // Names are empty until the browser has been given permission once.
      mics.forEach((d, i) => ui.mic.add(new Option(d.label || `Microphone ${i + 1}`, d.deviceId)));
      ui.mic.value = mics.some(d => d.deviceId === wanted) ? wanted : '';
    } catch { /* the default microphone stays */ }
  }

  // --- wiring -----------------------------------------------------------
  ui.start.addEventListener('click', start);
  ui.stop.addEventListener('click', stop);
  ui.tx.addEventListener('click', () => setTx(!transmitting));
  ui.micMute.addEventListener('click', () => {
    const muted = ui.micMute.getAttribute('aria-pressed') !== 'true';
    session?.setMicMuted(muted);
    setMuted(ui.micMute, muted, 'Mute microphone', 'Microphone muted');
  });
  ui.rxMute.addEventListener('click', () => {
    const muted = ui.rxMute.getAttribute('aria-pressed') !== 'true';
    session?.setRxMuted(muted);
    setMuted(ui.rxMute, muted, 'Mute radio sound', 'Radio sound muted');
  });
  ui.rxGain.addEventListener('input', gainChanged);
  ui.txGain.addEventListener('input', gainChanged);
  ui.mic.addEventListener('change', () => save(MIC_KEY, ui.mic.value));
  ui.listen.addEventListener('change', () => { save(LISTEN_KEY, ui.listen.checked ? '1' : ''); refresh(); });
  ui.codec.addEventListener('change', () => save(CODEC_KEY, ui.codec.value));
  // Closing the page: say so at once rather than leave it to the server's 8 s.
  window.addEventListener('pagehide', () => {
    if (holding) post('/api/cat/tx', { transmit: false }, { keepalive: true }).catch(() => { });
  });

  if (!supportsWebCodecsOpus()) {
    const opus = ui.codec.querySelector('option[value="opus"]');
    opus.disabled = true;
    opus.textContent = 'Opus (not in this browser)';
    ui.codec.value = 'pcm16';
  } else if (load(CODEC_KEY) === 'pcm16') ui.codec.value = 'pcm16';

  const secure = window.isSecureContext;
  $('raInsecure').hidden = secure;
  if (secure) fillMics();

  refresh();
  readStatus().then(s => {
    if (!secure) enabled = false;
    ui.rxGain.value = Math.round(s.rxGain * 100);
    ui.txGain.value = Math.round(s.txGain * 100);
    gainText();
    refresh();
  }).catch(e => show(ui.problem, e.message));
  pollTx();
  setInterval(pollTx, 1000);
}
