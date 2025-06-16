import { api, showError } from '../api.js';
import { badge, el, formatTime, icon, iconButton, iconTile } from '../elements.js';
import { bindModalForm, runAction } from '../management.js';

const list = document.getElementById('laundry-rooms');
const empty = document.getElementById('laundry-rooms-empty');
const rooms = { reload: load };

const openCreate = bindModalForm('laundry-room-create', { method: 'POST', table: rooms });
const openUpdate = bindModalForm('laundry-room-update', { method: 'PUT', table: rooms });
document.querySelector('[data-modal-open="laundry-room-create"]').addEventListener('click', () => openCreate('/camasirhaneler'));
load();


async function load() {
    try {
        const { data } = await api.get('/camasirhaneler/liste');
        list.replaceChildren(...data.map(drawRoom));
        empty.hidden = data.length > 0;
    } catch (error) {
        showError(error, 'Liste Yüklenemedi');
    }
}


function drawRoom(room) {
    const hours = room.todayOpensAt ? `Bugün ${formatTime(room.todayOpensAt)} - ${formatTime(room.todayClosesAt)}` : 'Bugün Kapalı';
    const address = `/camasirhaneler/${room.id}`;
    const number = (value, text) => el('div', {}, el('strong', {}, String(value)), text);

    return el('section', { class: 'card' },
        el('div', { class: 'row row--between' },
            el('div', { class: 'identity' }, iconTile('washer', 'teal'),
                el('div', {}, el('h2', { class: 'identity__name' }, room.name), el('span', { class: 'identity__detail' }, hours))),
            room.isActive ? badge('Açık', 'success') : badge('Kapalı', 'danger')),
        el('div', { class: 'room-card__numbers' }, number(room.washingMachineCount, 'Yıkama'), number(room.dryingMachineCount, 'Kurutma')),
        el('div', { class: 'row' },
            el('a', { class: 'button button--small', href: `${address}/yerlesim` }, icon('swap'), 'Yerleşim'),
            el('a', { class: 'button button--secondary button--small', href: `${address}/kurallar` }, icon('clock'), 'Saatler ve Kurallar'),
            iconButton('edit', 'Düzenle', () => openUpdate(address, {
                Name: room.name, ColumnCount: room.columnCount, RowCount: room.rowCount, IsActive: room.isActive
            })),
            iconButton('trash', 'Sil', () => runAction(rooms, 'delete', address, {
                question: { title: 'Çamaşırhane Silinsin mi?', text: `${room.name} ve bütün makineleri silinir. Bu işlem geri alınamaz.`, action: 'Sil' }
            }))));
}
