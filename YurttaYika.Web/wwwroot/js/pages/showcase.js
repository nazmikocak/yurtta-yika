import { bindForm } from '../api.js';
import { createTable } from '../data-table.js';
import { avatar, badge, iconButton } from '../elements.js';
import { createMachine, drawLayout, getMachineName } from '../layout-view.js';
import { confirmAction } from '../modal.js';
import { showToast } from '../toast.js';

const STATUSES = {
    Approved: ['Onaylı', 'success'],
    Pending: ['Bekliyor', 'warning'],
    Rejected: ['Reddedildi', 'danger']
};

bindForm(document.getElementById('showcase-form'), {});

createTable('#showcase-table', {
    url: '/tasarim/liste',
    filters: '#showcase-filters',
    sort: 'fullName',
    columns: [
        { title: 'Öğrenci', sort: 'fullName', value: row => row.fullName, render: row => avatar(row.fullName, row.email) },
        { title: 'Oda', sort: 'roomNumber', value: row => row.roomNumber },
        { title: 'Durum', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Detay', () => showToast('info', row.fullName, `Oda ${row.roomNumber}`)),
                iconButton('trash', 'Sil', async () => {
                    if (await confirmAction({ title: 'Öğrenci Silinsin mi?', text: `${row.fullName} listeden çıkarılır. Bu işlem geri alınamaz.`, action: 'Sil' })) {
                        showToast('success', 'Öğrenci Silindi', 'Bu yalnızca bir örnektir; kayıt listede kalır.');
                    }
                })
            ]
        }
    ]
});

document.getElementById('showcase-plan').append(drawLayout({
    columnCount: 5,
    rowCount: 3,
    machines: [
        { code: 'Y1', type: 'Washing', status: 'Available', columnIndex: 0, rowIndex: 0, stackLevel: 0 },
        { code: 'Y2', type: 'Washing', status: 'Faulty', columnIndex: 1, rowIndex: 0, stackLevel: 0 },
        { code: 'Y3', type: 'Washing', status: 'Available', columnIndex: 4, rowIndex: 0, stackLevel: 0 },
        { code: 'K1', type: 'Drying', status: 'Available', columnIndex: 4, rowIndex: 0, stackLevel: 1 }
    ],
    items: [
        { type: 'Table', columnIndex: 2, rowIndex: 1 },
        { type: 'Window', wall: 'Top', wallIndex: 2 },
        { type: 'Door', wall: 'Bottom', wallIndex: 1 }
    ]
}, machine => createMachine(machine, { onclick: () => showToast('info', getMachineName(machine), `Kod ${machine.code}`) })));
