// Fills the provinces, the districts of the chosen province and the dormitories of the chosen district.

import { api, showError } from './api.js';
import { el } from './elements.js';


async function fill(select, url, query = {}) {
    // Only the empty choice stays; an answer that comes late for an older choice is dropped.
    const request = Symbol('request');
    select.lastRequest = request;
    select.replaceChildren(select.options[0]);
    select.options[0].textContent = 'Seçiniz';
    select.value = '';
    select.disabled = true;
    if (Object.values(query).includes('')) {
        return;
    }

    try {
        const { data } = await api.get(url, query);
        if (select.lastRequest !== request) {
            return;
        }

        select.append(...data.map(item => el('option', { value: item.id }, item.name)));
        select.options[0].textContent = data.length ? 'Seçiniz' : 'Kayıtlı yurt bulunmuyor';
        select.disabled = false;
    } catch (error) {
        showError(error);
    }
}


export function initDormitoryPicker() {
    const form = document.querySelector('[data-dormitory-picker]')?.closest('form');
    if (!form) {
        return;
    }

    const { city, district, DormitoryId: dormitory } = form.elements;
    city.addEventListener('change', () => {
        fill(district, '/konum/ilceler', { cityId: city.value });
        fill(dormitory, '/konum/yurtlar', { districtId: '' });
    });
    district.addEventListener('change', () => fill(dormitory, '/konum/yurtlar', { districtId: district.value }));
    fill(city, '/konum/iller');
}
