// Focus Quest Procedural Web Audio Sound Engine
// Synthesizes 5 selectable Pomodoro completion alarms + 80% threshold chime + Exam Boss combat SFX.
// Zero external audio files required — works 100% offline in all modern browsers.
(function (global) {
    "use strict";

    const STORAGE_ALARM_KEY = "fq_alarm_sound_v1";
    const STORAGE_VOLUME_KEY = "fq_alarm_volume_v1";
    const STORAGE_MUTE_KEY = "fq_alarm_muted_v1";

    const ALARM_PRESETS = [
        { id: "dragon-horn", name: "Dragon War Horn", icon: "bi-fire", desc: "Deep resonant brass war horn" },
        { id: "crystal-bell", name: "Arcane Crystal Bell", icon: "bi-bell-fill", desc: "Bright shimmering chime arpeggio" },
        { id: "digital-beep", name: "Classic Pomodoro", icon: "bi-alarm-fill", desc: "Crisp triple-pulse digital alarm" },
        { id: "victory-fanfare", name: "Victory Fanfare", icon: "bi-trophy-fill", desc: "Triumphant RPG brass fanfare" },
        { id: "zen-gong", name: "Zen Temple Gong", icon: "bi-bullseye", desc: "Warm deep harmonic temple gong" }
    ];

    let audioCtx = null;
    let loopTimerId = null;
    let loopCount = 0;

    function getContext() {
        const AudioCtx = global.AudioContext || global.webkitAudioContext;
        if (!AudioCtx) return null;
        if (!audioCtx) {
            audioCtx = new AudioCtx();
        }
        if (audioCtx.state === "suspended") {
            audioCtx.resume().catch(() => {});
        }
        return audioCtx;
    }

    function unlockAudio() {
        const ctx = getContext();
        if (ctx && ctx.state === "suspended") {
            ctx.resume().catch(() => {});
        }
    }

    // Unlock Web Audio automatically on first user gesture anywhere in the app.
    ["pointerdown", "keydown", "click"].forEach((evt) => {
        document.addEventListener(evt, unlockAudio, { passive: true, once: false });
    });

    function getSelectedAlarm() {
        try {
            const saved = localStorage.getItem(STORAGE_ALARM_KEY);
            if (saved && ALARM_PRESETS.some((p) => p.id === saved)) return saved;
        } catch (_) {}
        return "dragon-horn";
    }

    function setSelectedAlarm(id) {
        if (!ALARM_PRESETS.some((p) => p.id === id)) return;
        try { localStorage.setItem(STORAGE_ALARM_KEY, id); } catch (_) {}
    }

    function getVolume() {
        try {
            const v = parseFloat(localStorage.getItem(STORAGE_VOLUME_KEY));
            if (!Number.isNaN(v)) return Math.max(0.05, Math.min(1, v));
        } catch (_) {}
        return 0.75;
    }

    function setVolume(vol) {
        const clamped = Math.max(0.05, Math.min(1, Number(vol) || 0.75));
        try { localStorage.setItem(STORAGE_VOLUME_KEY, String(clamped)); } catch (_) {}
    }

    function isMuted() {
        try { return localStorage.getItem(STORAGE_MUTE_KEY) === "true"; } catch (_) { return false; }
    }

    function setMuted(muted) {
        try { localStorage.setItem(STORAGE_MUTE_KEY, muted ? "true" : "false"); } catch (_) {}
        if (muted) stopAlarmLoop();
    }

    function playTone(ctx, master, freq, startOffset, duration, type, peakGain, endFreq) {
        const now = ctx.currentTime + startOffset;
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.type = type || "sine";
        osc.frequency.setValueAtTime(freq, now);
        if (endFreq && endFreq !== freq) {
            osc.frequency.exponentialRampToValueAtTime(Math.max(20, endFreq), now + duration);
        }

        gain.gain.setValueAtTime(0.0001, now);
        gain.gain.linearRampToValueAtTime(peakGain, now + Math.min(0.03, duration * 0.2));
        gain.gain.exponentialRampToValueAtTime(0.0001, now + duration);

        osc.connect(gain);
        gain.connect(master);
        osc.start(now);
        osc.stop(now + duration + 0.03);
    }

    function playFilteredBrass(ctx, master, freq, startOffset, duration, peakGain) {
        const now = ctx.currentTime + startOffset;
        const osc1 = ctx.createOscillator();
        const osc2 = ctx.createOscillator();
        const filter = ctx.createBiquadFilter();
        const gain = ctx.createGain();

        osc1.type = "sawtooth";
        osc2.type = "triangle";
        osc1.frequency.setValueAtTime(freq, now);
        osc2.frequency.setValueAtTime(freq * 1.004, now);

        filter.type = "lowpass";
        filter.frequency.setValueAtTime(freq * 2.2, now);
        filter.frequency.linearRampToValueAtTime(freq * 5.2, now + duration * 0.35);
        filter.frequency.exponentialRampToValueAtTime(freq * 1.8, now + duration);

        gain.gain.setValueAtTime(0.0001, now);
        gain.gain.linearRampToValueAtTime(peakGain, now + 0.08);
        gain.gain.setValueAtTime(peakGain * 0.85, now + duration * 0.65);
        gain.gain.exponentialRampToValueAtTime(0.0001, now + duration);

        osc1.connect(filter);
        osc2.connect(filter);
        filter.connect(gain);
        gain.connect(master);

        osc1.start(now);
        osc2.start(now);
        osc1.stop(now + duration + 0.05);
        osc2.stop(now + duration + 0.05);
    }

    function createMaster(ctx, volumeOverride) {
        const master = ctx.createGain();
        const vol = typeof volumeOverride === "number" ? volumeOverride : getVolume();
        master.gain.setValueAtTime(Math.max(0.05, Math.min(1, vol)) * 0.65, ctx.currentTime);
        master.connect(ctx.destination);
        return master;
    }

    function playAlarm(presetId, forcePlay) {
        if (!forcePlay && isMuted()) return;
        const ctx = getContext();
        if (!ctx) return;

        const id = presetId || getSelectedAlarm();
        const master = createMaster(ctx);

        switch (id) {
            case "dragon-horn":
                // Epic dual-note volcanic war horn (D3 -> A3 -> D4)
                playFilteredBrass(ctx, master, 146.83, 0.00, 0.75, 0.42);
                playFilteredBrass(ctx, master, 220.00, 0.02, 0.72, 0.25);
                playFilteredBrass(ctx, master, 220.00, 0.78, 0.45, 0.36);
                playFilteredBrass(ctx, master, 293.66, 1.24, 0.95, 0.46);
                playFilteredBrass(ctx, master, 146.83, 1.24, 0.95, 0.28);
                break;

            case "crystal-bell": {
                // Shimmering pentatonic crystal bells
                const notes = [523.25, 659.25, 783.99, 1046.5, 1318.51];
                notes.forEach((f, idx) => {
                    playTone(ctx, master, f, idx * 0.14, 0.85, "sine", 0.36);
                    playTone(ctx, master, f * 2, idx * 0.14, 0.42, "triangle", 0.14);
                });
                break;
            }

            case "digital-beep":
                // Crisp classic triple-pulse Pomodoro alarm (2 sets)
                [0.0, 0.18, 0.36, 0.88, 1.06, 1.24].forEach((offset) => {
                    playTone(ctx, master, 987.77, offset, 0.11, "square", 0.24);
                    playTone(ctx, master, 1480.0, offset, 0.11, "sine", 0.16);
                });
                break;

            case "victory-fanfare":
                // Triumphant ascending RPG fanfare (C4-E4-G4-C5 chord)
                playFilteredBrass(ctx, master, 261.63, 0.00, 0.22, 0.34);
                playFilteredBrass(ctx, master, 329.63, 0.20, 0.22, 0.34);
                playFilteredBrass(ctx, master, 392.00, 0.40, 0.26, 0.38);
                playFilteredBrass(ctx, master, 523.25, 0.68, 0.95, 0.46);
                playFilteredBrass(ctx, master, 392.00, 0.68, 0.95, 0.24);
                playFilteredBrass(ctx, master, 261.63, 0.68, 0.95, 0.22);
                break;

            case "zen-gong":
                // Warm meditative temple gong with rich overtones
                playTone(ctx, master, 110.0, 0.00, 2.2, "sine", 0.50, 107.0);
                playTone(ctx, master, 220.0, 0.00, 1.8, "triangle", 0.22, 218.0);
                playTone(ctx, master, 330.0, 0.01, 1.4, "sine", 0.15);
                playTone(ctx, master, 554.37, 0.02, 0.9, "sine", 0.10);
                break;

            default:
                playTone(ctx, master, 880, 0, 0.4, "sine", 0.35);
                break;
        }
    }

    function startAlarmLoop(presetId, onStopCallback) {
        stopAlarmLoop();
        if (isMuted()) return false;

        loopCount = 0;
        const maxRings = 4;

        function ringOnce() {
            loopCount++;
            playAlarm(presetId, false);
            if (loopCount >= maxRings) {
                stopAlarmLoop();
                if (typeof onStopCallback === "function") onStopCallback();
            }
        }

        ringOnce();
        loopTimerId = global.setInterval(ringOnce, 2900);
        return true;
    }

    function stopAlarmLoop() {
        if (loopTimerId !== null) {
            global.clearInterval(loopTimerId);
            loopTimerId = null;
        }
    }

    function playThresholdChime() {
        if (isMuted()) return;
        const ctx = getContext();
        if (!ctx) return;
        const master = createMaster(ctx);
        playTone(ctx, master, 587.33, 0.00, 0.32, "sine", 0.28);
        playTone(ctx, master, 880.00, 0.16, 0.55, "sine", 0.32);
    }

    function playBossHit(questType) {
        if (isMuted()) return;
        const ctx = getContext();
        if (!ctx) return;
        const master = createMaster(ctx);

        const heavy = questType === "Practice";
        const baseFreq = heavy ? 130 : questType === "Revision" ? 165 : 210;

        // Sword slash sweep + impact rumble
        playTone(ctx, master, heavy ? 620 : 520, 0.00, 0.16, "sawtooth", 0.28, 120);
        playTone(ctx, master, baseFreq, 0.05, 0.34, "triangle", 0.48, 42);
        playTone(ctx, master, heavy ? 880 : 740, 0.10, 0.22, "sine", 0.20, 320);
    }

    function playBossSpawn() {
        if (isMuted()) return;
        const ctx = getContext();
        if (!ctx) return;
        const master = createMaster(ctx);

        playFilteredBrass(ctx, master, 98.0, 0.00, 0.85, 0.42);
        playFilteredBrass(ctx, master, 146.83, 0.18, 0.90, 0.34);
    }

    function playBossDefeat() {
        if (isMuted()) return;
        const ctx = getContext();
        if (!ctx) return;
        const master = createMaster(ctx);

        playFilteredBrass(ctx, master, 293.66, 0.00, 0.22, 0.36);
        playFilteredBrass(ctx, master, 369.99, 0.18, 0.22, 0.36);
        playFilteredBrass(ctx, master, 440.00, 0.36, 0.25, 0.40);
        playFilteredBrass(ctx, master, 587.33, 0.62, 1.25, 0.50);
        playFilteredBrass(ctx, master, 440.00, 0.62, 1.25, 0.28);
        playFilteredBrass(ctx, master, 293.66, 0.62, 1.25, 0.25);
        playTone(ctx, master, 1174.66, 0.65, 0.9, "sine", 0.22);
    }

    function playMentorMessageSound() {
        if (isMuted()) return false;
        const ctx = getContext();
        if (!ctx) return false;
        const master = createMaster(ctx);

        // Bright three-note rising notification chime (E5 -> A5 -> C#6)
        playTone(ctx, master, 659.25, 0.00, 0.28, "sine", 0.34);
        playTone(ctx, master, 880.00, 0.14, 0.32, "sine", 0.38);
        playTone(ctx, master, 1108.73, 0.28, 0.65, "triangle", 0.34);
        playTone(ctx, master, 1318.51, 0.28, 0.55, "sine", 0.18);
        return ctx.state === "running";
    }

    function playNewChallengeSound() {
        if (isMuted()) return false;
        const ctx = getContext();
        if (!ctx) return false;
        const master = createMaster(ctx);

        // Heroic quest-challenge summon fanfare (D4 -> F#4 -> A4 -> D5)
        playFilteredBrass(ctx, master, 293.66, 0.00, 0.18, 0.34);
        playFilteredBrass(ctx, master, 369.99, 0.15, 0.18, 0.34);
        playFilteredBrass(ctx, master, 440.00, 0.30, 0.22, 0.38);
        playFilteredBrass(ctx, master, 587.33, 0.50, 0.85, 0.44);
        playTone(ctx, master, 1174.66, 0.52, 0.70, "sine", 0.24);
        return ctx.state === "running";
    }

    // Attempts immediate playback; if browser autoplay policy holds AudioContext suspended on fresh page load,
    // automatically plays on the very first user gesture so sound is never silently lost.
    function playWhenReady(playFn) {
        if (isMuted() || typeof playFn !== "function") return;
        const ctx = getContext();
        if (!ctx) return;

        if (ctx.state === "running") {
            playFn();
            return;
        }

        ctx.resume().then(() => {
            if (ctx.state === "running") {
                playFn();
            }
        }).catch(() => {});

        let fired = false;
        function fallback() {
            if (fired) return;
            fired = true;
            ["pointerdown", "keydown", "click"].forEach((e) => document.removeEventListener(e, fallback));
            const c = getContext();
            if (c) {
                c.resume().then(() => playFn()).catch(() => {});
            }
        }

        if (ctx.state !== "running") {
            ["pointerdown", "keydown", "click"].forEach((e) => document.addEventListener(e, fallback, { passive: true }));
        }
    }

    global.FocusQuestSound = {
        presets: ALARM_PRESETS,
        unlockAudio,
        getSelectedAlarm,
        setSelectedAlarm,
        getVolume,
        setVolume,
        isMuted,
        setMuted,
        playAlarm,
        startAlarmLoop,
        stopAlarmLoop,
        playThresholdChime,
        playBossHit,
        playBossSpawn,
        playBossDefeat,
        playMentorMessageSound,
        playNewChallengeSound,
        playWhenReady
    };
})(window);
