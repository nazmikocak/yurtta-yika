// Draws the plan of a laundry room. The student and the manager see the same drawing; only what a machine, a table or
// an opening does when it is pressed belongs to the page.

import { el, icon } from './elements.js';

export const MACHINE_TYPES = { Washing: 'Yıkama', Drying: 'Kurutma' };
export const MACHINE_STATUSES = { Available: ['Kullanılabilir', 'success'], Faulty: ['Arızalı', 'danger'], Maintenance: ['Bakımda', 'warning'] };
export const ITEM_TYPES = { Table: 'Masa', Door: 'Kapı', Window: 'Pencere' };


/** "Y3" is read as "Yıkama 3"; a code of another form is kept as it is. */
export function getMachineName({ code, type }) {
    return `${MACHINE_TYPES[type]} ${/^[YK]\d+$/.test(code) ? code.slice(1) : code}`;
}


/** The inside of a machine; the page puts it into its own button. */
export function createMachine(machine, attributes = {}) {
    const classes = ['floor-plan__machine'];
    if (machine.type === 'Drying') {
        classes.push('floor-plan__machine--drying');
    }

    if (machine.status !== 'Available') {
        classes.push('floor-plan__machine--broken');
    }

    return el('button', { type: 'button', class: classes.join(' '), 'aria-label': getMachineName(machine), ...attributes },
        icon(machine.type === 'Drying' ? 'dryer' : 'washer'), el('span', {}, machine.code));
}


/**
 * @param layout columnCount, rowCount, machines and items, as the server sends them
 * @param drawMachine gives the element of one machine
 * @param drawItem gives the element of one table, door or window; without it they are plain drawings
 */
export function drawLayout({ columnCount, rowCount, machines, items }, drawMachine, drawItem = item => el('span', { title: ITEM_TYPES[item.type] })) {
    const columns = [...Array(columnCount).keys()];
    const findOpening = (wall, index) => items.find(item => item.wall === wall && item.wallIndex === index);

    const drawWall = (wall, index) => {
        const opening = findOpening(wall, index);
        const isSide = wall === 'Left' || wall === 'Right';
        const element = el('div', { class: `floor-plan__wall ${isSide ? 'floor-plan__wall--side' : ''}`, 'data-wall': wall, 'data-wall-index': index });
        if (opening) {
            const child = drawItem(opening);
            child.classList.add('floor-plan__opening', `floor-plan__opening--${opening.type.toLowerCase()}`);
            element.append(child);
        }

        return element;
    };

    const drawCell = (column, row) => {
        const stack = machines.filter(machine => machine.columnIndex === column && machine.rowIndex === row)
            .sort((first, second) => second.stackLevel - first.stackLevel);
        const table = items.find(item => item.type === 'Table' && item.columnIndex === column && item.rowIndex === row);
        const isEntrance = !stack.length && !table && row === rowCount - 1 && findOpening('Bottom', column)?.type === 'Door';
        const element = el('div', {
            class: `floor-plan__cell ${stack.length > 1 ? 'floor-plan__cell--stacked' : ''} ${isEntrance ? 'floor-plan__cell--entrance' : ''}`,
            'data-column': column, 'data-row': row
        }, ...stack.map(drawMachine));
        if (table) {
            const child = drawItem(table);
            child.classList.add('floor-plan__table');
            child.append('Masa');
            element.append(child);
        }

        return element;
    };

    const corner = () => el('div', { class: 'floor-plan__wall' });
    const plan = el('div', { class: 'floor-plan' },
        corner(), ...columns.map(column => drawWall('Top', column)), corner(),
        ...[...Array(rowCount).keys()].flatMap(row => [drawWall('Left', row), ...columns.map(column => drawCell(column, row)), drawWall('Right', row)]),
        corner(), ...columns.map(column => drawWall('Bottom', column)), corner());
    plan.style.setProperty('--floor-plan-columns', columnCount);
    return plan;
}
