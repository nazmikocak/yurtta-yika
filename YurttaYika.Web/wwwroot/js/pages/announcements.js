import { createTable } from '../data-table.js';
import { badge, details, el, formatDate, iconButton } from '../elements.js';
import { bindModalForm, runAction, showDetail } from '../management.js';
import { closeModal } from '../modal.js';

const STATUSES = { Planned: ['Planlandı', 'warning'], Published: ['Yayında', 'success'], Ended: ['Bitti', 'neutral'] };
const WEEK = 7 * 24 * 60 * 60 * 1000;

const table = createTable('#announcement-table', {
    url: '/duyurular/liste',
    filters: '#announcement-filters',
    empty: { icon: 'bell' },
    columns: [
        { title: 'Başlık', value: row => row.title },
        { title: 'Başlangıç', value: row => formatDate(row.startsAt, true) },
        { title: 'Bitiş', value: row => formatDate(row.endsAt, true) },
        { title: 'Okunma', value: row => `${row.readCount} / ${row.audienceCount}` },
        { title: 'Durum', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Detay', () => show(row.id)),
                iconButton('edit', 'Düzenle', () => edit(row)),
                iconButton('trash', 'Sil', () => runAction(table, 'delete', `/duyurular/${row.id}`, {
                    question: { title: 'Duyuru Silinsin mi?', text: `${row.title} bildirimlerden de kaldırılır. Bu işlem geri alınamaz.`, action: 'Sil' }
                }))
            ]
        }
    ]
});
const openCreate = bindModalForm('announcement-create', { method: 'POST', table });
const openUpdate = bindModalForm('announcement-update', { method: 'PUT', table });

document.getElementById('announcement-add').addEventListener('click', () =>
    openCreate('/duyurular', { StartsAt: toTurkeyInput(Date.now()), EndsAt: toTurkeyInput(Date.now() + WEEK) }));


/** The value of a datetime-local field in the time of Turkey, wherever the browser is. */
function toTurkeyInput(time) {
    return new Date(time).toLocaleString('sv-SE', { timeZone: 'Europe/Istanbul' }).slice(0, 16).replace(' ', 'T');
}


function edit(row) {
    openUpdate(`/duyurular/${row.id}`, { Title: row.title, Body: row.body, StartsAt: row.startsAt.slice(0, 16), EndsAt: row.endsAt.slice(0, 16) });
}


function show(id) {
    showDetail('announcement-detail', `/duyurular/${id}`, row => ({
        title: row.title,
        body: [
            el('div', { class: 'row' }, badge(...STATUSES[row.status])),
            el('p', { class: 'message-text' }, row.body),
            details(['Başlangıç', formatDate(row.startsAt, true)], ['Bitiş', formatDate(row.endsAt, true)],
                ['Okunma', `${row.readCount} / ${row.audienceCount}`], ['E-posta ile Gönderim', row.sendsEmail ? 'Evet' : 'Hayır'])
        ],
        actions: [el('button', { type: 'button', class: 'button', onclick: () => {
            closeModal('announcement-detail');
            edit(row);
        } }, 'Düzenle')]
    }));
}
