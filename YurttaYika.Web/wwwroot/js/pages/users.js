import { createTable } from '../data-table.js';
import { fillSelect } from '../dormitory-picker.js';
import { avatar, badge, formatDate, iconButton } from '../elements.js';
import { runAction } from '../management.js';

const ROLES = { SuperAdmin: ['Süper Admin', 'teal'], DormitoryManager: ['Yurt Yöneticisi', 'primary'], LaundryAttendant: ['Görevli', 'orange'], Student: ['Öğrenci', 'neutral'] };
const status = row => !row.isActive ? ['Kapalı', 'danger'] : !row.hasJoined ? ['Davet Edildi', 'warning'] : !row.isEmailVerified ? ['Doğrulanmadı', 'warning'] : ['Aktif', 'success'];

fillSelect(document.getElementById('user-filters').elements.dormitoryId, '/yurtlar/liste', { pageSize: 200, sort: 'Name', direction: 'asc' });

const table = createTable('#user-table', {
    url: '/kullanicilar/liste',
    filters: '#user-filters',
    sort: 'Name',
    empty: { icon: 'users' },
    columns: [
        { title: 'Kullanıcı', sort: 'Name', value: row => row.fullName, render: row => avatar(row.fullName, row.email) },
        { title: 'Rol', sort: 'Role', value: row => ROLES[row.role][0], render: row => badge(...ROLES[row.role]) },
        { title: 'Yurt', value: row => row.dormitoryName },
        { title: 'Son Giriş', sort: 'LastLoginAt', value: row => formatDate(row.lastLoginAt, true) },
        { title: 'Durum', value: row => status(row)[0], render: row => badge(...status(row)) },
        {
            title: 'İşlemler',
            actions: row => row.role === 'SuperAdmin' ? [] : [
                row.isActive
                    ? iconButton('lock', 'Hesabı Kapat', () => runAction(table, 'put', `/kullanicilar/${row.id}/durum`, {
                        body: { isActive: false },
                        question: { title: 'Hesap Kapatılsın mı?', text: `${row.fullName} artık giriş yapamaz. Hesabı daha sonra yeniden açabilirsiniz.`, action: 'Kapat' }
                    }))
                    : iconButton('check', 'Hesabı Aç', () => runAction(table, 'put', `/kullanicilar/${row.id}/durum`, { body: { isActive: true } })),
                iconButton('trash', 'Sil', () => runAction(table, 'delete', `/kullanicilar/${row.id}`, {
                    question: { title: 'Hesap Silinsin mi?', text: `${row.fullName} hesabı ve yurt kaydı silinir. Bu işlem geri alınamaz.`, action: 'Sil' }
                }))
            ]
        }
    ]
});
