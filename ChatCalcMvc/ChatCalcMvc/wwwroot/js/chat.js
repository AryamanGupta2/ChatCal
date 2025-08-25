(async function () {
    const list = document.getElementById('messages');
    const expr = document.getElementById('expr');
    const send = document.getElementById('send');

    function renderItem(role, text, meta) {
        const div = document.createElement('div');
        div.className = 'msg ' + (role === 'me' ? 'me' : 'bot');
        div.innerHTML = text + (meta ? `<div class="meta">${meta}</div>` : '');
        list.prepend(div);
    }

    async function loadHistory() {
    const res = await fetch('/api/history?take=50');
    if (res.status === 401) { window.location = '/Account/Login'; return; }
    if (!res.ok) return;
    const rows = await res.json();
    for (const r of rows) {
        renderItem('me', `<strong>Expression:</strong> ${escapeHtml(r.expression)}`, new Date(r.createdUtc).toLocaleString());
        renderItem('bot', `<strong>Result:</strong> ${r.resultNumeric} &nbsp; <em>${escapeHtml(r.resultWords || '')}</em>`, new Date(r.createdUtc).toLocaleString());
    }
    }

    async function sendExpr() {
    const text = expr.value.trim();
    if (!text) return;
    renderItem('me', `<strong>Expression:</strong> ${escapeHtml(text)}`);
    expr.value='';
    const res = await fetch('/api/calc', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ expression: text })
    });
    if (res.status === 401) { window.location = '/Account/Login'; return; }
    let j;
    try { j = await res.json(); } catch { 
        renderItem('bot', `<span style="color:#ffb3b8">Unexpected response</span>`); 
        return; 
    }
    if (res.ok && j.ok) {
        renderItem('bot', `<strong>Result:</strong> ${j.result} &nbsp; <em>${escapeHtml(j.resultWords)}</em>`);
    } else {
        renderItem('bot', `<span style="color:#ffb3b8">Error: ${escapeHtml(j.error || res.statusText)}</span>`);
    }
    }

    send.addEventListener('click', sendExpr);
    expr.addEventListener('keydown', (e) => {
        if (e.key === 'Enter') sendExpr();
    });

    function escapeHtml(s) {
        return s.replace(/[&<>"']/g, (c) => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
    }

    loadHistory();
})();
