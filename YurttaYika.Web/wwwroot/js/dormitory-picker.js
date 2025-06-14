// Fills the provinces, the districts of the chosen province and the dormitories of the chosen district.

import { api, showError } from './api.js';
import { el } from './elements.js';


/** Fills a list from the server; the first choice of the list stays as it is written in the page. */
export async function fillSelect(select, url, query = {}) {
    // Only the empty choice stays; an answer that comes late for an older choice is dropped.
    const request = Symbol('request');
    select.lastRequest = request;
    select.replaceChildren(select.options[0]);
    select.placeholder ??= select.options[0].textContent;
    select.options[0].textContent = select.placeholder;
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
        select.options[0].textContent = data.length ? select.placeholder : 'Kayıtlı yurt bulunmuyor';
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
        fillSelect(district, '/konum/ilceler', { cityId: city.value });
        fillSelect(dormitory, '/konum/yurtlar', { districtId: '' });
    });
    district.addEventListener('change', () => fillSelect(dormitory, '/konum/yurtlar', { districtId: district.value }));
    fillSelect(city, '/konum/iller');
}


/** Binds a province list to its district list. The returned function chooses both, for a form with a saved address. */
export function initDistrictPicker(city, district) {
    const cities = fillSelect(city, '/konum/iller');
    city.addEventListener('change', () => fillSelect(district, '/konum/ilceler', { cityId: city.value }));
    city.form.addEventListener('reset', () => fillSelect(district, '/konum/ilceler', { cityId: '' }));

    return async (cityId, districtId) => {
        await cities;
        city.value = cityId;
        await fillSelect(district, '/konum/ilceler', { cityId });
        district.value = districtId;
    };
}
