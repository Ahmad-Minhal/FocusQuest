// Real-time SignalR client for Focus Quest (/hubs/focus).
// Live-updates Exam Boss HP bars, weekly leaderboard notifications, badge toasts & mentor broadcasts.
(function () {
    if (typeof signalR === "undefined") return;

    const toastContainer = document.getElementById("fqToastContainer");
    const statusText = document.getElementById("fqSignalRStatus");

    function showMoltenToast(title, message, variant) {
        if (!toastContainer || typeof bootstrap === "undefined") return;

        const accent = variant === "success"
            ? "#10b981"
            : variant === "gold"
                ? "#fbbf24"
                : "#f97316";

        const toastEl = document.createElement("div");
        toastEl.className = "toast border-0 text-white shadow-lg";
        toastEl.setAttribute("role", "alert");
        toastEl.style.background = "rgba(19, 21, 30, 0.96)";
        toastEl.style.borderLeft = `4px solid ${accent}`;
        toastEl.style.borderRadius = "0.95rem";
        toastEl.style.backdropFilter = "blur(16px)";

        toastEl.innerHTML = `
            <div class="d-flex align-items-start p-3 gap-2">
                <i class="bi bi-fire mt-1" style="color:${accent};"></i>
                <div class="flex-grow-1">
                    <div class="fw-bold small"></div>
                    <div class="small text-muted"></div>
                </div>
                <button type="button" class="btn-close btn-close-white ms-2" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        `;
        toastEl.querySelector(".fw-bold").textContent = title;
        toastEl.querySelector(".text-muted").textContent = message;

        toastContainer.appendChild(toastEl);
        const toast = new bootstrap.Toast(toastEl, { delay: 5500 });
        toast.show();
        toastEl.addEventListener("hidden.bs.toast", () => toastEl.remove());
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/focus")
        .withAutomaticReconnect()
        .build();

    connection.on("BossHpUpdated", (data) => {
        const cards = document.querySelectorAll(`[data-boss-id="${data.examId}"]`);
        cards.forEach((card) => {
            const bar = card.querySelector(".boss-hp-bar");
            const label = card.querySelector(".boss-hp-label");
            const readiness = card.querySelector(".boss-readiness");

            if (bar) {
                const mode = bar.dataset.barMode || "readiness";
                const pct = mode === "hp"
                    ? (data.isDefeated ? 0 : data.remainingHealth)
                    : (data.isDefeated ? 100 : data.readinessPercentage);
                bar.style.width = `${pct}%`;
                if (data.isDefeated) {
                    bar.classList.add("fq-track-fill-emerald", "fq-boss-bar-defeated");
                }
            }
            if (label) {
                label.textContent = data.isDefeated ? "SLAIN" : `${data.remainingHealth} / 100 HP`;
                if (data.isDefeated) {
                    label.classList.remove("bg-danger");
                    label.classList.add("bg-success");
                }
            }
            if (readiness) {
                readiness.textContent = `${data.readinessPercentage}%`;
            }

            const dragonStage = card.querySelector(".fq-boss-dragon-stage");
            if (dragonStage) {
                dragonStage.classList.remove("fq-dragon-hit");
                void dragonStage.offsetWidth;
                dragonStage.classList.add("fq-dragon-hit");
                setTimeout(() => dragonStage.classList.remove("fq-dragon-hit"), 950);
            }
            if (window.FocusQuestSound) {
                if (data.isDefeated) window.FocusQuestSound.playBossDefeat();
                else window.FocusQuestSound.playBossHit("Practice");
            }

            card.classList.add("fq-boss-hit-flash");
            setTimeout(() => card.classList.remove("fq-boss-hit-flash"), 900);
        });

        showMoltenToast(
            data.isDefeated ? "Exam Boss Defeated!" : "Exam Boss Damaged!",
            data.isDefeated
                ? `${data.examTitle} reached 0 HP — 100% Exam Readiness achieved!`
                : `${data.examTitle}: ${data.remainingHealth} HP remaining (${data.readinessPercentage}% ready).`,
            data.isDefeated ? "success" : "ember"
        );
    });

    connection.on("ReceiveToast", (data) => {
        showMoltenToast(data.title || "Focus Quest Update", data.message || "", data.variant || "ember");
    });

    connection.on("ClassAnnouncement", (data) => {
        showMoltenToast(
            `Mentor ${data.mentorName}: ${data.title}`,
            data.message,
            "gold"
        );
    });

    connection.on("LeaderboardUpdated", (data) => {
        const banner = document.getElementById("fqLiveLeaderboardPulse");
        if (banner) {
            banner.textContent = `Live: ${data.studentName} just earned +${data.xpGained} XP`;
            banner.classList.remove("d-none");
        }
    });

    connection.onreconnecting(() => {
        if (statusText) statusText.textContent = "Reconnecting Hub...";
    });

    connection.onreconnected(() => {
        if (statusText) statusText.textContent = "SignalR Live";
    });

    connection.start()
        .then(() => {
            if (statusText) statusText.textContent = "SignalR Live";
        })
        .catch(() => {
            if (statusText) statusText.textContent = "Molten Arena Live";
        });
})();
