// The bell: shows the announcements and marks them as read when the list is opened.

import { api, ApiError } from './api.js';
import { el, formatDate } from './elements.js';


export async function initNotifications() {
    const menu = document.querySelector('[data-notifications]');
    if (!menu) {
        return;
    }

    let items;
    try {
        items = (await api.get('/duyurular/bildirimler')).data;
    } catch (error) {
        if (error instanceof ApiError) {
            // The page works without the bell, so its failure is not shown.
            return;
        }

        throw error;
    }

    if (items.length === 0) {
        return;
    }

    menu.querySelector('[data-notification-list]').replaceChildren(...items.map(item =>
        el('article', { class: item.isRead ? 'announcement' : 'announcement announcement--unread' },
            el('strong', {}, item.title),
            el('span', {}, item.body),
            el('small', {}, `${item.dormitoryName ?? 'Yurtta Yıka'}, ${formatDate(item.startsAt, true)}`))));

    const unreadCount = items.filter(item => !item.isRead).length;
    if (unreadCount === 0) {
        return;
    }

    const button = menu.querySelector(':scope > button');
    const count = el('span', { class: 'icon-button__count', 'aria-hidden': 'true' }, String(unreadCount));
    button.setAttribute('aria-label', `Duyurular, ${unreadCount} yeni`);
    button.append(count);
    button.addEventListener('click', async () => {
        try {
            await api.post('/duyurular/bildirimler/okundu');
            count.remove();
            button.setAttribute('aria-label', 'Duyurular');
        } catch (error) {
            if (!(error instanceof ApiError)) {
                throw error;
            }
        }
    }, { once: true });
}
