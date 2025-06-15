// The layout editor. Nothing is sent until "Kaydet": the page keeps the drawing and sends it at once.

import { api, showError } from '../api.js';
import { badge, details, el, icon, iconTile, setLoading } from '../elements.js';
import { createMachine, drawLayout, getMachineName, ITEM_TYPES, MACHINE_STATUSES, MACHINE_TYPES } from '../layout-view.js';
import { bindModalForm } from '../management.js';
import { showToast } from '../toast.js';

const DRAG_DISTANCE = 5;
const DROP_MARGIN = 30;
const CODE_LETTERS = { Washing: 'Y', Drying: 'K' };
const STEPS = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] };

const root = document.getElementById('layout-editor');
const planArea = root.querySelector('[data-plan]');
const panel = root.querySelector('[data-selected]');
const saveButton = document.getElementById('layout-save');
const address = `/camasirhaneler/${root.dataset.roomId}/yerlesim`;

// Every machine and item gets a key, because a new one has no id yet.
let layout = null;
let removedIds = [];
let selectedKey = null;
let isChanged = false;
let lastKey = 0;
let drag = null;
let wasDragged = false;

const openMachine = bindModalForm('machine-update', { method: 'PUT', table: { reload: refreshMachines } });
const isMachine = part => part.type in MACHINE_TYPES;
const isOpening = part => part.type === 'Door' || part.type === 'Window';
const getName = part => isMachine(part) ? getMachineName(part) : ITEM_TYPES[part.type];
const find = key => [...layout.machines, ...layout.items].find(part => part.key === key);
load();


async function load() {
    try {
        const { data } = await api.get(`${address}/ogeler`);
        layout = data;
        [...layout.machines, ...layout.items].forEach(part => part.key = String(++lastKey));
        removedIds = [];
        selectedKey = null;
        setChanged(false);
        draw();
    } catch (error) {
        showError(error, 'Yerleşim Yüklenemedi');
    }
}


// A machine is edited on its own; the places that are not saved yet stay as they are on the page.
async function refreshMachines() {
    try {
        const { data } = await api.get(`${address}/ogeler`);
        for (const machine of layout.machines) {
            const { columnIndex, rowIndex, stackLevel, ...rest } = data.machines.find(item => item.id === machine.id) ?? machine;
            Object.assign(machine, rest);
        }

        draw();
    } catch (error) {
        showError(error);
    }
}


function setChanged(value) {
    isChanged = value;
    saveButton.disabled = !value;
}


function getStack(column, row, except) {
    return layout.machines.filter(machine => machine !== except && machine.columnIndex === column && machine.rowIndex === row)
        .sort((first, second) => first.stackLevel - second.stackLevel);
}


function canPlace(part, spot) {
    if (isOpening(part)) {
        return Boolean(spot.wall) && !layout.items.some(item => item !== part && item.wall === spot.wall && item.wallIndex === spot.wallIndex);
    }

    if (spot.wall || layout.items.some(item => item !== part && item.type === 'Table' && item.columnIndex === spot.columnIndex && item.rowIndex === spot.rowIndex)) {
        return false;
    }

    return getStack(spot.columnIndex, spot.rowIndex, part).length < (isMachine(part) ? 2 : 1);
}


// The machine that stays behind comes down to the floor.
function closeGap(column, row, except) {
    getStack(column, row, except).forEach((machine, level) => machine.stackLevel = level);
}


function place(part, spot) {
    if (isMachine(part)) {
        const isSame = part.columnIndex === spot.columnIndex && part.rowIndex === spot.rowIndex;
        if (isSame) {
            return;
        }

        const { columnIndex, rowIndex } = part;
        part.stackLevel = getStack(spot.columnIndex, spot.rowIndex, part).length;
        Object.assign(part, spot);
        if (columnIndex !== undefined) {
            closeGap(columnIndex, rowIndex, part);
        }
    } else {
        Object.assign(part, spot);
    }

    setChanged(true);
}


function add(type, spot) {
    const part = { key: String(++lastKey), type };
    if (type in MACHINE_TYPES) {
        let number = 1;
        while (layout.machines.some(machine => machine.code === CODE_LETTERS[type] + number)) {
            number++;
        }

        Object.assign(part, { id: null, code: CODE_LETTERS[type] + number, status: 'Available' });
    }

    const target = spot ?? findFreeSpot(part);
    if (!target) {
        showToast('warning', 'Boş Yer Yok', 'Önce bir ögeyi silin veya çamaşırhanenin boyutunu büyütün.');
        return;
    }

    place(part, target);
    (isMachine(part) ? layout.machines : layout.items).push(part);
    selectedKey = part.key;
    draw({ focus: true });
}


function remove(part) {
    if (isMachine(part)) {
        layout.machines = layout.machines.filter(machine => machine !== part);
        closeGap(part.columnIndex, part.rowIndex);
        if (part.id) {
            removedIds.push(part.id);
        }
    } else {
        layout.items = layout.items.filter(item => item !== part);
    }

    selectedKey = null;
    setChanged(true);
    draw();
}


function getCells() {
    return Array.from({ length: layout.rowCount * layout.columnCount }, (_, index) => ({
        columnIndex: index % layout.columnCount, rowIndex: Math.floor(index / layout.columnCount)
    }));
}


// The wall squares in the order of walking around the room.
function getWallSpots() {
    const row = (wall, length) => Array.from({ length }, (_, wallIndex) => ({ wall, wallIndex }));
    return [...row('Top', layout.columnCount), ...row('Right', layout.rowCount),
        ...row('Bottom', layout.columnCount).reverse(), ...row('Left', layout.rowCount).reverse()];
}


function findFreeSpot(part) {
    if (isOpening(part)) {
        return getWallSpots().find(spot => canPlace(part, spot));
    }

    const free = getCells().filter(spot => canPlace(part, spot));
    return free.find(spot => getStack(spot.columnIndex, spot.rowIndex).length === 0) ?? free[0];
}


function moveByKey(part, key) {
    const [x, y] = STEPS[key];
    if (isOpening(part)) {
        // The walls are walked clockwise, so the lower and the left wall run against the arrows.
        const step = { Top: x, Right: y, Bottom: -x, Left: -y }[part.wall];
        if (step === 0) {
            return;
        }

        const spots = getWallSpots();
        let index = spots.findIndex(spot => spot.wall === part.wall && spot.wallIndex === part.wallIndex);
        for (let count = 0; count < spots.length; count++) {
            index = (index + step + spots.length) % spots.length;
            if (canPlace(part, spots[index])) {
                place(part, spots[index]);
                break;
            }
        }
    } else {
        let columnIndex = part.columnIndex + x;
        let rowIndex = part.rowIndex + y;
        while (columnIndex >= 0 && columnIndex < layout.columnCount && rowIndex >= 0 && rowIndex < layout.rowCount) {
            if (canPlace(part, { columnIndex, rowIndex })) {
                place(part, { columnIndex, rowIndex });
                break;
            }

            columnIndex += x;
            rowIndex += y;
        }
    }

    draw({ focus: true });
}


function draw({ focus = false } = {}) {
    const mark = part => ({ 'data-key': part.key, 'aria-pressed': String(part.key === selectedKey) });
    planArea.replaceChildren(drawLayout(layout,
        machine => createMachine(machine, mark(machine)),
        item => el('button', { type: 'button', 'aria-label': ITEM_TYPES[item.type], ...mark(item) })));
    drawPanel();
    if (focus) {
        planArea.querySelector(`[data-key="${selectedKey}"]`)?.focus({ preventScroll: true });
    }
}


function drawPanel() {
    const part = selectedKey && find(selectedKey);
    if (!part) {
        panel.replaceChildren(el('h2', {}, 'Seçili Öge'), el('p', { class: 'muted' }, 'Ayrıntılarını görmek için yerleşimden bir öge seçin.'));
        return;
    }

    const action = (text, iconName, onclick, variant = 'secondary') =>
        el('button', { type: 'button', class: `button button--${variant} button--small button--wide`, onclick }, icon(iconName), text);
    const head = (iconName, tone, detail) => el('div', { class: 'identity' }, iconTile(iconName, tone),
        el('div', {}, el('h2', { class: 'identity__name' }, getName(part)), detail));

    if (!isMachine(part)) {
        panel.replaceChildren(
            head(part.type.toLowerCase(), part.type === 'Door' ? 'orange' : 'primary', el('span', { class: 'identity__detail' }, isOpening(part) ? 'Duvar Üzerinde' : 'Zeminde')),
            action('Sil', 'trash', () => remove(part), 'danger'));
        return;
    }

    const stack = getStack(part.columnIndex, part.rowIndex);
    const isStacked = stack.length > 1;
    panel.replaceChildren(...[
        head(part.type === 'Drying' ? 'dryer' : 'washer', part.type === 'Drying' ? 'orange' : 'primary', badge(...MACHINE_STATUSES[part.status])),
        details(['Kod', part.code], ['Konum', !isStacked ? 'Zeminde' : part.stackLevel === 0 ? 'Altta' : 'Üstte'],
            ...part.brandModel ? [['Marka ve Model', part.brandModel, true]] : [], ...part.note ? [['Not', part.note, true]] : []),
        part.id
            ? action('Düzenle', 'edit', () => openMachine(`/makineler/${part.id}`, {
                Code: part.code, Type: part.type, Status: part.status, BrandModel: part.brandModel, CapacityKg: part.capacityKg, Note: part.note
            }))
            : el('p', { class: 'muted' }, 'Yerleşimi kaydettikten sonra makinenin ayrıntılarını düzenleyebilirsiniz.'),
        isStacked
            ? action('Alt ve Üstü Değiştir', 'swap', () => {
                stack.forEach(machine => machine.stackLevel = 1 - machine.stackLevel);
                setChanged(true);
                draw();
            })
            : null,
        action('Sil', 'trash', () => remove(part), 'danger')
    ].filter(Boolean));
}


/** The square under the pointer; an opening goes to the nearest free piece of wall. */
function findTarget(x, y) {
    const area = planArea.getBoundingClientRect();
    if (x < area.left - DROP_MARGIN || x > area.right + DROP_MARGIN || y < area.top - DROP_MARGIN || y > area.bottom + DROP_MARGIN) {
        return null;
    }

    if (isOpening(drag.part)) {
        const distance = element => {
            const box = element.getBoundingClientRect();
            return Math.hypot(box.x + box.width / 2 - x, box.y + box.height / 2 - y);
        };
        const free = [...planArea.querySelectorAll('[data-wall]')]
            .map(element => ({ element, spot: { wall: element.dataset.wall, wallIndex: Number(element.dataset.wallIndex) } }))
            .filter(({ spot }) => canPlace(drag.part, spot));
        return free.sort((first, second) => distance(first.element) - distance(second.element))[0] ?? null;
    }

    const element = document.elementFromPoint(x, y)?.closest('[data-column]');
    const spot = element && { columnIndex: Number(element.dataset.column), rowIndex: Number(element.dataset.row) };
    return spot && canPlace(drag.part, spot) ? { element, spot } : null;
}


function markTarget(element) {
    planArea.querySelector('.is-target')?.classList.remove('is-target');
    element?.classList.add('is-target');
}


root.addEventListener('pointerdown', event => {
    const source = event.target.closest('[data-new], [data-key]');
    wasDragged = false;
    if (!source || !layout || event.button !== 0) {
        return;
    }

    const part = source.dataset.new ? { type: source.dataset.new } : find(source.dataset.key);
    drag = { part, isNew: Boolean(source.dataset.new), x: event.clientX, y: event.clientY, ghost: null };
});

addEventListener('pointermove', event => {
    if (!drag) {
        return;
    }

    if (!drag.ghost) {
        if (Math.hypot(event.clientX - drag.x, event.clientY - drag.y) < DRAG_DISTANCE) {
            return;
        }

        wasDragged = true;
        drag.ghost = el('div', { class: 'layout-editor__ghost' }, drag.isNew ? { ...MACHINE_TYPES, ...ITEM_TYPES }[drag.part.type] : getName(drag.part));
        document.body.append(drag.ghost);
    }

    drag.ghost.style.left = `${event.clientX}px`;
    drag.ghost.style.top = `${event.clientY}px`;
    markTarget(findTarget(event.clientX, event.clientY)?.element);
});

for (const name of ['pointerup', 'pointercancel']) {
    addEventListener(name, event => {
        if (!drag) {
            return;
        }

        const { part, isNew, ghost } = drag;
        const target = ghost && name === 'pointerup' ? findTarget(event.clientX, event.clientY) : null;
        drag = null;
        ghost?.remove();
        markTarget(null);
        if (target && isNew) {
            add(part.type, target.spot);
        } else if (target) {
            place(part, target.spot);
            selectedKey = part.key;
            draw({ focus: true });
        } else if (ghost && name === 'pointerup') {
            showToast('warning', 'Buraya Yerleştirilemez', isOpening(part)
                ? 'Kapı ve pencereyi duvarın boş bir yerine bırakın.'
                : 'Boş bir kare veya tek makine bulunan bir kare seçin.');
        }
    });
}

// A press without a move, also from the keyboard: selects a part or adds a new one to the first free place.
root.addEventListener('click', event => {
    const source = event.target.closest('[data-new], [data-key]');
    if (!source || wasDragged && event.detail > 0) {
        return;
    }

    if (source.dataset.new) {
        add(source.dataset.new);
    } else {
        selectedKey = source.dataset.key;
        draw({ focus: true });
    }
});

planArea.addEventListener('keydown', event => {
    const key = event.target.closest('[data-key]')?.dataset.key;
    if (!key) {
        return;
    }

    if (event.key in STEPS) {
        event.preventDefault();
        selectedKey = key;
        moveByKey(find(key), event.key);
    } else if (event.key === 'Delete') {
        remove(find(key));
    }
});

saveButton.addEventListener('click', async () => {
    const open = setLoading(saveButton);
    let isSaved = false;
    try {
        const result = await api.put(address, {
            machines: layout.machines.map(({ id, code, type, columnIndex, rowIndex, stackLevel }) => ({ id, code, type, columnIndex, rowIndex, stackLevel })),
            items: layout.items.map(({ type, columnIndex, rowIndex, wall, wallIndex }) => ({ type, columnIndex, rowIndex, wall, wallIndex })),
            removedMachineIds: removedIds
        });
        showToast('success', 'İşlem Tamamlandı', result.meta.message);
        isSaved = true;
    } catch (error) {
        // 502: the drawing is saved, only an e-mail could not be sent.
        isSaved = error.status === 502;
        showError(error);
    }

    open();
    if (isSaved) {
        await load();
    }
});

addEventListener('beforeunload', event => {
    if (isChanged) {
        event.preventDefault();
    }
});
