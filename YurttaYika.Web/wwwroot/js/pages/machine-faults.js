import { createTable } from '../data-table.js';
import { avatar, badge, details, el, formatDate, iconButton } from '../elements.js';
import { bindFaultForm } from '../machine-fault-form.js';
import { runAction, showDetail } from '../management.js';
import { closeModal } from '../modal.js';

const STATUSES = { Open: ['Açık', 'danger'], InService: ['Serviste', 'warning'], Resolved: ['Giderildi', 'success'] };
const PROBLEMS = { NotHeating: 'Isıtmıyor', NotTakingWater: 'Su Almıyor', NotDraining: 'Suyu Boşaltmıyor', DoorStuck: 'Kapağı Açılmıyor', Other: 'Diğer' };

const table = createTable('#machine-fault-table', {
    url: '/arizalar/liste',
    filters: '#machine-fault-filters',
    empty: { icon: 'tool' },
    columns: [
        { title: 'Makine', sort: 'Machine', value: row => row.machineName, render: row => avatar(row.machineName, row.laundryRoomName) },
        { title: 'Sorun', value: row => PROBLEMS[row.problem] },
        { title: 'Bildiren', value: row => row.reporterName },
        { title: 'Tarih', sort: 'CreatedAt', value: row => formatDate(row.createdAt, true) },
        { title: 'Durum', sort: 'Status', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Detay', () => show(row.id)),
                ...row.status === 'Open' ? [iconButton('tool', 'Serviste Olarak İşaretle', () => sendToService(row))] : [],
                ...row.status === 'Resolved' ? [] : [iconButton('check', 'Giderildi', () => resolve(row))]
            ]
        }
    ]
});
bindFaultForm(table);


function sendToService(row) {
    return runAction(table, 'put', `/arizalar/${row.id}`, { body: { status: 'InService' } });
}


function resolve(row) {
    return runAction(table, 'put', `/arizalar/${row.id}`, {
        body: { status: 'Resolved' },
        question: { title: 'Arıza Giderildi mi?', text: `${row.machineName} yeniden randevuya açılacak.`, action: 'Giderildi', danger: false }
    });
}


function show(id) {
    const button = (text, secondary, action) => el('button', { type: 'button', class: secondary ? 'button button--secondary' : 'button', onclick: () => {
        closeModal('machine-fault-detail');
        action();
    } }, text);

    showDetail('machine-fault-detail', `/arizalar/${id}`, row => ({
        title: row.machineName,
        body: [
            el('div', { class: 'row' }, badge(...STATUSES[row.status])),
            details(['Çamaşırhane', row.laundryRoomName], ['Sorun', PROBLEMS[row.problem]], ['Bildiren', row.reporterName],
                ['Bildirim Tarihi', formatDate(row.createdAt, true)], ['Açıklama', row.description, true],
                ...row.resolvedAt ? [['Giderilme Tarihi', formatDate(row.resolvedAt, true), true]] : [])
        ],
        actions: row.status === 'Resolved' ? [] : [
            ...row.status === 'Open' ? [button('Serviste', true, () => sendToService(row))] : [],
            button('Giderildi', false, () => resolve(row))
        ]
    }));
}
