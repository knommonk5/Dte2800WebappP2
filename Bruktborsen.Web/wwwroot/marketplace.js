(() => {
    document.addEventListener('click', event => {
        const open = event.target.closest('[data-preview-open]');
        if (open) {
            const dialog = document.getElementById(open.dataset.previewOpen);
            if (dialog && typeof dialog.showModal === 'function') { event.preventDefault(); dialog.showModal(); }
        }
        const close = event.target.closest('[data-preview-close]');
        if (close) close.closest('dialog')?.close();
        if (event.target.matches('dialog.listing-preview')) {
            const bounds = event.target.getBoundingClientRect();
            if (event.clientX < bounds.left || event.clientX > bounds.right || event.clientY < bounds.top || event.clientY > bounds.bottom) event.target.close();
        }
    });
    function fallback(img) { img.hidden = true; img.closest('.product-image')?.classList.add('image-error'); }
    document.addEventListener('error', event => { if (event.target.matches?.('[data-listing-image]')) fallback(event.target); }, true);
    function checkImages() { document.querySelectorAll('[data-listing-image]').forEach(img => { if (img.complete && img.naturalWidth === 0) fallback(img); }); }
    document.addEventListener('DOMContentLoaded', checkImages);
    window.addEventListener('load', () => { checkImages(); if (window.Blazor) window.Blazor.addEventListener('enhancedload', checkImages); });
})();

window.bbDialogs = {
    open(dialog) { if (dialog && !dialog.open) dialog.showModal(); },
    close(dialog) { if (dialog?.open) dialog.close(); }
};
document.addEventListener('cancel', event => {
    if (event.target.matches('dialog.delete-dialog') && event.target.dataset.busy === 'true') event.preventDefault();
}, true);

window.bbDialogs.bind = (dialog, reference) => {
    window.bbDialogs.unbind(dialog);
    dialog.bbCancel = event => {
        event.preventDefault();
        if (dialog.dataset.busy !== 'true') reference.invokeMethodAsync('DialogCancelled').catch(() => {});
    };
    dialog.addEventListener('cancel', dialog.bbCancel);
};
window.bbDialogs.unbind = dialog => {
    if (dialog?.bbCancel) { dialog.removeEventListener('cancel', dialog.bbCancel); delete dialog.bbCancel; }
};
