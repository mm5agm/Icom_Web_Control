// Says why IWC wouldn't transmit (POST /api/cat/tx answered 409), so a TX button
// that does nothing isn't a mystery. Gone after 10 s, or when clicked.
window.showTxRefused = async function (response) {
    if (response.status !== 409) return;
    const body = await response.clone().json().catch(() => ({}));
    if (!body.error) return;
    document.getElementById('txRefused')?.remove();
    const box = document.createElement('div');
    box.id = 'txRefused';
    box.setAttribute('role', 'alert');
    box.style.cssText = 'position:fixed;left:50%;top:1rem;transform:translateX(-50%);z-index:3000;max-width:min(34rem,92vw);' +
        'padding:.75rem 1rem;border-radius:.4rem;border:1px solid #b58900;background:#fff3cd;color:#4d3800;font:600 1rem system-ui,sans-serif;cursor:pointer';
    box.addEventListener('click', () => box.remove());
    document.body.append(box);
    box.textContent = body.error;
    setTimeout(() => box.remove(), 10000);
};
