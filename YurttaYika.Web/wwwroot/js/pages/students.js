import { createTable } from '../data-table.js';
import { avatar, badge, details, el, formatDate, iconButton } from '../elements.js';
import { bindModalForm, runAction, showDetail, withStats } from '../management.js';
import { closeModal } from '../modal.js';

const STATUSES = { Pending: ['Bekliyor', 'warning'], Approved: ['Onaylı', 'success'], Blocked: ['Engelli', 'danger'] };

const table = withStats(createTable('#student-table', {
    url: '/ogrenciler/liste',
    filters: '#student-filters',
    empty: { icon: 'users' },
    columns: [
        { title: 'Öğrenci', sort: 'Name', value: row => row.fullName, render: row => avatar(row.fullName, row.email) },
        { title: 'Oda', sort: 'RoomNumber', value: row => row.roomNumber, render: row => row.requestedRoomNumber
            ? el('span', { class: 'row' }, row.roomNumber, badge(`Talep: ${row.requestedRoomNumber}`, 'warning')) : null },
        { title: 'Kayıt Tarihi', sort: 'CreatedAt', value: row => formatDate(row.appliedAt) },
        { title: 'Bu Ayki Randevu', sort: 'MonthlyAppointmentCount', value: row => row.monthlyAppointmentCount },
        { title: 'Durum', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => row.status === 'Pending'
                ? [
                    iconButton('check', 'Onayla', () => approve(row)),
                    iconButton('close', 'Reddet', () => openReject(`/ogrenciler/${row.id}/reddet`)),
                    iconButton('eye', 'Detay', () => show(row.id))
                ]
                : [
                    iconButton('eye', 'Detay', () => show(row.id)),
                    iconButton('edit', 'Oda Numarası', () => editRoom(row)),
                    iconButton('trash', 'Yurttan Çıkar', () => runAction(table, 'delete', `/ogrenciler/${row.id}`, {
                        question: { title: 'Öğrenci Çıkarılsın mı?', text: `${row.fullName} artık bu yurtta randevu alamaz. Hesabı silinmez, yeniden başvurabilir.`, action: 'Çıkar' }
                    }))
                ]
        }
    ]
}), '/ogrenciler/istatistik');

const openReject = bindModalForm('student-reject', { method: 'POST', table });
const openRoom = bindModalForm('student-room', { method: 'PUT', table });


function approve(row) {
    return runAction(table, 'post', `/ogrenciler/${row.id}/onayla`);
}


function editRoom(row) {
    document.querySelector('[data-room-request]').hidden = !row.requestedRoomNumber;
    openRoom(`/ogrenciler/${row.id}/oda`, { RoomNumber: row.requestedRoomNumber ?? row.roomNumber });
}


function show(id) {
    const button = (text, secondary, action) => el('button', { type: 'button', class: secondary ? 'button button--secondary' : 'button', onclick: () => {
        closeModal('student-detail');
        action();
    } }, text);

    showDetail('student-detail', `/ogrenciler/${id}`, row => ({
        title: row.fullName,
        body: [
            el('div', { class: 'row' }, badge(...STATUSES[row.status]), row.isEmailVerified ? badge('E-posta Doğrulandı', 'primary') : badge('E-posta Doğrulanmadı', 'warning')),
            details(['E-posta', row.email, true], ['Oda', row.roomNumber], ['T.C. Kimlik No', row.nationalIdLastTwo ? `*********${row.nationalIdLastTwo}` : null],
                ['Kayıt Tarihi', formatDate(row.appliedAt)], ['Onaylayan', row.reviewerName],
                ...row.requestedRoomNumber ? [['Talep Edilen Oda', row.requestedRoomNumber, true]] : [],
                ...row.blockedUntil ? [['Randevu Engeli', `${formatDate(row.blockedUntil, true)} tarihine kadar`, true]] : [],
                ['Toplam Randevu', row.totalAppointmentCount], ['Tamamlanan', row.completedAppointmentCount], ['Gelinmeyen', row.noShowCount, true])
        ],
        actions: row.status === 'Pending'
            ? [button('Reddet', true, () => openReject(`/ogrenciler/${row.id}/reddet`)), button('Onayla', false, () => approve(row))]
            : [button('Oda Numarası', false, () => editRoom(row))]
    }));
}
