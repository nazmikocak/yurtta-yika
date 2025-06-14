import { createTable } from '../data-table.js';
import { avatar, badge, formatDate, iconButton } from '../elements.js';
import { bindModalForm, runAction } from '../management.js';

const status = row => !row.isActive ? ['Kapalı', 'danger'] : row.hasJoined ? ['Aktif', 'success'] : ['Davet Edildi', 'warning'];

const table = createTable('#attendant-table', {
    url: '/gorevliler/liste',
    filters: '#attendant-filters',
    sort: 'Name',
    empty: { icon: 'badge' },
    columns: [
        { title: 'Görevli', sort: 'Name', value: row => row.fullName, render: row => avatar(row.fullName, row.email) },
        { title: 'Kart No', sort: 'CardNumber', value: row => row.cardCode },
        { title: 'Son Giriş', sort: 'LastLoginAt', value: row => formatDate(row.lastLoginAt, true) },
        { title: 'Durum', value: row => status(row)[0], render: row => badge(...status(row)) },
        {
            title: 'İşlemler',
            actions: row => [
                ...row.hasJoined ? [] : [iconButton('mail', 'Daveti Yeniden Gönder', () => runAction(table, 'post', `/gorevliler/${row.id}/davet`))],
                iconButton('print', 'Kimlik Kartı', () => location.assign(`/gorevliler/${row.id}/kart`)),
                iconButton('edit', 'Düzenle', () => openUpdate(`/gorevliler/${row.id}`, { FirstName: row.firstName, LastName: row.lastName })),
                iconButton('trash', 'Sil', () => runAction(table, 'delete', `/gorevliler/${row.id}`, {
                    question: { title: 'Görevli Silinsin mi?', text: `${row.fullName} artık giriş yapamaz ve kimlik kartı geçersiz olur. Bu işlem geri alınamaz.`, action: 'Sil' }
                }))
            ]
        }
    ]
});

const openInvite = bindModalForm('attendant-invite', { method: 'POST', table });
const openUpdate = bindModalForm('attendant-update', { method: 'PUT', table });
document.querySelector('[data-modal-open="attendant-invite"]').addEventListener('click', () => openInvite('/gorevliler'));
