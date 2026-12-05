// Client-side helper scripts for Focus Quest UI (all critical rules are still enforced server-side).
document.addEventListener("DOMContentLoaded", () => {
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
            const colors = ["#e2e8f0", "#ef4444", "#f59e0b", "#3b82f6", "#10b981"];
            const labels = [
                "Use 8+ characters with uppercase, lowercase, and a number.",
                "Weak password — add uppercase, lowercase, and numbers.",
                "Fair password — keep strengthening.",
                "Almost strong — make sure all rules are met.",
                "Strong password!"
            ];

            meterFill.style.width = widths[score];
            meterFill.style.backgroundColor = colors[score];
            hint.textContent = labels[score];
        });
    }
});
