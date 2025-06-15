// The only place that calls fetch: adds the anti-forgery token, reads the response shape and shows failures.

import { setLoading } from './elements.js';
import { confirmAction } from './modal.js';
import { showToast } from './toast.js';
import { showServerErrors } from './validation.js';

// ErrorCodes.AppointmentsAffected: the change would cancel bookings, and the server waits for a clear yes.
const APPOINTMENTS_AFFECTED = 'YY-3010';
const CONNECTION_ERROR = {
    code: null,
    message: 'Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.'
};


export class ApiError extends Error {
    constructor(status, error) {
        super(error.message);
        this.name = 'ApiError';
        this.status = status;
        this.code = error.code;
        this.details = error.details;
        this.isDeclined = false;
    }
}


async function request(method, url, body) {
    const headers = { Accept: 'application/json' };
    if (method !== 'GET') {
        headers.RequestVerificationToken = document.querySelector('meta[name="__RequestVerificationToken"]')?.content ?? '';
    }

    if (body !== undefined) {
        headers['Content-Type'] = 'application/json';
    }

    let response;
    try {
        response = await fetch(url, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
    } catch {
        throw new ApiError(0, CONNECTION_ERROR);
    }

    if (response.status === 401) {
        // The session has ended; the page itself leads to the sign-in page and back.
        location.reload();
    }

    const result = await response.json().catch(() => null);
    if (!response.ok || !result?.isSuccess) {
        const error = new ApiError(response.status, result?.error ?? { code: null, message: 'Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.' });
        if (error.code === APPOINTMENTS_AFFECTED) {
            if (await confirmAction({ title: 'Randevular İptal Edilsin mi?', text: error.message, action: 'Devam Et' })) {
                return request(method, `${url}?cancelAppointments=true`, body);
            }

            error.isDeclined = true;
        }

        throw error;
    }

    return result;
}


export const api = {
    /** Empty values are left out of the address. */
    get(url, query = {}) {
        const values = Object.entries(query).filter(([, value]) => value !== null && value !== undefined && value !== '');
        return request('GET', values.length ? `${url}?${new URLSearchParams(values)}` : url);
    },
    post: (url, body) => request('POST', url, body),
    put: (url, body) => request('PUT', url, body),
    patch: (url, body) => request('PATCH', url, body),
    delete: url => request('DELETE', url)
};


export function showError(error, title = 'İşlem Tamamlanamadı') {
    if (!(error instanceof ApiError)) {
        throw error;
    }

    if (error.status !== 401 && !error.isDeclined) {
        showToast('error', title, error.message);
    }
}


function readForm(form) {
    const body = {};
    for (const control of form.elements) {
        // The hidden "false" that stands beside each check box is only for page requests.
        if (!control.name || control.disabled || control.type === 'hidden' && form.elements[control.name] !== control
            || control.name === '__RequestVerificationToken' || control.type === 'radio' && !control.checked) {
            continue;
        }

        if (control.type === 'checkbox') {
            body[control.name] = control.checked;
        } else if (control.type === 'number') {
            body[control.name] = control.value === '' ? null : control.valueAsNumber;
        } else {
            body[control.name] = control.value === '' ? null : control.value;
        }
    }

    return body;
}


/**
 * Sends a form as JSON: closes its button, writes field errors under the fields and shows the result as a toast.
 * onSuccess gets the whole response; onError runs after the failure has been shown.
 */
export function bindForm(form, { method = 'POST', url = () => form.action, read = readForm, onSuccess, onError }) {
    form.addEventListener('submit', async event => {
        event.preventDefault();
        const open = setLoading(event.submitter ?? form.querySelector('button[type="submit"]'));
        try {
            const result = await request(method, typeof url === 'function' ? url() : url, read(form));
            if (result.meta?.message) {
                showToast('success', 'İşlem Tamamlandı', result.meta.message);
            }

            await onSuccess?.(result);
        } catch (error) {
            if (!(error instanceof ApiError) || !error.details) {
                showError(error);
                onError?.(error);
                return;
            }

            const rest = showServerErrors(form, error.details);
            if (rest.length) {
                showToast('error', 'Bilgileri Kontrol Edin', rest.join(' '));
            }

            onError?.(error);
        } finally {
            open();
        }
    });
}
