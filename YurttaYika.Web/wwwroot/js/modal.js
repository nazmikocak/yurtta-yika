import { el, icon, iconTile } from './elements.js';


export function openModal(id) {
    document.getElementById(id).showModal();
}


export function closeModal(id) {
    document.getElementById(id).close();
}


/** Asks before an action that cannot be undone. Resolves to true only when the action button is pressed. */
export function confirmAction({ title, text, action = 'Onayla', cancel = 'Vazgeç', danger = true }) {
    return new Promise(resolve => {
        const accept = el('button', { type: 'button', class: danger ? 'button button--danger' : 'button', onclick: () => dialog.close('ok') }, action);
        const decline = el('button', { type: 'button', class: 'button button--secondary', autofocus: true, onclick: () => dialog.close() }, cancel);
        const dialog = el('dialog', { class: 'modal', 'aria-labelledby': 'confirm-title', 'aria-describedby': 'confirm-text' },
            el('div', { class: 'modal__box' },
                el('header', { class: 'modal__header' },
                    iconTile(danger ? 'warning' : 'info', danger ? 'danger' : 'primary'),
                    el('div', {}, el('h2', { id: 'confirm-title' }, title)),
                    el('button', { type: 'button', class: 'icon-button icon-button--small', 'aria-label': 'Kapat', onclick: () => dialog.close() }, icon('close'))),
                el('div', { class: 'modal__body' }, el('p', { id: 'confirm-text' }, text)),
                el('footer', { class: 'modal__footer' }, decline, accept)));

        dialog.addEventListener('close', () => {
            dialog.remove();
            resolve(dialog.returnValue === 'ok');
        });
        document.body.append(dialog);
        dialog.showModal();
    });
}


/**
 * Binds data-modal-open="{id}", data-modal-close and forms with data-confirm-title, data-confirm-text and
 * data-confirm-action.
 */
export function initModals() {
    document.addEventListener('click', event => {
        const opener = event.target.closest('[data-modal-open]');
        if (opener) {
            openModal(opener.dataset.modalOpen);
            return;
        }

        if (event.target.closest('[data-modal-close]')) {
            event.target.closest('dialog').close();
        }
    });

    // A press on the dark area hits the dialog itself. Only a press that also starts there closes it, so selecting
    // text and letting go outside does not.
    document.addEventListener('pointerdown', event => {
        const dialog = event.target;
        if (dialog instanceof HTMLDialogElement) {
            dialog.addEventListener('click', click => click.target === dialog && dialog.close(), { once: true });
        }
    });

    document.addEventListener('submit', async event => {
        const form = event.target;
        if (!form.dataset.confirmTitle || form.dataset.confirmed || event.defaultPrevented) {
            return;
        }

        event.preventDefault();
        const accepted = await confirmAction({
            title: form.dataset.confirmTitle,
            text: form.dataset.confirmText,
            action: form.dataset.confirmAction
        });
        if (accepted) {
            form.dataset.confirmed = 'true';
            form.requestSubmit();
        }
    });
}
