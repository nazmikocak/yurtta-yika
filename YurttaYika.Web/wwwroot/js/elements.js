// Small DOM helpers. Text always goes in as a text node, so user data can never become HTML.

const SVG = 'http://www.w3.org/2000/svg';
const TONES = ['primary', 'teal', 'orange', 'success', 'danger', 'warning'];


/** Creates an element: el('td', { class: 'x', onclick: fn }, 'text', otherElement). */
export function el(name, attributes = {}, ...children) {
    const element = document.createElement(name);
    for (const [key, value] of Object.entries(attributes)) {
        if (key.startsWith('on')) {
            element.addEventListener(key.slice(2), value);
        } else if (value !== null && value !== undefined && value !== false) {
            element.setAttribute(key, value === true ? '' : value);
        }
    }

    element.append(...children.filter(child => child !== null && child !== undefined));
    return element;
}


export function icon(name) {
    const svg = document.createElementNS(SVG, 'svg');
    svg.setAttribute('class', 'icon');
    svg.setAttribute('aria-hidden', 'true');
    const use = document.createElementNS(SVG, 'use');
    use.setAttribute('href', `/img/icons.svg#${name}`);
    svg.append(use);
    return svg;
}


export function iconTile(name, tone = 'primary', large = false) {
    return el('span', { class: `icon-tile ${large ? 'icon-tile--large ' : ''}tone-${tone}` }, icon(name));
}


export function badge(text, tone = 'neutral') {
    return el('span', { class: `badge tone-${tone}` }, text);
}


/** The same drawing and the same color choice as Markup.Avatar on the server. */
export function avatar(name, detail) {
    const initials = name.split(' ').filter(Boolean).slice(0, 2).map(word => word[0].toLocaleUpperCase('tr-TR')).join('');
    let sum = 0;
    for (let index = 0; index < name.length; index++) {
        sum += name.charCodeAt(index);
    }

    return el('span', { class: 'identity' },
        el('span', { class: `avatar tone-${TONES[sum % TONES.length]}`, 'aria-hidden': 'true' }, initials),
        el('span', {},
            el('span', { class: 'identity__name' }, name),
            detail ? el('span', { class: 'identity__detail' }, detail) : null));
}


export function iconButton(name, label, onClick) {
    return el('button', { type: 'button', class: 'icon-button icon-button--small', 'aria-label': label, title: label, onclick: onClick }, icon(name));
}


/** The rows of a detail window: [title, value, isWide]; empty values are shown as a dash. */
export function details(...rows) {
    return el('dl', { class: 'details' }, ...rows.map(([title, value, isWide]) =>
        el('div', { class: isWide ? 'details__wide' : null }, el('dt', {}, title), el('dd', {}, String(value ?? '-')))));
}


// The server sends the local time of Turkey without a zone, and the browser shows it unchanged.
export function formatDate(value, withTime = false) {
    return value ? new Date(value).toLocaleString('tr-TR', {
        day: 'numeric', month: 'long', year: 'numeric', ...withTime && { hour: '2-digit', minute: '2-digit' }
    }).replace(':', '.') : '-';
}


/** The clock of a date the server sent, as 09.00. */
export function formatClock(value) {
    return formatTime(value.slice(11));
}


/** "09:00:00" as 09.00. */
export function formatTime(value) {
    return value.slice(0, 5).replace(':', '.');
}


/** Closes a button while its request runs and shows the waiting text; the returned function opens it again. */
export function setLoading(button) {
    const content = [...button.childNodes];
    button.disabled = true;
    button.replaceChildren(button.dataset.loadingText ?? 'Kaydediliyor');
    return () => {
        button.replaceChildren(...content);
        button.disabled = false;
    };
}
