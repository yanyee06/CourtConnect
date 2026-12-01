(() => {
    'use strict';
    const root = document.getElementById('booking-calendar');
    if (!root) return;
    const court = document.getElementById('calendar-facility');
    const date = document.getElementById('calendar-date');
    const grid = document.getElementById('slot-grid');
    const status = document.getElementById('calendar-status');
    const selection = document.getElementById('slot-selection');
    let request;
    async function load() {
        request?.abort(); request = new AbortController();
        const active = request;
        selection.hidden = true; grid.replaceChildren();
        document.querySelectorAll('.day-button').forEach(b => b.setAttribute('aria-pressed', String(b.dataset.date === date.value)));
        if (!court.value) { status.textContent = 'No courts are available yet.'; return; }
        if (!date.checkValidity() || !date.value) { status.textContent = 'Choose a date within the booking window.'; return; }
        status.textContent = 'Checking available sessions…';
        try {
            const url = new URL(root.dataset.slotsUrl, window.location.origin);
            url.searchParams.set('facilityId', court.value); url.searchParams.set('date', date.value);
            const response = await fetch(url, { signal: active.signal, headers: { Accept: 'application/json' }, cache: 'no-store' });
            if (!response.ok) throw new Error('Availability could not be loaded. Please refresh or try another date.');
            const data = await response.json();
            if (active !== request) return;
            status.textContent = data.preview ? 'Preview only — connect the database to reserve a session.' : `${data.slots.filter(s => s.available).length} sessions available. Select one below.`;
            if (!data.slots.length) status.textContent = 'No sessions have been opened for this date. Choose another date.';
            for (const slot of data.slots) {
                const button = document.createElement('button');
                button.type = 'button'; button.className = 'slot-button'; button.disabled = !slot.available;
                const time = document.createElement('strong'); time.textContent = `${slot.start} – ${slot.end}`;
                const price = document.createElement('span'); price.textContent = `RM ${Number(slot.price).toFixed(2)}`;
                const label = document.createElement('small'); label.textContent = slot.available ? 'Available' : slot.reason || 'Unavailable';
                button.append(time, price, label);
                button.addEventListener('click', () => {
                    grid.querySelectorAll('.selected').forEach(b => b.classList.remove('selected'));
                    button.classList.add('selected'); selection.hidden = false;
                    document.getElementById('selection-text').textContent = `${court.selectedOptions[0].textContent} · ${date.value} · ${slot.start}–${slot.end} MYT`;
                    const link = new URL(root.dataset.createUrl, window.location.origin); link.searchParams.set('slotId', slot.id);
                    document.getElementById('reserve-link').href = link.href;
                    selection.scrollIntoView({ behavior: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'instant' : 'smooth', block: 'nearest' });
                });
                grid.append(button);
            }
        } catch (error) { if (error.name !== 'AbortError') status.textContent = error.message; }
    }
    court.addEventListener('change', load); date.addEventListener('change', load);
    document.getElementById('calendar-refresh').addEventListener('click', load);
    document.querySelectorAll('.day-button').forEach(b => b.addEventListener('click', () => { date.value = b.dataset.date; load(); }));
    load();
})();
