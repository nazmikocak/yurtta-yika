// The samples on the page: one time or machine can be chosen, nothing is saved.

for (const sample of document.querySelectorAll('[data-sample]')) {
    sample.addEventListener('click', event => {
        const selected = event.target.closest('button');
        if (!selected) {
            return;
        }

        sample.querySelectorAll('button').forEach(button => button.setAttribute('aria-pressed', String(button === selected)));
        if (sample.dataset.sample) {
            document.getElementById(sample.dataset.sample).textContent = `${selected.dataset.name} boş. 14.00 - 15.00 için seçildi.`;
        }
    });
}
