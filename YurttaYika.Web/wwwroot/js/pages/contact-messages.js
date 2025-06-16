import { api, showError } from '../api.js';
import { createTable } from '../data-table.js';
import { avatar, badge, details, el, formatDate, iconButton } from '../elements.js';
import { runAction, showDetail } from '../management.js';

const TOPICS = { NewDormitory: ['Yurt Ekletme', 'primary'], Account: ['Hesap Sorunu', 'teal'], Bug: ['Hata Bildirimi', 'danger'], Other: ['Diğer', 'neutral'] };

const table = createTable('#contact-message-table', {
    url: '/mesajlar/liste',
    filters: '#contact-message-filters',
    empty: { icon: 'message' },
    columns: [
        { title: 'Gönderen', value: row => row.fullName, render: row => avatar(row.fullName, row.email) },
        { title: 'Konu', value: row => TOPICS[row.topic][0], render: row => badge(...TOPICS[row.topic]) },
        { title: 'Tarih', value: row => formatDate(row.createdAt, true) },
        { title: 'Durum', value: row => row.isRead ? 'Okundu' : 'Okunmadı', render: row => row.isRead ? badge('Okundu') : badge('Okunmadı', 'warning') },
        {
            title: 'İşlemler',
            actions: row => [
                iconButton('eye', 'Oku', () => show(row)),
                ...row.isRead ? [iconButton('mail', 'Okunmadı Olarak İşaretle', () => runAction(table, 'put', `/mesajlar/${row.id}`, { body: { isRead: false } }))] : [],
                iconButton('trash', 'Sil', () => runAction(table, 'delete', `/mesajlar/${row.id}`, {
                    question: { title: 'Mesaj Silinsin mi?', text: `${row.fullName} tarafından gönderilen mesaj silinir. Bu işlem geri alınamaz.`, action: 'Sil' }
                }))
            ]
        }
    ]
});


async function show(row) {
    await showDetail('contact-message-detail', `/mesajlar/${row.id}`, message => ({
        title: message.fullName,
        body: [
            el('div', { class: 'row' }, badge(...TOPICS[message.topic])),
            el('p', { class: 'message-text' }, message.message),
            details(['E-posta', message.email, true], ...message.dormitoryName ? [['Yurt', message.dormitoryName], ['İl ve İlçe', message.location]] : [],
                ['Tarih', formatDate(message.createdAt, true), true])
        ],
        actions: [el('a', { class: 'button', href: `mailto:${encodeURIComponent(message.email)}?subject=${encodeURIComponent('Yurtta Yıka: Mesajınız Hakkında')}` }, 'Yanıtla')]
    }));

    if (!row.isRead) {
        try {
            await api.put(`/mesajlar/${row.id}`, { isRead: true });
            table.reload();
        } catch (error) {
            showError(error);
        }
    }
}
