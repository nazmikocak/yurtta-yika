// Pages with a single form: the form is sent as JSON and data-next is opened when it succeeds.

import { bindForm } from '../api.js';
import { initDormitoryPicker } from '../dormitory-picker.js';

// Long enough to read the message before the next page opens.
const NEXT_PAGE_DELAY = 1500;

initDormitoryPicker();

for (const form of document.querySelectorAll('form[data-next]')) {
    bindForm(form, { method: form.dataset.method ?? 'POST', onSuccess: async () => {
        // The button stays closed meanwhile, so the form cannot be sent twice.
        await new Promise(resolve => setTimeout(resolve, NEXT_PAGE_DELAY));
        location.assign(form.dataset.next);
    } });
}
