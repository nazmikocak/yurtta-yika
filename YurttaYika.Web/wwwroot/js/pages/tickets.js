import { api, showError } from '../api.js';
import { setLoading } from '../elements.js';
import { confirmAction } from '../modal.js';

document.addEventListener('click', async event => {
    const button = event.target.closest('[data-cancel]');
    if (!button || !await confirmAction({
        title: 'Randevu İptal Edilsin mi?',
        text: `${button.dataset.cancelText} randevunuz iptal edilecek ve makine diğer öğrencilere açılacak. Bu işlem geri alınamaz.`,
        action: 'İptal Et'
    })) {
        return;
    }

    const open = setLoading(button);
    try {
        await api.post(`/biletlerim/${button.dataset.cancel}/iptal`);
        location.reload();
    } catch (error) {
        showError(error);
        open();
        if (error.status === 502) {
            // The booking is cancelled; only its e-mail was not sent.
            button.remove();
        }
    }
});
