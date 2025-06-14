import { createTable } from '../data-table.js';
import { initDistrictPicker } from '../dormitory-picker.js';
import { avatar, badge, details, el, formatDate, iconButton, iconTile } from '../elements.js';
import { bindModalForm, runAction, showDetail, withStats } from '../management.js';
import { closeModal } from '../modal.js';

const STATUSES = { Active: ['Aktif', 'success'], Setup: ['Kurulumda', 'warning'], Passive: ['Pasif', 'neutral'] };
const managerText = row => !row.manager ? 'Atanmadı' : row.manager.hasJoined ? row.manager.fullName : 'Davet Edildi';

const table = withStats(createTable('#dormitory-table', {
    url: '/yurtlar/liste',
    filters: '#dormitory-filters',
    sort: 'Name',
    empty: { icon: 'building' },
    columns: [
        { title: 'Yurt', sort: 'Name', value: row => row.name, render: row => el('span', { class: 'identity' }, iconTile('building'),
            el('span', {}, el('span', { class: 'identity__name' }, row.name), el('span', { class: 'identity__detail' }, `${row.cityName}, ${row.districtName}`))) },
        { title: 'Yönetici', value: managerText, render: row => row.manager?.hasJoined ? row.manager.fullName : badge(managerText(row), row.manager ? 'warning' : 'danger') },
        { title: 'Öğrenci', sort: 'StudentCount', value: row => row.studentCount },
        { title: 'Makine', sort: 'MachineCount', value: row => row.machineCount },
        { title: 'Durum', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Detay', () => show(row.id)),
                iconButton('edit', 'Düzenle', () => edit(row)),
                iconButton('trash', 'Sil', () => runAction(table, 'delete', `/yurtlar/${row.id}`, {
                    question: { title: 'Yurt Silinsin mi?', text: `${row.name} ve varsa yöneticisinin hesabı silinir. Bu işlem geri alınamaz.`, action: 'Sil' }
                }))
            ]
        }
    ]
}), '/yurtlar/istatistik');

const openCreate = bindModalForm('dormitory-create', { method: 'POST', table });
const openUpdate = bindModalForm('dormitory-update', { method: 'PUT', table });
const openManager = bindModalForm('manager-invite', { method: 'POST', table });
document.querySelector('[data-modal-open="dormitory-create"]').addEventListener('click', () => openCreate('/yurtlar'));

const filters = document.getElementById('dormitory-filters').elements;
initDistrictPicker(filters.cityId, filters.districtId);
const createForm = document.getElementById('dormitory-create-form').elements;
initDistrictPicker(createForm.cityId, createForm.DistrictId);
const updateForm = document.getElementById('dormitory-update-form').elements;
const chooseDistrict = initDistrictPicker(updateForm.cityId, updateForm.DistrictId);

for (const input of [createForm.CardPrefix, updateForm.CardPrefix]) {
    input.addEventListener('input', () => input.value = input.value.toUpperCase());
}


async function edit(row) {
    await chooseDistrict(row.cityId, row.districtId);
    openUpdate(`/yurtlar/${row.id}`, { Name: row.name, Address: row.address, CardPrefix: row.cardPrefix, Status: row.status });
}


function show(id) {
    showDetail('dormitory-detail', `/yurtlar/${id}`, row => ({
        title: row.name,
        body: [
            el('div', { class: 'row' }, badge(...STATUSES[row.status])),
            details(['Öğrenci', row.studentCount], ['Çamaşırhane', row.laundryRoomCount], ['Makine', row.machineCount], ['Kart Kodu', row.cardPrefix],
                ['Adres', `${row.address}, ${row.districtName}, ${row.cityName}`, true], ['Kayıt Tarihi', formatDate(row.createdAt), true]),
            el('h3', {}, 'Yurt Yöneticisi'),
            el('div', { class: 'row row--between' },
                row.manager ? avatar(row.manager.fullName, row.manager.email) : badge('Atanmadı', 'danger'),
                row.manager && !row.manager.hasJoined
                    ? el('button', { type: 'button', class: 'button button--secondary button--small', onclick: () => runAction(table, 'post', `/yurtlar/${row.id}/yonetici/davet`) }, 'Daveti Yeniden Gönder')
                    : null)
        ],
        actions: [
            el('button', { type: 'button', class: 'button button--secondary', onclick: () => {
                closeModal('dormitory-detail');
                openManager(`/yurtlar/${row.id}/yonetici`);
            } }, row.manager ? 'Yöneticiyi Değiştir' : 'Yönetici Davet Et'),
            el('button', { type: 'button', class: 'button', onclick: () => {
                closeModal('dormitory-detail');
                edit(row);
            } }, 'Düzenle')
        ]
    }));
}
