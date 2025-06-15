import { api, showError } from '../api.js';
import { el, formatClock, formatDate, setLoading } from '../elements.js';
import { createMachine, drawLayout, getMachineName } from '../layout-view.js';

// ErrorCodes that mean the chosen time or machine is gone; the student chooses again from fresh data.
const CHOOSE_AGAIN = ['YY-4003', 'YY-4004', 'YY-4005', 'YY-4006'];
const LAST_STEP = 4;
const PERIODS = [['Sabah', 0, 12], ['Öğleden Sonra', 12, 18], ['Akşam', 18, 24]];

const root = document.getElementById('booking');
const back = document.getElementById('booking-back');
const next = document.getElementById('booking-next');
const find = selector => root.querySelector(selector);
const state = { step: 1, room: null, operation: null, date: null, slot: null, washing: null, drying: null };

root.querySelectorAll('[data-room]').forEach(button => button.addEventListener('click', () => chooseRoom(button)));
root.querySelectorAll('[data-operation]').forEach(button => button.addEventListener('click', () => {
    if (state.operation !== button) {
        state.operation = button;
        resetTime();
    }

    update();
}));
back.addEventListener('click', () => goTo(state.step - 1));
next.addEventListener('click', () => state.step === LAST_STEP ? book() : goTo(state.step + 1));

chooseRoom(find('[data-room]:enabled') ?? find('[data-room]'));


function chooseRoom(button) {
    if (state.room !== button) {
        state.room = button;
        resetTime();
    }

    const { washing, drying, washDuration, dryDuration } = button.dataset;
    for (const operation of root.querySelectorAll('[data-operation]')) {
        const name = operation.dataset.operation;
        operation.disabled = (name !== 'Drying' && washing === '0') || (name !== 'Washing' && drying === '0');
        if (name !== 'WashingAndDrying') {
            operation.querySelector('.identity__detail').textContent = `${name === 'Washing' ? washDuration : dryDuration} dakika`;
        }
    }

    if (!state.operation || state.operation.disabled) {
        state.operation = root.querySelector('[data-operation]:enabled');
    }

    update();
}


function resetTime() {
    Object.assign(state, { date: null, slot: null, washing: null, drying: null });
}


async function goTo(step) {
    const open = setLoading(next);
    try {
        if (step === 2) {
            await loadSlots(state.date);
        } else if (step === 3 && state.step < step) {
            await loadPlan();
        }

        state.step = step;
    } catch (error) {
        showError(error);
        return;
    } finally {
        open();
        update();
    }

    (step === LAST_STEP ? find('[data-summary-title]') : find(`[data-step="${step}"]`)).focus({ preventScroll: true });
    if (root.getBoundingClientRect().top < 0) {
        root.scrollIntoView();
    }
}


async function loadSlots(date) {
    const { data } = await api.get(`/randevu-al/${state.room.dataset.room}/saatler`, { operation: state.operation.dataset.operation, date });
    const chosen = state.slot?.startsAt;
    state.date = data.date;
    state.slot = data.slots.find(slot => slot.startsAt === chosen && countFree(slot)) ?? null;
    if (!state.slot) {
        state.washing = state.drying = null;
    }

    find('[data-days]').replaceChildren(...data.days.map(day => el('button', {
        type: 'button', class: 'option option--chip', disabled: !day.isOpen, title: day.closureReason ?? (day.isOpen ? null : 'Kapalı'),
        'aria-label': formatDate(day.date), 'aria-pressed': String(day.date === data.date), onclick: () => chooseDay(day.date)
    }, el('small', {}, new Date(day.date).toLocaleDateString('tr-TR', { weekday: 'short' })), String(Number(day.date.slice(8))))));

    const groups = PERIODS.flatMap(([title, from, to]) => {
        const slots = data.slots.filter(({ startsAt }) => {
            const hour = Number(startsAt.slice(11, 13));
            return hour >= from && hour < to;
        });
        return slots.length ? [el('h2', {}, title), el('div', { class: 'chips chips--even' }, ...slots.map(drawSlot))] : [];
    });
    find('[data-slots]').replaceChildren(...groups.length ? groups : [el('p', { class: 'muted' }, 'Bu günde alınabilecek saat kalmadı. Lütfen başka bir gün seçin.')]);
}


async function chooseDay(date) {
    state.slot = state.washing = state.drying = null;
    try {
        await loadSlots(date);
        find('[data-days] [aria-pressed="true"]')?.focus();
    } catch (error) {
        showError(error);
    }

    update();
}


function drawSlot(slot) {
    const count = countFree(slot);
    return el('button', {
        type: 'button', class: 'option option--chip', disabled: !count, 'aria-pressed': String(slot === state.slot),
        onclick: event => {
            if (state.slot !== slot) {
                Object.assign(state, { slot, washing: null, drying: null });
            }

            find('[data-slots] [aria-pressed="true"]')?.setAttribute('aria-pressed', 'false');
            event.currentTarget.setAttribute('aria-pressed', 'true');
            update();
        }
    }, formatClock(slot.startsAt), el('small', {}, count ? `${count} Boş` : 'Dolu'));
}


function countFree({ washingMachineIds, dryingMachineIds }) {
    return {
        Washing: washingMachineIds.length,
        Drying: dryingMachineIds.length,
        WashingAndDrying: Math.min(washingMachineIds.length, dryingMachineIds.length)
    }[state.operation.dataset.operation];
}


async function loadPlan() {
    const { data } = await api.get(`/randevu-al/${state.room.dataset.room}/yerlesim`);
    const isBoth = state.operation.dataset.operation === 'WashingAndDrying';
    find('[data-machine-title]').textContent = isBoth ? 'Bir Yıkama ve Bir Kurutma Makinesi Seçin' : 'Makine Seçin';

    const freeIds = [...state.slot.washingMachineIds, ...state.slot.dryingMachineIds];
    find('[data-plan]').replaceChildren(drawLayout(data, machine => {
        const kind = machine.type === 'Washing' ? 'washing' : 'drying';
        const isFree = machine.status === 'Available' && freeIds.includes(machine.id);
        const reason = isFree ? '' : machine.status === 'Available' ? ', seçilemez' : ', arızalı veya bakımda';
        const element = createMachine(machine, {
            disabled: !isFree, 'aria-label': getMachineName(machine) + reason, 'aria-pressed': String(state[kind]?.id === machine.id), 'data-kind': kind,
            onclick: () => {
                state[kind] = machine;
                root.querySelectorAll(`[data-kind="${kind}"]`).forEach(other => other.setAttribute('aria-pressed', String(other === element)));
                update();
            }
        });
        element.classList.add('floor-plan__machine--choice');
        return element;
    }));
}


async function book() {
    const open = setLoading(next);
    try {
        const { data } = await api.post('/randevu-al', {
            laundryRoomId: state.room.dataset.room,
            date: state.date,
            startsAt: state.slot.startsAt.slice(11),
            washingMachineId: state.washing?.id ?? null,
            dryingMachineId: state.drying?.id ?? null
        });
        const query = new URLSearchParams({ id: data.ids[0], isEmailSent: data.isEmailSent });
        if (data.ids[1]) {
            query.set('secondId', data.ids[1]);
        }

        location.replace(`/randevu-al/tamamlandi?${query}`);
    } catch (error) {
        showError(error);
        open();
        if (CHOOSE_AGAIN.includes(error.code)) {
            Object.assign(state, { slot: null, washing: null, drying: null });
            await goTo(2);
        }
    }
}


function update() {
    const { step, room, operation, date, slot, washing, drying } = state;
    const kind = operation?.dataset.operation;
    root.querySelectorAll('[data-room]').forEach(button => button.setAttribute('aria-pressed', String(button === room)));
    root.querySelectorAll('[data-operation]').forEach(button => button.setAttribute('aria-pressed', String(button === operation)));
    root.querySelectorAll('[data-step]').forEach(section => section.hidden = Number(section.dataset.step) !== step);
    root.querySelectorAll('.stepper__step').forEach((item, index) => {
        item.classList.toggle('stepper__step--done', index + 1 < step);
        item.classList.toggle('stepper__step--current', index + 1 === step);
        if (index + 1 === step) {
            item.setAttribute('aria-current', 'step');
        } else {
            item.removeAttribute('aria-current');
        }
    });
    root.classList.toggle('booking--confirm', step === LAST_STEP);

    summarize('room', room?.dataset.name);
    summarize('operation', operation?.dataset.name);
    summarize('date', step > 1 && date && new Date(date).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', weekday: 'long' }));
    summarize('time', slot && (kind === 'WashingAndDrying'
        ? `Yıkama ${formatClock(slot.startsAt)}\nKurutma ${formatClock(slot.dryingStartsAt)} – ${formatClock(slot.endsAt)}`
        : `${formatClock(slot.startsAt)} – ${formatClock(slot.endsAt)}`));
    summarize('machine', [washing, drying].filter(Boolean).map(getMachineName).join('\n'));

    find('[data-summary-title]').textContent = step === LAST_STEP ? 'Randevu Bilgileri' : 'Randevu Özeti';
    find('[data-rules]').hidden = step !== LAST_STEP;
    if (step === LAST_STEP) {
        find('[data-rules-text]').textContent = describeRules(slot, kind === 'WashingAndDrying');
    }

    back.hidden = step === 1;
    next.textContent = step === LAST_STEP ? 'Onayla' : 'Devam Et';
    next.disabled = !{
        1: room && operation,
        2: slot,
        3: (kind === 'Drying' || washing) && (kind === 'Washing' || drying),
        4: true
    }[step];
}


function summarize(name, value) {
    const field = find(`[data-summary="${name}"]`);
    field.textContent = value || 'Seçilmedi';
    field.classList.toggle('is-empty', !value);
}


function describeRules({ startsAt, canCancel, cancelUntil, checkInOpensAt, checkInClosesAt }, isBoth) {
    const [appointment, ticket] = isBoth ? ['Yıkama randevunuzu', 'Yıkama biletiniz'] : ['Randevunuzu', 'Biletiniz'];
    const deadline = cancelUntil.slice(0, 10) === startsAt.slice(0, 10) ? formatClock(cancelUntil) : formatDate(cancelUntil, true);
    const cancel = canCancel
        ? `${appointment} saat ${deadline} olana kadar iptal edebilirsiniz.`
        : 'Başlangıcına az kaldığı için bu randevu iptal edilemez.';
    return `${cancel} ${ticket} ${formatClock(checkInOpensAt)} ile ${formatClock(checkInClosesAt)} arasında okutulabilir.${isBoth ? ' Kurutma biletinin saatleri kendi üzerinde yazar.' : ''}`;
}
