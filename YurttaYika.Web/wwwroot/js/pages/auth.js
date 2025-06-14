// Sign-in and the two steps of registration.

import { api, bindForm, showError } from '../api.js';
import { initDormitoryPicker } from '../dormitory-picker.js';
import { setLoading } from '../elements.js';
import { showToast } from '../toast.js';

const EMAIL_NOT_VERIFIED = 'YIKA-1002';

const logInForm = document.getElementById('log-in-form');
const registerForm = document.getElementById('register-form');
const emailSent = document.getElementById('email-sent');


function showEmailSent(email) {
    document.getElementById('auth-form').hidden = true;
    emailSent.hidden = false;
    emailSent.querySelector('[data-email]').textContent = email;
    emailSent.querySelector('h1').focus();
}


async function resend(button, email) {
    const open = setLoading(button);
    try {
        const { meta } = await api.post('/e-posta-dogrula/yeniden-gonder', { email });
        showToast('success', 'E-posta Gönderildi', meta.message);
    } catch (error) {
        showError(error);
    } finally {
        open();
    }
}


emailSent.querySelector('[data-resend]').addEventListener('click', event =>
    resend(event.currentTarget, emailSent.querySelector('[data-email]').textContent));


if (logInForm) {
    bindForm(logInForm, {
        onSuccess: () => location.assign(logInForm.dataset.next),
        onError: error => error.code === EMAIL_NOT_VERIFIED && showEmailSent(logInForm.elements.Email.value.trim())
    });
}


if (registerForm) {
    const [first, second] = registerForm.querySelectorAll('[data-step]');

    const showStep = number => {
        first.hidden = number !== 1;
        second.hidden = number !== 2;
        // A disabled group is neither checked nor sent.
        second.disabled = number !== 2;
        (number === 1 ? first : second).querySelector('input, select').focus();
    };

    initDormitoryPicker();
    second.querySelector('[data-back]').addEventListener('click', () => showStep(1));

    // Stands before the request, so the first step only opens the second one.
    registerForm.addEventListener('submit', event => {
        if (!first.hidden) {
            event.preventDefault();
            event.stopImmediatePropagation();
            showStep(2);
        }
    });

    bindForm(registerForm, {
        onSuccess: () => showEmailSent(registerForm.elements.Email.value.trim()),
        onError: () => first.querySelector('.field--invalid') && showStep(1)
    });
}
