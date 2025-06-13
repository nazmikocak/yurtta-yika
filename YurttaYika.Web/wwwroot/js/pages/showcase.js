import { bindForm } from '../api.js';
import { createTable } from '../data-table.js';
import { avatar, badge, iconButton } from '../elements.js';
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
