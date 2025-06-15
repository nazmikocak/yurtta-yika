import { api, bindForm, showError } from '../api.js';
import { el, formatDate, iconButton } from '../elements.js';
import { bindModalForm, runAction } from '../management.js';

const address = `/camasirhaneler/${document.getElementById('laundry-room-rules').dataset.roomId}`;
const list = document.getElementById('closures');
const empty = document.getElementById('closures-empty');
const closures = { reload: load };

bindForm(document.getElementById('rules-form'), { method: 'PUT', url: `${address}/kurallar` });
for (const group of document.querySelectorAll('[data-opening-hours]')) {
    const toggle = group.querySelector('[role="switch"]');
    const update = () => group.querySelectorAll('[type="time"]').forEach(input => input.disabled = !toggle.checked);
    toggle.addEventListener('change', update);
    update();
}

const openCreate = bindModalForm('closure-create', { method: 'POST', table: closures });
document.querySelector('[data-modal-open="closure-create"]').addEventListener('click', () => openCreate(`${address}/kapali-gunler`));
load();


async function load() {
    try {
        const { data } = await api.get(`${address}/kapali-gunler`);
        list.replaceChildren(...data.map(closure => el('div', { class: 'list-item' },
            el('div', {}, el('strong', {}, formatDate(closure.closedOn)), el('div', { class: 'muted' }, closure.reason)),
            iconButton('trash', 'Sil', () => runAction(closures, 'delete', `${address}/kapali-gunler/${closure.id}`, {
                question: { title: 'Gün Yeniden Açılsın mı?', text: `Öğrenciler ${formatDate(closure.closedOn)} için yeniden randevu alabilir.`, action: 'Aç' }
            })))));
        empty.hidden = data.length > 0;
    } catch (error) {
        showError(error, 'Kapalı Günler Yüklenemedi');
    }
}
