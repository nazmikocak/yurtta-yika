// Shared by the management lists: windows with a form, detail windows and actions on a row.

import { api, bindForm, showError } from './api.js';
import { confirmAction, closeModal, openModal } from './modal.js';
import { showToast } from './toast.js';


/** Makes the numbers above a list follow its changes. */
export function withStats(table, url) {
    return {
        reload: async () => {
            table.reload();
            try {
                const { data } = await api.get(url);
                for (const [name, value] of Object.entries(data)) {
                    document.querySelector(`[data-stat="${name}"] .stat__value`).textContent = value;
                }
            } catch (error) {
                showError(error);
            }
        }
    };
}


/**
 * Binds a form that stands in a window. The returned function opens the window for one address.
 * The list is read again after a failure too: the record may be saved although its e-mail was not sent.
 */
export function bindModalForm(modalId, { method, table }) {
    const modal = document.getElementById(modalId);
    const form = modal.querySelector('form');
    let address = '';

    bindForm(form, {
        method,
        url: () => address,
        onSuccess: () => {
            closeModal(modalId);
            form.reset();
            table.reload();
        },
        onError: error => {
            if (!error.details) {
                table.reload();
            }

            if (error.status === 502) {
                closeModal(modalId);
                form.reset();
            }
        }
    });

    return (url, values = {}) => {
        address = url;
        for (const [name, value] of Object.entries(values)) {
            // A switch shares its name with the hidden field beside it.
            const field = form.elements[name];
            const control = field instanceof RadioNodeList ? field[0] : field;
            if (control.type === 'checkbox') {
                control.checked = value;
            } else {
                control.value = value ?? '';
            }
        }

        openModal(modalId);
    };
}


/** Reads one record and shows it in a detail window. */
export async function showDetail(modalId, url, draw) {
    try {
        const { data } = await api.get(url);
        const modal = document.getElementById(modalId);
        const { title, body, actions } = draw(data);
        modal.querySelector('h2').textContent = title;
        modal.querySelector('[data-detail]').replaceChildren(...body);
        modal.querySelector('[data-detail-actions]').replaceChildren(...actions);
        openModal(modalId);
    } catch (error) {
        showError(error);
    }
}


/** Runs an action on a row, after a question when one is given, and reads the list again. */
export async function runAction(table, method, url, { question, body } = {}) {
    if (question && !await confirmAction(question)) {
        return;
    }

    try {
        const result = await api[method](url, body);
        showToast('success', 'İşlem Tamamlandı', result.meta.message);
    } catch (error) {
        showError(error);
    }

    table.reload();
}
