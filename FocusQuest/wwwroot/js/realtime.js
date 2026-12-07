// Real-time SignalR client & Persistent Mentor Alert Popup Engine for Focus Quest (/hubs/focus).
// Live-updates Exam Boss HP bars, weekly leaderboard notifications, badge toasts,
// and triggers sound-accompanied popups when Mentors send messages or publish challenges
// (both live via SignalR AND automatically when a Student logs in / opens their account!).
(function () {
    const toastContainer = document.getElementById("fqToastContainer");
    const statusText = document.getElementById("fqSignalRStatus");
    const userRole = (document.body?.dataset?.userRole || "").trim();
    const isStudent = userRole === "Student";

    function escapeHtml(str) {
        const div = document.createElement("div");
        div.textContent = str == null ? "" : String(str);
        return div.innerHTML;
    }

    function formatLocalTime(iso) {
        if (!iso) return "Just now";
        const d = new Date(iso);
        if (Number.isNaN(d.getTime())) return "Just now";
        return d.toLocaleString([], { month: "short", day: "2-digit", hour: "2-digit", minute: "2-digit" });
    }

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

    // =========================================================================
    // MENTOR MESSAGE & NEW CHALLENGE SOUND POPUP MODAL (Live + On Student Login)
    // =========================================================================
    function showMentorAlertPopup(items, shouldPersistRead) {
        if (!items || !items.length) return;

        // Remove any existing popup before rendering updated stack
        const existing = document.getElementById("fqMentorPopupBackdrop");
        if (existing) existing.remove();

        const hasChallenge = items.some((i) => i.category === "MentorChallenge");
        const sound = window.FocusQuestSound;

        const playAlertAudio = () => {
            if (!sound) return;
            if (hasChallenge) sound.playNewChallengeSound();
            else sound.playMentorMessageSound();
        };

        if (sound) {
            sound.playWhenReady(playAlertAudio);
        }

        const headerBadge = hasChallenge && items.some((i) => i.category === "MentorMessage")
            ? "NEW TEACHER MESSAGES & CHALLENGES"
            : hasChallenge
                ? "NEW CLASS CHALLENGE LAUNCHED"
                : "NEW MESSAGE FROM YOUR TEACHER";

        const headerIcon = hasChallenge ? "bi-trophy-fill text-warning" : "bi-megaphone-fill text-warning";

        const listHtml = items.map((item) => {
            const isCh = item.category === "MentorChallenge";
            const pillClass = isCh ? "fq-popup-pill-challenge" : "fq-popup-pill-message";
            const pillIcon = isCh ? "bi-flag-fill" : "bi-chat-dots-fill";
            const pillText = isCh ? "NEW CHALLENGE" : "TEACHER MESSAGE";

            return `
                <div class="fq-mentor-popup-item">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-1">
                        <span class="fq-popup-pill ${pillClass}">
                            <i class="bi ${pillIcon} me-1"></i>${pillText}
                        </span>
                        <span class="small text-muted">${escapeHtml(formatLocalTime(item.createdAtIso))}</span>
                    </div>
                    <div class="fw-bold text-white mb-1">${escapeHtml(item.title)}</div>
                    <div class="small" style="color: #cbd5e1; white-space: pre-line;">${escapeHtml(item.message)}</div>
                </div>
            `;
        }).join("");

        const backdrop = document.createElement("div");
        backdrop.id = "fqMentorPopupBackdrop";
        backdrop.className = "fq-mentor-popup-backdrop";
        backdrop.setAttribute("role", "dialog");
        backdrop.setAttribute("aria-modal", "true");

        backdrop.innerHTML = `
            <div class="fq-mentor-popup-card">
                <div class="d-flex justify-content-between align-items-start gap-3 mb-3">
                    <div>
                        <span class="fq-hero-badge mb-2">
                            <i class="bi ${headerIcon} fq-flame-anim"></i>
                            <span>${headerBadge}</span>
                        </span>
                        <h3 class="h4 fw-bold text-white mb-0">Mentor Alert Dispatch</h3>
                    </div>
                    <button type="button" id="fqMentorPopupSoundBtn" class="btn btn-sm fq-btn-ghost rounded-pill px-3" title="Play notification sound">
                        <i class="bi bi-volume-up-fill text-warning me-1"></i>Sound
                    </button>
                </div>

                <div class="fq-mentor-popup-list mb-4">
                    ${listHtml}
                </div>

                <div class="d-flex flex-wrap justify-content-end gap-2">
                    ${hasChallenge
                        ? `<a href="/Challenges" id="fqMentorPopupChallengeLink" class="btn fq-btn-ember px-4 py-2">
                               <i class="bi bi-trophy-fill me-1"></i>View &amp; Join Challenge
                           </a>`
                        : ""}
                    <button type="button" id="fqMentorPopupCloseBtn" class="btn ${hasChallenge ? "fq-btn-ghost" : "fq-btn-ember"} px-4 py-2">
                        <i class="bi bi-check2-circle me-1"></i>Got It
                    </button>
                </div>
            </div>
        `;

        document.body.appendChild(backdrop);

        function acknowledgeAndClose() {
            if (shouldPersistRead && isStudent) {
                fetch("/Student/MarkMentorPopupsRead", {
                    method: "POST",
                    credentials: "same-origin"
                }).catch(() => {});
            }
            backdrop.classList.add("fq-mentor-popup-closing");
            setTimeout(() => backdrop.remove(), 220);
        }

        const closeBtn = backdrop.querySelector("#fqMentorPopupCloseBtn");
        if (closeBtn) closeBtn.addEventListener("click", acknowledgeAndClose);

        const soundBtn = backdrop.querySelector("#fqMentorPopupSoundBtn");
        if (soundBtn) {
            soundBtn.addEventListener("click", () => {
                if (sound) {
                    sound.unlockAudio();
                    playAlertAudio();
                }
            });
        }

        const challengeLink = backdrop.querySelector("#fqMentorPopupChallengeLink");
        if (challengeLink && shouldPersistRead && isStudent) {
            challengeLink.addEventListener("click", () => {
                navigator.sendBeacon?.("/Student/MarkMentorPopupsRead");
            });
        }

        backdrop.addEventListener("click", (e) => {
            if (e.target === backdrop) acknowledgeAndClose();
        });
    }

    // Automatically check unread Teacher Messages & Challenges whenever a Student opens their account
    if (isStudent) {
        fetch("/Student/PendingMentorPopups", { credentials: "same-origin" })
            .then((res) => (res.ok ? res.json() : []))
            .then((alerts) => {
                if (Array.isArray(alerts) && alerts.length > 0) {
                    setTimeout(() => showMentorAlertPopup(alerts, true), 350);
                }
            })
            .catch(() => {});
    }

    // =========================================================================
    // SIGNALR REAL-TIME CONNECTION (/hubs/focus)
    // =========================================================================
    if (typeof signalR === "undefined") return;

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

    // Live Mentor Announcement -> Sound + Animated Popup for online Students
    connection.on("ClassAnnouncement", (data) => {
        if (isStudent) {
            showMentorAlertPopup([{
                title: `Message from Mentor ${data.mentorName}: ${data.title}`,
                message: data.message,
                category: "MentorMessage",
                createdAtIso: data.timestampUtc || new Date().toISOString()
            }], true);
        } else {
            showMoltenToast(`Mentor ${data.mentorName}: ${data.title}`, data.message, "gold");
        }
    });

    // Live Mentor New Challenge -> Sound + Animated Popup for online Students
    connection.on("NewChallenge", (data) => {
        if (isStudent) {
            showMentorAlertPopup([{
                title: `New Challenge by ${data.mentorName}: ${data.challengeTitle}`,
                message: `Target: ${data.targetXp} XP — Open Leaderboard & Challenges to join before the deadline!`,
                category: "MentorChallenge",
                createdAtIso: data.timestampUtc || new Date().toISOString()
            }], true);
        } else {
            showMoltenToast(
                `New Challenge by ${data.mentorName}`,
                `${data.challengeTitle} (Target: ${data.targetXp} XP)`,
                "gold"
            );
        }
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
