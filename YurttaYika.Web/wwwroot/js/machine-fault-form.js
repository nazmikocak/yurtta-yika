// The window that reports a fault, shared by the attendant's machines and the manager's faults.

import { api, showError } from './api.js';
import { el } from './elements.js';
import { bindModalForm } from './management.js';

const select = document.getElementById('machine-fault-create-form').elements.MachineId;


/** Buttons with data-report open the window; its value is the machine that is already chosen. */
export function bindFaultForm(table) {
    const open = bindModalForm('machine-fault-create', { method: 'POST', table });
    document.addEventListener('click', async event => {
        const button = event.target.closest('[data-report]');
        if (button && await loadMachines()) {
            open('/arizalar', { MachineId: button.dataset.report });
        }
    });
}


async function loadMachines() {
    if (select.options.length > 1) {
        return true;
    }

    try {
        const { data } = await api.get('/makineler/liste');
        for (const name of new Set(data.map(machine => machine.laundryRoomName))) {
            const machines = data.filter(machine => machine.laundryRoomName === name);
            select.append(el('optgroup', { label: name }, ...machines.map(machine => el('option', { value: machine.id }, machine.name))));
        }

        return true;
    } catch (error) {
        showError(error);
        return false;
    }
}
