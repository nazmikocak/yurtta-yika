// Fills <app-data-table>. A page gives only its columns and filters:
//
//   const table = createTable('#students', {
//       url: '/ogrenciler/liste',
//       filters: '#student-filters',
//       columns: [
//           { title: 'Öğrenci', sort: 'name', value: row => row.name, render: row => avatar(row.name, row.email) },
//           { title: 'İşlemler', actions: row => [iconButton('eye', 'Detay', () => show(row))] }
//       ]
//   });
//
// The server gets page, pageSize, search, sort and direction, and answers with data and pagination.

import { api, showError } from './api.js';
import { el, formatDate, icon, iconTile } from './elements.js';
import { showToast } from './toast.js';

const SEARCH_DELAY = 300;
const EXPORT_PAGE_SIZE = 50;
const numberFormat = new Intl.NumberFormat('tr-TR');


export function createTable(selector, { url, columns, filters, sort = null, direction = 'asc', empty = {} }) {
    const root = document.querySelector(selector);
    const table = root.querySelector('table');
    const scroll = root.querySelector('.table-scroll');
    const count = root.querySelector('[data-table-count]');
    const size = root.querySelector('[data-table-size]');
    const pages = root.querySelector('.pagination');
    const form = filters ? document.querySelector(filters) : null;
    const body = el('tbody');
    const state = { page: 1, sort, direction };
    let lastRequest = 0;

    const headers = columns.map(column => {
        if (column.actions) {
            return el('th', { scope: 'col', class: 'table__cell--actions' }, column.title);
        }

        return column.sort
            ? el('th', { scope: 'col' }, el('button', { type: 'button', class: 'table__sort', onclick: () => changeSort(column.sort) }, column.title, icon('sort')))
            : el('th', { scope: 'col' }, column.title);
    });
    table.replaceChildren(el('thead', {}, el('tr', {}, ...headers)), body);


    function getQuery() {
        const values = form ? Object.fromEntries(new FormData(form)) : {};
        return { ...values, sort: state.sort, direction: state.sort ? state.direction : null };
    }


    function changeSort(name) {
        state.direction = state.sort === name && state.direction === 'asc' ? 'desc' : 'asc';
        state.sort = name;
        state.page = 1;
        load();
    }


    function drawRow(row) {
        return el('tr', {}, ...columns.map(column => {
            if (column.actions) {
                return el('td', { class: 'table__cell--actions' }, el('div', { class: 'table__actions' }, ...column.actions(row)));
            }

            return el('td', { 'data-label': column.title }, column.render?.(row) ?? String(column.value(row) ?? '-'));
        }));
    }


    function drawPages({ page, pageSize, totalCount }) {
        const pageCount = Math.max(1, Math.ceil(totalCount / pageSize));
        const first = totalCount > 0 ? (page - 1) * pageSize + 1 : 0;
        const text = `${numberFormat.format(totalCount)} kayıttan ${first} - ${Math.min(page * pageSize, totalCount)} arası gösteriliyor`;
        pages.hidden = totalCount === 0;
        pages.replaceChildren(el('span', {}, text));
        if (pageCount === 1) {
            return;
        }

        const go = number => () => {
            state.page = number;
            load({ focusPage: true });
        };
        const list = el('ul', {},
            el('li', {}, el('button', { type: 'button', class: 'pagination__page', 'aria-label': 'Önceki sayfa', disabled: page === 1, onclick: go(page - 1) }, icon('arrow-left'))));
        let previous = 0;
        for (let number = 1; number <= pageCount; number++) {
            if (number !== 1 && number !== pageCount && Math.abs(number - page) > 1) {
                continue;
            }

            if (number - previous > 1) {
                list.append(el('li', { class: 'pagination__gap' }, '...'));
            }

            list.append(el('li', {}, el('button', {
                type: 'button', class: 'pagination__page', 'aria-label': `${number}. sayfa`,
                'aria-current': number === page ? 'page' : null, onclick: go(number)
            }, String(number))));
            previous = number;
        }

        list.append(el('li', {}, el('button', { type: 'button', class: 'pagination__page', 'aria-label': 'Sonraki sayfa', disabled: page === pageCount, onclick: go(page + 1) }, icon('arrow-right'))));
        pages.append(list);
    }


    function drawEmpty(content) {
        root.querySelector('.empty')?.remove();
        scroll.hidden = content !== null;
        if (content) {
            scroll.after(content);
        }
    }


    function createEmpty(iconName, tone, title, text, button = null) {
        return el('div', { class: 'empty' }, iconTile(iconName, tone, true), el('h2', {}, title), el('p', {}, text), button);
    }


    async function load({ focusPage = false } = {}) {
        const request = ++lastRequest;
        table.setAttribute('aria-busy', 'true');
        try {
            const result = await api.get(url, { page: state.page, pageSize: size.value, ...getQuery() });
            // A slow answer to an older question must not replace a newer one.
            if (request !== lastRequest) {
                return;
            }

            // The last row of the last page may have been deleted; an empty page does not tell the total count.
            if (result.data.length === 0 && state.page > 1) {
                state.page--;
                await load();
                return;
            }

            headers.forEach((header, index) => {
                const isSorted = columns[index].sort && columns[index].sort === state.sort;
                header.toggleAttribute('aria-sort', Boolean(isSorted));
                if (isSorted) {
                    header.setAttribute('aria-sort', state.direction === 'asc' ? 'ascending' : 'descending');
                }
            });
            count.textContent = `${numberFormat.format(result.pagination.totalCount)} Kayıt`;
            body.replaceChildren(...result.data.map(drawRow));
            drawPages(result.pagination);
            drawEmpty(result.data.length ? null : createEmpty(empty.icon ?? 'search', 'primary',
                empty.title ?? 'Kayıt Bulunamadı', empty.text ?? 'Filtreleri değiştirerek tekrar deneyebilirsiniz.'));
            if (focusPage) {
                pages.querySelector('[aria-current]')?.focus();
            }
        } catch (error) {
            if (request !== lastRequest) {
                return;
            }

            showError(error, 'Liste Yüklenemedi');
            if (body.childElementCount === 0) {
                pages.hidden = true;
                drawEmpty(createEmpty('warning', 'danger', 'Liste Yüklenemedi', error.message,
                    el('button', { type: 'button', class: 'button button--secondary', onclick: () => load() }, 'Tekrar Dene')));
            }
        } finally {
            if (request === lastRequest) {
                table.removeAttribute('aria-busy');
            }
        }
    }


    // Exports hold every row that matches the filters, not only the visible page.
    async function readAll() {
        const rows = [];
        for (let page = 1; ; page++) {
            const result = await api.get(url, { page, pageSize: EXPORT_PAGE_SIZE, ...getQuery() });
            rows.push(...result.data);
            if (result.data.length === 0 || rows.length >= result.pagination.totalCount) {
                return rows;
            }
        }
    }


    async function exportRows(kind) {
        try {
            const shown = columns.filter(column => !column.actions);
            const rows = await readAll();
            const cells = [shown.map(column => column.title), ...rows.map(row => shown.map(column => String(column.value(row) ?? '')))];
            const title = root.querySelector('h2').textContent;

            if (kind === 'print') {
                await printRows(title, cells);
            } else if (kind === 'copy') {
                await navigator.clipboard.writeText(cells.map(line => line.map(protect).join('\t')).join('\n'));
                showToast('success', 'Liste Kopyalandı', `${numberFormat.format(rows.length)} kayıt panoya kopyalandı.`);
            } else {
                downloadCsv(title, cells);
            }
        } catch (error) {
            if (kind === 'copy' && error instanceof DOMException) {
                showToast('error', 'Kopyalanamadı', 'Tarayıcınız panoya erişime izin vermedi.');
                return;
            }

            showError(error, 'Dışa Aktarılamadı');
        }
    }


    size.addEventListener('change', () => {
        state.page = 1;
        load();
    });
    root.addEventListener('click', event => {
        const button = event.target.closest('[data-table-export]');
        if (button) {
            exportRows(button.dataset.tableExport);
        }
    });

    if (form) {
        let timer = 0;
        const reload = () => {
            clearTimeout(timer);
            state.page = 1;
            load();
        };
        form.addEventListener('input', event => {
            clearTimeout(timer);
            timer = setTimeout(reload, event.target.matches('input') ? SEARCH_DELAY : 0);
        });
        form.addEventListener('submit', event => {
            event.preventDefault();
            reload();
        });
        // The fields still hold their old values while the event runs.
        form.addEventListener('reset', () => setTimeout(reload));
    }

    load();
    return { reload: () => load() };
}


// A spreadsheet runs a cell that begins with one of these characters as a formula.
function protect(value) {
    return /^[=+\-@\t\r]/.test(value) ? `'${value}` : value;
}


function downloadCsv(title, cells) {
    // Turkish Excel expects semicolons, and the first character tells it that the file is UTF-8.
    const text = cells.map(line => line.map(value => `"${protect(value).replaceAll('"', '""')}"`).join(';')).join('\r\n');
    const address = URL.createObjectURL(new Blob(['\uFEFF', text], { type: 'text/csv;charset=utf-8' }));
    el('a', { href: address, download: `${title}.csv` }).click();
    setTimeout(() => URL.revokeObjectURL(address), 1000);
}


async function printRows(title, cells) {
    const [head, ...rows] = cells;
    const logo = el('img', { src: '/img/logo.svg', alt: 'Yurtta Yıka' });
    const dormitory = document.querySelector('[data-dormitory]')?.dataset.dormitory;
    const date = formatDate(new Date(), true);

    const sheet = el('section', { class: 'print-sheet' },
        el('header', { class: 'print-sheet__header' },
            logo,
            el('div', {}, dormitory ? el('strong', {}, dormitory) : null, el('span', {}, date))),
        el('div', { class: 'print-sheet__title' },
            el('h1', {}, title),
            el('span', {}, `${numberFormat.format(rows.length)} kayıt`)),
        el('table', { class: 'table' },
            el('thead', {}, el('tr', {}, ...head.map(text => el('th', {}, text)))),
            el('tbody', {}, ...rows.map(row => el('tr', {}, ...row.map(text => el('td', {}, text)))))));

    // The title of the page becomes the name of a saved PDF.
    const pageTitle = document.title;
    addEventListener('afterprint', () => {
        sheet.remove();
        document.title = pageTitle;
    }, { once: true });

    document.body.append(sheet);
    document.title = `${title} · Yurtta Yıka`;
    await logo.decode();
    print();
}
