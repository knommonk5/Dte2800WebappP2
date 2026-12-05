(() => {
    const themes = ['forest', 'ink', 'plum'];
    function current() { try { const t = localStorage.getItem('bb-theme'); return themes.includes(t) ? t : 'forest'; } catch { return 'forest'; } }
    function sync() { const t = current(); document.documentElement.dataset.theme = t; document.querySelectorAll('[data-theme-picker]').forEach(el => el.value = t); }
    sync();
    document.addEventListener('DOMContentLoaded', sync);
    document.addEventListener('change', e => {
        if (!e.target.matches('[data-theme-picker]')) return;
        const t = e.target.value; if (!themes.includes(t)) return;
        document.documentElement.dataset.theme = t;
        try { localStorage.setItem('bb-theme', t); } catch { }
    });
    document.addEventListener('blazor:enhancedload', sync);
    function connect() { if (window.Blazor) window.Blazor.addEventListener('enhancedload', sync); }
    window.addEventListener('load', connect);
})();
