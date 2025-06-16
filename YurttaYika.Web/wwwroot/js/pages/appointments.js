import { APPOINTMENT_STATUSES, getFullName, getHours, getRoom, showAppointment } from '../appointment-detail.js';
import { createTable } from '../data-table.js';
import { fillSelect } from '../dormitory-picker.js';
import { avatar, badge, el, formatDate, iconButton } from '../elements.js';
import { runAction } from '../management.js';
import { closeModal } from '../modal.js';

fillSelect(document.getElementById('appointment-filters').elements.laundryRoomId, '/camasirhaneler/liste');

const table = createTable('#appointment-table', {
    url: '/randevular/liste',
    filters: '#appointment-filters',
    sort: 'StartsAt',
    empty: { icon: 'calendar' },
    columns: [
        { title: 'Öğrenci', sort: 'Student', value: getFullName, render: row => avatar(getFullName(row), getRoom(row)) },
        { title: 'Makine', sort: 'Machine', value: row => row.machineName },
        { title: 'Çamaşırhane', value: row => row.laundryRoomName },
        { title: 'Tarih', sort: 'StartsAt', value: row => `${formatDate(row.startsAt)}, ${getHours(row)}` },
        { title: 'Durum', sort: 'Status', value: row => APPOINTMENT_STATUSES[row.status][0], render: row => badge(...APPOINTMENT_STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Detay', () => show(row.id)),
                ...row.status === 'Booked' ? [iconButton('trash', 'İptal Et', () => cancel(row))] : []
            ]
        }
    ]
});


function cancel(row) {
    return runAction(table, 'post', `/randevular/${row.id}/iptal`, {
        question: {
            title: 'Randevu İptal Edilsin mi?',
            text: `${getFullName(row)} adlı öğrencinin ${formatDate(row.startsAt)}, ${getHours(row)} randevusu iptal edilecek ve öğrenciye e-posta gönderilecek.`,
            action: 'İptal Et'
        }
    });
}


function show(id) {
    showAppointment(id, row => row.status === 'Booked'
        ? [el('button', { type: 'button', class: 'button button--danger', onclick: () => {
            closeModal('appointment-detail');
            cancel(row);
        } }, 'İptal Et')]
        : []);
}
