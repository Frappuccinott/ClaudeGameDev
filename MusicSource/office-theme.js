// Ofis müziği: tamamı kodla sentezlenir, dışarıdan örnek (sample) kullanılmaz.
// Kullanım: node office-theme.js cikti.wav
// 48 ölçü, 90 BPM, 128 saniye. Notaların kuyruğu parçanın başına sarılır, bu yüzden döngüde kesinti olmaz.
const fs = require('fs');

const SR = 44100, BPM = 90, BARS = 48;
const BEAT = Math.round(SR * 60 / BPM);
const N = BEAT * 4 * BARS;
const SWING = 0.055; // ikinci 16'lıklar bu kadar vuruş geç gelir
const TAU = Math.PI * 2;

let seed = 20261226;
const rnd = () => {
  seed = (seed + 0x6d2b79f5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
};
const noise = () => rnd() * 2 - 1;
const hz = m => 440 * Math.pow(2, (m - 69) / 12);

const bus = () => ({ l: new Float32Array(N), r: new Float32Array(N) });
const keys = bus(), pad = bus(), lead = bus(), bass = bus(), drums = bus(), send = bus();

// Vuruş cinsinden zamanı örnek numarasına çevirir, 16'lık swing ve küçük insan payı ekler
const at = (bar, beat, human = 0.004) => {
  const sixteenth = Math.round(beat * 4);
  const swing = Math.abs(beat * 4 - sixteenth) < 0.01 && sixteenth % 2 ? SWING : 0;
  return Math.round((bar * 4 + beat + swing) * BEAT + noise() * human * SR);
};

function play(target, start, seconds, pan, gain, wet, voice) {
  const n = Math.floor(seconds * SR);
  const gl = gain * Math.cos((pan + 1) * Math.PI / 4), gr = gain * Math.sin((pan + 1) * Math.PI / 4);
  for (let i = 0; i < n; i++) {
    const s = voice(i / SR, i) * Math.min(1, (n - i) / 400);
    const k = (((start + i) % N) + N) % N;
    target.l[k] += s * gl; target.r[k] += s * gr;
    if (wet) { send.l[k] += s * gl * wet; send.r[k] += s * gr * wet; }
  }
}

// ---- Çalgılar ----
function rhodes(start, midi, dur, vel, pan) {
  const f = hz(midi), rel = 0.22;
  play(keys, start, dur + rel * 4, pan, 0.15 * vel, 0.3, t => {
    const env = Math.min(1, t / 0.004) * Math.exp(-t * 1.1) * (t > dur ? Math.exp(-(t - dur) / rel) : 1);
    const body = Math.sin(TAU * f * t + (0.9 * vel * Math.exp(-t * 3.5) + 0.12) * Math.sin(TAU * f * t));
    const tine = 0.11 * vel * Math.exp(-t * 11) * Math.sin(TAU * f * 7 * t);
    return env * (body + tine);
  });
}

function vibes(start, midi, dur, vel, pan = 0.12) {
  const f = hz(midi), rel = 0.3;
  play(lead, start, dur + rel * 4, pan, 0.2 * vel, 0.55, t => {
    const env = Math.min(1, t / 0.003) * Math.exp(-t * 1.5) * (t > dur ? Math.exp(-(t - dur) / rel) : 1);
    const vib = 0.05 * Math.min(1, t * 2) * Math.sin(TAU * 5.1 * t);
    return env * (Math.sin(TAU * f * t + vib) + 0.2 * Math.exp(-t * 5) * Math.sin(TAU * f * 4 * t)
      + 0.05 * Math.exp(-t * 18) * Math.sin(TAU * f * 10 * t));
  });
}

function pluck(start, midi, vel, pan) {
  const f = hz(midi);
  play(lead, start, 0.9, pan, 0.075 * vel, 0.8, t =>
    Math.min(1, t / 0.002) * Math.exp(-t * 6) *
    (Math.sin(TAU * f * t) + 0.35 * Math.exp(-t * 9) * Math.sin(TAU * f * 2 * t) + 0.12 * Math.exp(-t * 14) * Math.sin(TAU * f * 3 * t)));
}

function padNote(start, midi, dur, vel, pan) {
  const f = hz(midi), p = rnd() * TAU;
  play(pad, start, dur + 1.2, pan, 0.03 * vel, 0.7, t => {
    const env = Math.min(1, t / 0.7) * (t > dur ? Math.max(0, 1 - (t - dur) / 1.2) : 1);
    let s = 0;
    for (const d of [0.9965, 1, 1.0035])
      for (let h = 1; h <= 4; h++) s += Math.sin(TAU * f * d * h * t + p * h * d) / (h * h);
    return env * s * (0.85 + 0.15 * Math.sin(TAU * 0.23 * t + p));
  });
}

function bassNote(start, midi, dur, vel) {
  const f = hz(midi);
  play(bass, start, dur + 0.12, 0, 0.33 * vel, 0, t => {
    const env = Math.min(1, t / 0.006) * (0.45 + 0.55 * Math.exp(-t * 3)) * (t > dur ? Math.exp(-(t - dur) / 0.03) : 1);
    return env * Math.tanh(1.3 * (Math.sin(TAU * f * t) + 0.3 * Math.exp(-t * 4) * Math.sin(TAU * 2 * f * t) + 0.1 * Math.sin(TAU * 3 * f * t)));
  });
}

const kicks = [];
function kick(start, vel) {
  kicks.push(start);
  play(drums, start, 0.32, 0, 0.55 * vel, 0, t =>
    Math.min(1, t / 0.001) * Math.exp(-t * 13) * Math.sin(TAU * (47 * t + 2.6 * (1 - Math.exp(-t * 32)))));
}

function snare(start, vel) {
  let lp = 0, hp = 0;
  play(drums, start, 0.28, -0.05, 0.26 * vel, 0.35, t => {
    lp += 0.42 * (noise() - lp); hp += 0.09 * (lp - hp);
    return Math.exp(-t * 20) * (lp - hp) * 1.5 + 0.55 * Math.exp(-t * 30) * Math.sin(TAU * 188 * t);
  });
}

function rim(start, vel) {
  play(drums, start, 0.08, 0.25, 0.13 * vel, 0.5, t =>
    Math.exp(-t * 75) * (Math.sin(TAU * 1650 * t) + 0.6 * Math.sin(TAU * 820 * t)));
}

function hat(start, vel, open = false) {
  let a = 0, b = 0;
  play(drums, start, open ? 0.3 : 0.07, 0.22, 0.085 * vel, 0.08, t => {
    const x = noise(); a += 0.62 * (x - a); const h = x - a; b += 0.75 * (h - b);
    return Math.exp(-t * (open ? 13 : 62)) * b;
  });
}

function shaker(start, vel) {
  let a = 0;
  play(drums, start, 0.09, -0.35, 0.045 * vel, 0.1, t => {
    const x = noise(); a += 0.45 * (x - a);
    return Math.min(1, t / 0.018) * Math.exp(-t * 38) * (x - a);
  });
}

// ---- Beste (Fa majör) ----
// Ölçü: [[vuruş, süre, bas, [akor sesleri]], ...]
const A = [
  [[0, 4, 41, [57, 60, 64, 67]]],                                  // Fmaj9
  [[0, 2, 40, [58, 62, 64, 67]], [2, 2, 45, [55, 58, 61, 65]]],    // Em7b5  A7b9b13
  [[0, 4, 38, [57, 60, 64, 65]]],                                  // Dm9
  [[0, 2, 36, [58, 62, 63, 67]], [2, 2, 41, [57, 62, 63, 67]]],    // Cm9  F13
  [[0, 4, 46, [57, 60, 62, 65]]],                                  // Bbmaj9
  [[0, 4, 45, [55, 60, 64, 67]]],                                  // Am7
  [[0, 4, 43, [57, 58, 62, 65]]],                                  // Gm9
  [[0, 4, 36, [58, 62, 64, 69]]],                                  // C13
];
const B = [
  [[0, 4, 46, [57, 60, 62, 65]]],                                  // Bbmaj9
  [[0, 4, 36, [58, 62, 64, 67]]],                                  // C9
  [[0, 4, 45, [55, 59, 60, 64]]],                                  // Am9
  [[0, 4, 38, [57, 60, 64, 65]]],                                  // Dm9
  [[0, 4, 43, [57, 58, 62, 65]]],                                  // Gm9
  [[0, 2, 36, [58, 60, 65, 67]], [2, 2, 36, [58, 62, 64, 69]]],    // C7sus  C13
  [[0, 4, 41, [57, 60, 64, 67]]],                                  // Fmaj9
  [[0, 2, 38, [57, 60, 65, 67]], [2, 2, 36, [58, 62, 64, 69]]],    // Dm11  C13
];
const C = [
  [[0, 4, 37, [56, 60, 63, 65]]],                                  // Dbmaj9
  [[0, 4, 39, [55, 58, 62, 65]]],                                  // Ebmaj9
  [[0, 4, 41, [57, 60, 64, 67]]],                                  // Fmaj9
  [[0, 4, 41, [57, 60, 62, 67]]],                                  // F6/9
  [[0, 4, 37, [56, 60, 63, 65]]],                                  // Dbmaj9
  [[0, 4, 39, [55, 58, 62, 65]]],                                  // Ebmaj9
  [[0, 4, 36, [58, 60, 65, 67]]],                                  // C7sus
  [[0, 4, 36, [58, 62, 64, 69]]],                                  // C13
];

// Ölçü başına [vuruş, süre, nota]
const melodyA = [
  [[0, .5, 69], [.5, .5, 72], [1, 1.5, 76], [2.5, .5, 74], [3, 1, 72]],
  [[.5, .5, 67], [1, .5, 70], [1.5, .5, 74], [2, 1.25, 73], [3.5, .5, 76]],
  [[0, 1.5, 77], [1.5, .5, 76], [2, 1, 72], [3, 1, 69]],
  [[.5, .5, 70], [1, .5, 72], [1.5, .5, 75], [2, 1, 74], [3, .5, 72], [3.5, .5, 69]],
  [[0, 1.5, 74], [1.5, .5, 77], [2, 1.5, 81], [3.5, .5, 79]],
  [[0, 1.75, 76], [2, .5, 72], [2.5, .5, 74], [3, 1, 76]],
  [[0, .5, 74], [.5, .5, 70], [1, 1, 69], [2, .5, 70], [2.5, .5, 74], [3, 1, 77]],
  [[0, 2, 76], [2.5, .5, 74], [3, .5, 72], [3.5, .5, 67]],
];
const melodyA2 = melodyA.map(b => b.slice());
melodyA2[3] = [[.5, .5, 70], [1, .5, 72], [1.5, .5, 75], [2, .75, 79], [2.75, .25, 77], [3, 1, 74]];
melodyA2[7] = [[0, 1, 76], [1.5, .5, 74], [2, .5, 76], [2.5, .5, 79], [3, 1, 81]];
const melodyB = [
  [[0, .75, 77], [.75, .75, 74], [1.5, .5, 77], [2, 2, 81]],
  [[0, .75, 79], [.75, .75, 76], [1.5, .5, 79], [2, 1, 82], [3, .5, 81], [3.5, .5, 79]],
  [[0, 1.5, 76], [1.5, .5, 79], [2, 1.75, 84]],
  [[0, 2, 81], [2, 1, 77], [3, .5, 76], [3.5, .5, 74]],
  [[0, .75, 70], [.75, .75, 74], [1.5, .5, 77], [2, 1, 81], [3, 1, 79]],
  [[0, 1.5, 77], [1.5, .5, 74], [2, 1, 76], [3, 1, 79]],
  [[0, 1.5, 81], [1.5, .5, 72], [2, 2, 69]],
  [],
];
const melodyC = [[[0, 3, 72]], [[0, 2, 70], [2, 2, 74]], [[0, 3.5, 76]], [], [[0, 3, 77]], [[0, 2, 79], [2, 2, 74]], [[0, 3.5, 72]], []];

const sections = [
  { chords: A, drums: 1 },                                                 // sakin açılış
  { chords: A, drums: 2, melody: melodyA, pad: 0.6 },
  { chords: B, drums: 3, melody: melodyB, pad: 1, arp: 0.6 },
  { chords: C, drums: 0, melody: melodyC, pad: 1.4, arp: 1 },              // nefes
  { chords: A, drums: 3, melody: melodyA2, pad: 0.8, arp: 0.5 },
  { chords: B, drums: 2, melody: melodyB, pad: 1, arp: 0.7, outro: true }, // açılışa geri iner
];

const secs = beats => beats * 60 / BPM;
const comp = [[[0, 1.4, 1], [1.75, .6, .6], [2.5, 1.3, .8]], [[0, 1.2, 1], [1.5, .8, .65], [2.75, 1, .7]]];

sections.forEach((sec, si) => {
  for (let b = 0; b < 8; b++) {
    const bar = si * 8 + b, chords = sec.chords[b];
    const chordAt = beat => chords.reduce((found, c) => (c[0] <= beat + 0.01 ? c : found), chords[0]);
    const fade = sec.outro && b >= 6 ? 0.7 : 1;

    // Elektrikli piyano
    const pattern = sec.drums === 0 ? [[0, 3.8, .85]] : chords.length > 1 ? [[0, 1.4, 1], [1.5, .4, .5], [2, 1.5, .9]] : comp[b % 2];
    for (const [beat, dur, vel] of pattern)
      chordAt(beat)[3].forEach((m, i) =>
        rhodes(at(bar, beat, 0.002) + i * 190, m, secs(dur), vel * (0.85 + rnd() * 0.15) * fade, -0.3 + i * 0.12));

    // Yaylı zemin
    if (sec.pad) for (const [beat, dur, , notes] of chords)
      notes.forEach((m, i) => padNote(at(bar, beat, 0), m, secs(dur) - 0.1, sec.pad, i % 2 ? 0.7 : -0.7));

    // Bas
    for (const [beat, dur, root] of chords) {
      if (sec.drums === 0) { bassNote(at(bar, beat), root, secs(dur * 0.9), 0.75); continue; }
      bassNote(at(bar, beat), root, secs(1.2), 1);
      if (dur === 4) {
        bassNote(at(bar, 1.75), root, secs(.4), .65);
        bassNote(at(bar, 2.5), root + 7 > 50 ? root - 5 : root + 7, secs(.8), .8);
        if (b % 2) bassNote(at(bar, 3.5), root + 12 > 53 ? root : root + 12, secs(.35), .6);
      } else bassNote(at(bar, beat + 1.5), root, secs(.35), .6);
    }

    // Melodi
    if (sec.melody) for (const [beat, dur, m] of sec.melody[b])
      vibes(at(bar, beat), m, secs(dur), (0.72 + 0.2 * (beat % 1 === 0) + rnd() * 0.1) * (sec.drums ? 1 : 0.75) * fade);

    // Arpej: akor seslerinin bir oktav üstü
    if (sec.arp) for (let s = 0; s < 8; s++) {
      const notes = chordAt(s / 2)[3];
      pluck(at(bar, s / 2 + (s % 2 ? 0 : 0.25)), notes[[0, 2, 1, 3, 2, 0, 3, 1][s]] + 12, sec.arp * (0.7 + rnd() * 0.3) * fade, s % 2 ? 0.6 : -0.6);
    }

    // Davul: 0 yok, 1 hafif, 2 temel, 3 dolu
    const d = sec.drums;
    if (d >= 1) {
      kick(at(bar, 0, 0), 0.95);
      kick(at(bar, 2.5, 0.002), 0.8);
      if (d >= 2 && b % 2) kick(at(bar, 1.75, 0.002), 0.55);
      for (const beat of [1, 3]) d === 1 ? rim(at(bar, beat), 1) : snare(at(bar, beat, 0.002) + 250, 0.9);
      for (let s = 0; s < 8; s++) hat(at(bar, s / 2), (s % 2 ? 0.6 : 0.95) * (0.8 + rnd() * 0.2) * (d === 1 ? 0.7 : 1), d === 3 && s === 7 && b % 4 === 3);
      if (d === 3) for (let s = 0; s < 16; s++) shaker(at(bar, s / 4), s % 4 === 2 ? 1 : 0.55);
      if (d >= 2 && b === 7) { snare(at(bar, 3.5), 0.4); snare(at(bar, 3.75), 0.55); }
    } else {
      for (let s = 0; s < 8; s++) shaker(at(bar, s / 2), s % 2 ? 0.8 : 0.4);
      if (b === 7) for (let s = 0; s < 4; s++) snare(at(bar, 3 + s / 4), 0.2 + s * 0.13);
    }
  }
});

// ---- Efektler ----
// Her efekt parçayı iki kez dolaşır ve ikincisini yazar: yankı da döngüye sarılır.
function circular(input, process) {
  const out = new Float32Array(N);
  for (let i = 0; i < N * 2; i++) { const y = process(input[i % N], i); if (i >= N) out[i - N] = y; }
  return out;
}
const lowpass = cutoff => { const a = 1 - Math.exp(-TAU * cutoff / SR); let y = 0, z = 0; return x => { y += a * (x - y); z += a * (y - z); return z; }; };
const highpass = cutoff => { const a = 1 - Math.exp(-TAU * cutoff / SR); let y = 0; return x => { y += a * (x - y); return x - y; }; };

function reverb(input, spread) {
  const combs = [1557, 1617, 1491, 1422, 1277, 1356].map(d => ({ b: new Float32Array(d + spread), i: 0, lp: 0 }));
  const passes = [225, 556, 441].map(d => ({ b: new Float32Array(d + spread), i: 0 }));
  const pre = highpass(220);
  return circular(input, x => {
    x = pre(x);
    let s = 0;
    for (const c of combs) {
      const y = c.b[c.i]; c.lp += 0.62 * (y - c.lp);
      c.b[c.i] = x + c.lp * 0.83; c.i = (c.i + 1) % c.b.length; s += y;
    }
    for (const p of passes) { const y = p.b[p.i], v = s + y * 0.5; p.b[p.i] = v; p.i = (p.i + 1) % p.b.length; s = y - v * 0.5; }
    return s * 0.14;
  });
}
function echo(input) { // noktalı sekizlik
  const b = new Float32Array(Math.round(BEAT * 0.75)); let i = 0; const lp = lowpass(2600);
  return circular(input, x => { const y = b[i]; b[i] = x + lp(y) * 0.32; i = (i + 1) % b.length; return y; });
}

// Kick vurduğunda zemin hafifçe çekilir
const duck = new Float32Array(N).fill(1);
for (const k of kicks) for (let i = 0; i < SR * 0.25; i++) {
  const j = (((k + i) % N) + N) % N;
  duck[j] = Math.min(duck[j], 1 - 0.28 * Math.min(1, i / 200) * Math.exp(-i / SR * 14));
}

const channels = ['l', 'r'].map((ch, ci) => {
  const verb = reverb(send[ch], ci * 23), delayed = echo(lead[ch === 'l' ? 'r' : 'l']);
  const k = circular(keys[ch], lowpass(3200)), p = circular(pad[ch], lowpass(1500));
  const mix = new Float32Array(N);
  for (let i = 0; i < N; i++) {
    // Tremolo parça boyunca tam sayıda döner, sonda sıçramaz
    const trem = 1 + 0.12 * Math.sin(TAU * 480 * i / N + ci * Math.PI);
    mix[i] = (k[i] * trem + p[i] + bass[ch][i] * 0.9) * duck[i] + lead[ch][i] * 0.9 + delayed[i] * 0.2 + drums[ch][i] * 0.85 + verb[i];
  }
  const hp = circular(mix, highpass(28));
  return circular(hp, lowpass(13000));
});

let peak = 0;
for (const c of channels) for (const v of c) peak = Math.max(peak, Math.abs(v));
const drive = 1.0 / peak;
let after = 0;
for (const c of channels) for (let i = 0; i < N; i++) { c[i] = Math.tanh(c[i] * drive); after = Math.max(after, Math.abs(c[i])); }

const wav = Buffer.alloc(44 + N * 4);
wav.write('RIFF', 0); wav.writeUInt32LE(36 + N * 4, 4); wav.write('WAVEfmt ', 8);
wav.writeUInt32LE(16, 16); wav.writeUInt16LE(1, 20); wav.writeUInt16LE(2, 22);
wav.writeUInt32LE(SR, 24); wav.writeUInt32LE(SR * 4, 28); wav.writeUInt16LE(4, 32); wav.writeUInt16LE(16, 34);
wav.write('data', 36); wav.writeUInt32LE(N * 4, 40);
for (let i = 0; i < N; i++) for (let c = 0; c < 2; c++)
  wav.writeInt16LE(Math.round(channels[c][i] / after * 0.84 * 32767), 44 + i * 4 + c * 2);
fs.writeFileSync(process.argv[2], wav);

// Kontrol: son örnekten ilk örneğe sıçrama, komşu örnekler arası olağan farkla kıyaslanır
const step = (c, i) => Math.abs(c[(i + 1) % N] - c[i]);
for (const c of channels) {
  let sum = 0; for (let i = 0; i < N; i++) sum += step(c, i);
  console.log('seam', step(c, N - 1).toFixed(5), 'mean step', (sum / N).toFixed(5));
}
const names = { keys, pad, lead, bass, drums, send };
for (const n in names) { let s = 0; for (const v of names[n].l) s += v * v; console.log(n, 'rms dB', (10 * Math.log10(s / N)).toFixed(1)); }
console.log('raw peak', peak.toFixed(2), 'seconds', N / SR);
