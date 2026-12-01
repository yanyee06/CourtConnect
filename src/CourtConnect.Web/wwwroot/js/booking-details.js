(() => {
    const clock = document.getElementById('hold-clock');
    if (!clock) return;
    const expiry = Date.parse(clock.dataset.expires);
    function update() {
        const seconds = Math.max(0, Math.floor((expiry - Date.now()) / 1000));
        clock.textContent = seconds > 0 ? `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')} remaining` : 'Payment window ended. Refresh to see the latest status.';
        // The server is authoritative; this timer only helps the user read the deadline.
    }
    update(); setInterval(update, 1000);
})();
