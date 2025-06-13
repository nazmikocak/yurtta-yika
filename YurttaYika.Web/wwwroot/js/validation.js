// Reads the data-val-* attributes that ASP.NET Core writes from the DataAnnotations of the model. The rules live only
// in the DTO; this file knows how to check each kind.

import { setLoading } from './elements.js';

const PASSWORD_RULES = {
    length: value => value.length >= 8,
    upper: value => /\p{Lu}/u.test(value),
    lower: value => /\p{Ll}/u.test(value),
    digit: value => /\d/.test(value)
};

const toNumber = value => Number(value.replace(',', '.'));
const isBetween = (number, min, max) => number >= Number(min ?? -Infinity) && number <= Number(max ?? Infinity);

const RULES = {
    required: (value, control) => control.type === 'checkbox' || control.type === 'radio' ? isChecked(control) : value.trim() !== '',
    email: value => /^[^\s@]+@[^\s@]+$/.test(value),
    length: (value, control) => isBetween(value.length, control.dataset.valLengthMin, control.dataset.valLengthMax),
    minlength: (value, control) => value.length >= Number(control.dataset.valMinlengthMin),
    maxlength: (value, control) => value.length <= Number(control.dataset.valMaxlengthMax),
    regex: (value, control) => new RegExp(`^(?:${control.dataset.valRegexPattern})$`).test(value),
    equalto: (value, control) => value === getOther(control).value,
    number: value => !Number.isNaN(toNumber(value)),
    // [Range(typeof(bool), "true", "true")] on the model means that the box has to be checked.
    range: (value, control) => control.type === 'checkbox' ? control.checked : isBetween(toNumber(value), control.dataset.valRangeMin, control.dataset.valRangeMax),
    phone: value => /^[\d\s()+.-]{7,20}$/.test(value),
    nationalid: isNationalId,
    password: value => Object.values(PASSWORD_RULES).every(rule => rule(value))
};


function isChecked(control) {
    return control.type === 'radio'
        ? control.form.querySelector(`input[name="${CSS.escape(control.name)}"]:checked`) !== null
        : control.checked;
}


// The server writes "*.NewPassword": the other field stands beside this one in the same model.
function getOther(control) {
    const prefix = control.name.slice(0, control.name.lastIndexOf('.') + 1);
    return control.form.elements[control.dataset.valEqualtoOther.replace('*.', prefix)];
}


// The last two digits of a Turkish identity number are computed from the first nine.
function isNationalId(value) {
    if (!/^[1-9]\d{10}$/.test(value)) {
        return false;
    }

    const digits = [...value].map(Number);
    const odd = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
    const even = digits[1] + digits[3] + digits[5] + digits[7];
    const tenth = (((odd * 7 - even) % 10) + 10) % 10;
    return digits[9] === tenth && digits[10] === (odd + even + tenth) % 10;
}


function findError(control) {
    for (const [name, isValid] of Object.entries(RULES)) {
        const key = `val${name[0].toUpperCase()}${name.slice(1)}`;
        const message = control.dataset[key];
        // Like on the server, only "required" looks at an empty value.
        if (message !== undefined && (name === 'required' || control.value !== '') && !isValid(control.value, control)) {
            return message;
        }
    }

    return null;
}


function showResult(control, error) {
    const field = control.closest('[data-field]');
    const message = field?.querySelector('.field__message');
    if (!message) {
        return;
    }

    message.textContent = error ?? message.dataset.hint;
    field.classList.toggle('field--invalid', error !== null);
    field.classList.toggle('field--valid', error === null && control.value !== '' && control.matches('.field__control'));

    if (error === null) {
        control.removeAttribute('aria-invalid');
    } else {
        control.setAttribute('aria-invalid', 'true');
    }
}


function validate(control) {
    const error = findError(control);
    control.dataset.checked = 'true';
    showResult(control, error);
    return error === null;
}


function getControls(form) {
    return [...form.elements].filter(control => control.dataset.val === 'true' && !control.disabled);
}


/** Checks every field, focuses the first wrong one and tells whether the form can be sent. */
export function validateForm(form) {
    const invalid = getControls(form).filter(control => !validate(control));
    invalid[0]?.focus();
    return invalid.length === 0;
}


/** Puts the field messages of a JSON error under the fields; gives back the ones that have no field in the form. */
export function showServerErrors(form, details) {
    const rest = [];
    let first = null;
    for (const [name, messages] of Object.entries(details)) {
        const control = [...form.elements].find(element => element.type !== 'hidden' && element.name.toLowerCase() === name.toLowerCase());
        if (control?.closest('[data-field]')) {
            control.dataset.checked = 'true';
            showResult(control, messages[0]);
            first ??= control;
        } else {
            rest.push(...messages);
        }
    }

    first?.focus();
    return rest;
}




function clearResults(form) {
    for (const control of form.elements) {
        if (control.dataset.checked) {
            delete control.dataset.checked;
            const field = control.closest('[data-field]');
            field?.classList.remove('field--valid', 'field--invalid');
            control.removeAttribute('aria-invalid');
            const message = field?.querySelector('.field__message');
            if (message) {
                message.textContent = message.dataset.hint;
            }
        }
    }

    form.querySelectorAll('[data-password-rules] .is-met').forEach(item => item.classList.remove('is-met'));
}


function updatePasswordRules(control) {
    for (const item of control.closest('[data-field]')?.querySelectorAll('[data-password-rules] li') ?? []) {
        item.classList.toggle('is-met', PASSWORD_RULES[item.dataset.rule](control.value));
    }
}


export function initValidation() {
    // A value the server has rejected is checked on every key from the start.
    document.querySelectorAll('[data-field] [aria-invalid="true"]').forEach(control => control.dataset.checked = 'true');
    // The browser would show its own bubbles in its own language.
    document.querySelectorAll('form').forEach(form => form.noValidate = true);

    document.addEventListener('focusout', event => {
        const control = event.target;
        // Passing over an empty field is not a mistake yet.
        if (control.dataset?.val === 'true' && control.form && (control.value !== '' || control.dataset.checked)) {
            validate(control);
        }
    });

    document.addEventListener('input', event => {
        const control = event.target;
        if (!control.form) {
            return;
        }

        updatePasswordRules(control);
        if (control.dataset.val === 'true' && control.dataset.checked) {
            validate(control);
        }

        // The repeated password depends on this field.
        for (const other of getControls(control.form)) {
            if (other.dataset.checked && other.dataset.valEqualto !== undefined && getOther(other) === control) {
                validate(other);
            }
        }
    });

    document.addEventListener('change', event => {
        let control = event.target;
        if (control.type === 'radio' && control.form) {
            // Only the first button of a group carries the rules and the message.
            control = control.form.querySelector(`input[name="${CSS.escape(control.name)}"][data-val]`) ?? control;
        }

        if (control.form && control.dataset.val === 'true' && control.matches('select, [type="checkbox"], [type="radio"], [type="date"]')) {
            validate(control);
        }
    });

    document.addEventListener('reset', event => clearResults(event.target));

    // Runs first, so a form with mistakes never reaches the confirmation or the request.
    document.addEventListener('submit', event => {
        if (!validateForm(event.target)) {
            event.preventDefault();
            event.stopImmediatePropagation();
        }
    }, { capture: true });
}


/** Closes the button of a form that is sent as a page request. Must be bound after the other submit handlers. */
export function initSubmitButtons() {
    const waiting = [];
    document.addEventListener('submit', event => {
        const button = event.submitter ?? event.target.querySelector('button[type="submit"]');
        if (!event.defaultPrevented && button && event.target.method === 'post') {
            waiting.push(setLoading(button));
        }
    });

    // The browser may bring this page back from memory with the button still closed.
    addEventListener('pageshow', event => event.persisted && waiting.splice(0).forEach(open => open()));
}
