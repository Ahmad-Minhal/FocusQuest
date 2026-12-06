// Focus Quest Full-Dark Molten Motion Engine
// 60fps rising volcanic embers + subtle mouse sparks, 3D cursor spotlight & tilt,
// animated KPI count-ups, shimmer progress reveals, mobile drawer & password meter.
document.addEventListener("DOMContentLoaded", () => {
    const prefersReducedMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    // Clear any legacy light-theme preference so the app stays 100% pure Molten Dragon Dark
    try { localStorage.removeItem("fq-theme"); } catch (e) { }

    // 1. Mobile Sidebar Drawer
    const sidebar = document.getElementById("fqSidebar");
    const openBtn = document.getElementById("fqSidebarOpen");
    const closeBtn = document.getElementById("fqSidebarClose");
    const backdrop = document.getElementById("fqSidebarBackdrop");

    function setSidebarOpen(open) {
        if (!sidebar) return;
        sidebar.classList.toggle("open", open);
        if (backdrop) backdrop.classList.toggle("show", open);
        document.body.style.overflow = open ? "hidden" : "";
    }

    if (openBtn) openBtn.addEventListener("click", () => setSidebarOpen(true));
    if (closeBtn) closeBtn.addEventListener("click", () => setSidebarOpen(false));
    if (backdrop) backdrop.addEventListener("click", () => setSidebarOpen(false));

    // 2. 60fps Volcanic Ember & Subtle Mouse Spark Engine
    const emberCanvas = document.getElementById("fqEmberCanvas");
    if (emberCanvas && !prefersReducedMotion) {
        const ctx = emberCanvas.getContext("2d");
        let w = (emberCanvas.width = window.innerWidth);
        let h = (emberCanvas.height = window.innerHeight);

        window.addEventListener("resize", () => {
            w = emberCanvas.width = window.innerWidth;
            h = emberCanvas.height = window.innerHeight;
        });

        const colors = ["#fbbf24", "#f97316", "#ea580c", "#ef4444", "#fde68a"];
        const embers = Array.from({ length: 56 }, () => ({
            x: Math.random() * w,
            y: Math.random() * h,
            r: 0.9 + Math.random() * 2.4,
            vy: 0.32 + Math.random() * 0.72,
            vx: (Math.random() - 0.5) * 0.4,
            alpha: 0.22 + Math.random() * 0.58,
            phase: Math.random() * Math.PI * 2,
            color: colors[Math.floor(Math.random() * colors.length)]
        }));

        const sparks = [];
        let lastSpark = 0;
        window.addEventListener("mousemove", (e) => {
            const now = performance.now();
            if (now - lastSpark < 38 || sparks.length > 36) return;
            lastSpark = now;
            sparks.push({
                x: e.clientX + (Math.random() - 0.5) * 8,
                y: e.clientY + (Math.random() - 0.5) * 8,
                vx: (Math.random() - 0.5) * 1.1,
                vy: -0.6 - Math.random() * 1.1,
                r: 1.2 + Math.random() * 1.8,
                life: 1.0,
                color: colors[Math.floor(Math.random() * colors.length)]
            });
        }, { passive: true });

        function tickCanvas() {
            ctx.clearRect(0, 0, w, h);

            for (const e of embers) {
                e.y -= e.vy;
                e.phase += 0.022;
                e.x += e.vx + Math.sin(e.phase) * 0.28;
                if (e.y < -12) {
                    e.y = h + 12;
                    e.x = Math.random() * w;
                }
                if (e.x < -12) e.x = w + 12;
                if (e.x > w + 12) e.x = -12;

                const flicker = e.alpha * (0.62 + 0.38 * Math.sin(e.phase * 2.4));
                ctx.save();
                ctx.globalAlpha = flicker;
                ctx.fillStyle = e.color;
                ctx.shadowBlur = 12;
                ctx.shadowColor = e.color;
                ctx.beginPath();
                ctx.arc(e.x, e.y, e.r, 0, Math.PI * 2);
                ctx.fill();
                ctx.restore();
            }

            for (let i = sparks.length - 1; i >= 0; i--) {
                const s = sparks[i];
                s.x += s.vx;
                s.y += s.vy;
                s.life -= 0.032;
                if (s.life <= 0) {
                    sparks.splice(i, 1);
                    continue;
                }
                ctx.save();
                ctx.globalAlpha = s.life * 0.7;
                ctx.fillStyle = s.color;
                ctx.shadowBlur = 10;
                ctx.shadowColor = s.color;
                ctx.beginPath();
                ctx.arc(s.x, s.y, s.r * s.life, 0, Math.PI * 2);
                ctx.fill();
                ctx.restore();
            }

            requestAnimationFrame(tickCanvas);
        }
        requestAnimationFrame(tickCanvas);
    }

    // 3. Interactive Cursor Spotlight Glow + Gentle 3D Tilt on Cards
    if (!prefersReducedMotion) {
        document.querySelectorAll(".fq-spotlight, .fq-dragon-kpi, .fq-card, .fq-badge-tile").forEach((card) => {
            card.addEventListener("mousemove", (e) => {
                const rect = card.getBoundingClientRect();
                const x = e.clientX - rect.left;
                const y = e.clientY - rect.top;
                card.style.setProperty("--mx", `${x}px`);
                card.style.setProperty("--my", `${y}px`);

                if (card.classList.contains("fq-dragon-kpi") || card.classList.contains("fq-tilt")) {
                    const rx = ((y / rect.height) - 0.5) * -6;
                    const ry = ((x / rect.width) - 0.5) * 6;
                    card.style.transform = `perspective(900px) rotateX(${rx.toFixed(2)}deg) rotateY(${ry.toFixed(2)}deg) translateY(-5px)`;
                }
            });

            card.addEventListener("mouseleave", () => {
                if (card.classList.contains("fq-dragon-kpi") || card.classList.contains("fq-tilt")) {
                    card.style.transform = "";
                }
            });
        });
    }

    // 4. Smooth Count-Up Animation for KPI & Digital Telemetry Numbers
    document.querySelectorAll("[data-countup]").forEach((el) => {
        const target = parseInt(el.dataset.countup || "0", 10);
        const suffix = el.dataset.suffix || "";
        if (prefersReducedMotion || isNaN(target) || target === 0) {
            el.textContent = `${isNaN(target) ? 0 : target}${suffix}`;
            return;
        }
        const duration = 950;
        const startTime = performance.now();
        function step(now) {
            const p = Math.min(1, (now - startTime) / duration);
            const eased = 1 - Math.pow(1 - p, 3);
            el.textContent = `${Math.round(target * eased)}${suffix}`;
            if (p < 1) requestAnimationFrame(step);
        }
        requestAnimationFrame(step);
    });

    // 5. Animate Progress & Boss HP Bars Smoothly on Load
    requestAnimationFrame(() => {
        setTimeout(() => {
            document.querySelectorAll("[data-target-width]").forEach((bar) => {
                bar.style.width = bar.dataset.targetWidth;
            });
        }, 120);
    });

    // 6. Password Strength Meter (Registration)
    const passwordInput = document.getElementById("fqPasswordInput");
    const meterFill = document.getElementById("fqPasswordMeterFill");
    const hint = document.getElementById("fqPasswordHint");

    if (passwordInput && meterFill && hint) {
        passwordInput.addEventListener("input", () => {
            const val = passwordInput.value || "";
            let score = 0;
            if (val.length >= 8) score++;
            if (/[A-Z]/.test(val)) score++;
            if (/[a-z]/.test(val)) score++;
            if (/[0-9]/.test(val)) score++;

            const widths = ["0%", "25%", "50%", "75%", "100%"];
            const colors = ["#475569", "#f43f5e", "#f97316", "#fbbf24", "#10b981"];
            const labels = [
                "Use 8+ characters with uppercase, lowercase, and a number.",
                "Weak password — add uppercase, lowercase, and numbers.",
                "Fair password — keep strengthening.",
                "Almost strong — make sure all rules are met.",
                "Strong password — ready for battle!"
            ];

            meterFill.style.width = widths[score];
            meterFill.style.backgroundColor = colors[score];
            hint.textContent = labels[score];
        });
    }
});
