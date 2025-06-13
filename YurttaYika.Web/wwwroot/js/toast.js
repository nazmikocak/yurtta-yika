import { el, icon, iconTile } from './elements.js';

const DURATION = 5000;
const LIMIT = 3;
const KINDS = {
    success: { icon: 'check', tone: 'success' },
    error: { icon: 'close', tone: 'danger' },
    warning: { icon: 'warning', tone: 'warning' },
    info: { icon: 'info', tone: 'primary' }
};

let list;


function getList() {
    if (!list) {
        list = el('div', { class: 'toasts', popover: 'manual', role: 'status', 'aria-live': 'polite' });
        document.body.append(list);
    }

    // An open modal covers everything else; opening the popover again puts the messages above it.
    if (list.matches(':popover-open')) {
        list.hidePopover();
    }

    list.showPopover();
    return list;
}


/** Shows a short message at the top right. The time stops while the pointer or the focus is on it. */
export function showToast(kind, title, text) {
    const look = KINDS[kind] ?? KINDS.info;
    const toast = el('div', { class: `toast tone-${look.tone}`, role: kind === 'error' ? 'alert' : null },
        iconTile(look.icon, look.tone),
        el('div', {},
            el('strong', { class: 'toast__title' }, title),
            text ? el('span', { class: 'toast__text' }, text) : null),
        el('button', { type: 'button', class: 'icon-button', 'aria-label': 'Kapat', onclick: remove }, icon('close')));
    toast.style.setProperty('--toast-time', `${DURATION}ms`);

    let left = DURATION;
    let startedAt = 0;
    let timer = 0;

    function start() {
        clearTimeout(timer);
        if (toast.matches(':hover') || toast.contains(document.activeElement)) {
            return;
        }

        startedAt = Date.now();
        timer = setTimeout(remove, left);
    }

    function pause() {
        if (timer) {
            clearTimeout(timer);
            timer = 0;
            left = Math.max(0, left - (Date.now() - startedAt));
        }
    }

    function remove() {
        clearTimeout(timer);
        toast.remove();
        if (list.childElementCount === 0 && list.matches(':popover-open')) {
            list.hidePopover();
        }
    }

    toast.addEventListener('pointerenter', pause);
    toast.addEventListener('pointerleave', start);
    toast.addEventListener('focusin', pause);
    toast.addEventListener('focusout', () => setTimeout(start));

    const toasts = getList();
    toasts.append(toast);
    while (toasts.childElementCount > LIMIT) {
        toasts.firstElementChild.remove();
    }

    start();
}


/** Shows the messages the server left on the page and binds buttons with data-toast-kind. */
export function initToasts() {
    for (const template of document.querySelectorAll('template[data-toast]')) {
        showToast(template.dataset.toast, template.dataset.title, template.dataset.text);
    }

    document.addEventListener('click', event => {
        const button = event.target.closest('button[data-toast-kind]');
        if (button) {
            showToast(button.dataset.toastKind, button.dataset.toastTitle, button.dataset.toastText);
        }
    });
}
