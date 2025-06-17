import QrScanner from '../../lib/qr-scanner/qr-scanner.min.js';
import { api, bindForm, showError } from '../api.js';
import { APPOINTMENT_STATUSES, getFullName, getHours, getRoom, showAppointment } from '../appointment-detail.js';
import { createTable } from '../data-table.js';
import { avatar, badge, details, el, formatClock, formatDate, icon, iconButton, setLoading } from '../elements.js';
import { showToast } from '../toast.js';

const STATUSES = { ...APPOINTMENT_STATUSES, Booked: ['Bekleniyor', 'warning'] };
const STATES = {
    Valid: row => ['Bilet Geçerli', `Giriş aralığı ${formatClock(row.checkInOpensAt)} - ${formatClock(row.checkInClosesAt)}`],
    TooEarly: row => ['Giriş Saati Gelmedi', `${formatDate(row.checkInOpensAt)}, ${formatClock(row.checkInOpensAt)} itibarıyla okutulabilir`],
    AlreadyCheckedIn: row => ['Daha Önce Okutuldu', `${formatDate(row.checkedInAt)}, ${formatClock(row.checkedInAt)} saatinde giriş yapıldı`],
    Expired: row => ['Süresi Geçti', `${formatDate(row.checkInClosesAt)}, ${formatClock(row.checkInClosesAt)} itibarıyla giriş kapandı`],
    Cancelled: () => ['İptal Edildi', 'Bu randevu iptal edilmiş']
};
const LONGEST_TICKET = 64;

const scan = document.querySelector('[data-scan]');
const result = document.querySelector('[data-result]');
const video = scan.querySelector('video');
const startButton = scan.querySelector('[data-camera-start]');
const form = document.getElementById('ticket-form');
let scanner = null;
let isCameraWanted = false;
let isChecking = false;

const table = createTable('#today-table', {
    url: '/randevular/liste',
    filters: '#today-filters',
    sort: 'StartsAt',
    empty: { icon: 'calendar', title: 'Randevu Bulunamadı', text: 'Bugün için kayıtlı veya aramanıza uyan bir randevu yok.' },
    columns: [
        { title: 'Saat', sort: 'StartsAt', value: row => formatClock(row.startsAt), render: row => el('strong', {}, formatClock(row.startsAt)) },
        { title: 'Öğrenci', sort: 'Student', value: getFullName, render: row => avatar(getFullName(row), getRoom(row)) },
        { title: 'Makine', sort: 'Machine', value: row => row.machineName },
        { title: 'Durum', sort: 'Status', value: row => STATUSES[row.status][0], render: row => badge(...STATUSES[row.status]) },
        { title: 'İşlemler', actions: row => [iconButton('eye', 'Detay', () => showAppointment(row.id))] }
    ]
});

startButton.addEventListener('click', startCamera);
bindForm(form, { onSuccess: ({ data }) => showTicket(data) });
startIfAllowed();


async function startCamera() {
    isCameraWanted = true;
    startButton.hidden = true;
    video.hidden = false;
    if (!scanner) {
        scanner = new QrScanner(video, ({ data }) => checkScan(data), {
            returnDetailedScanResult: true, preferredCamera: 'environment', highlightScanRegion: true
        });
        // The scanner reads every frame back, so its canvas is kept in memory and not on the graphics card.
        scanner.$canvas.getContext('2d', { alpha: false, willReadFrequently: true });
    }

    try {
        await scanner.start();
    } catch {
        isCameraWanted = false;
        startButton.hidden = false;
        video.hidden = true;
        showToast('error', 'Kamera Açılamadı', 'Tarayıcının kamera iznini kontrol edin veya bilet kodunu girin.');
    }
}


// The camera opens by itself only when the attendant has allowed it before.
async function startIfAllowed() {
    // Some browsers do not know the name "camera" here.
    const permission = await navigator.permissions?.query({ name: 'camera' }).catch(() => null);
    if (permission?.state === 'granted') {
        startCamera();
    }
}


async function checkScan(ticket) {
    // The scanner may read the same picture again before it stops.
    if (isChecking) {
        return;
    }

    isChecking = true;
    scanner.stop();
    try {
        if (!ticket || ticket.length > LONGEST_TICKET) {
            showUnknown();
            return;
        }

        const { data } = await api.post('/giris-dogrulama/bilet', { ticket });
        showTicket(data);
    } catch (error) {
        if (error.status === 404) {
            showUnknown();
        } else {
            // The camera stays closed; otherwise it would send the same picture again and again.
            showResult(false, 'İşlem Tamamlanamadı', error.message);
        }
    } finally {
        isChecking = false;
    }
}


function showTicket({ state, appointment }) {
    const [title, text] = STATES[state](appointment);
    const isValid = state === 'Valid';
    const confirm = isValid ? el('button', { type: 'button', class: 'button button--wide', 'data-loading-text': 'Onaylanıyor', onclick: () => checkIn(appointment, confirm) }, 'Girişi Onayla') : null;
    showResult(isValid, title, text,
        avatar(getFullName(appointment), getRoom(appointment)),
        details(['Makine', appointment.machineName], ['Saat', getHours(appointment)], ['Çamaşırhane', appointment.laundryRoomName, true]),
        confirm);
}


function showUnknown() {
    showResult(false, 'Bilet Bulunamadı', 'Bu QR kod yurdunuza ait bir bilet değil');
}


function showResult(isValid, title, text, ...content) {
    scanner?.stop();
    result.replaceChildren(
        el('div', { class: `check-in__banner tone-${isValid ? 'success' : 'danger'}` }, icon(isValid ? 'check' : 'close'), el('h3', {}, title), el('p', {}, text)),
        el('div', { class: 'stack' }, ...content.filter(Boolean),
            el('button', { type: 'button', class: `button button--wide ${isValid ? 'button--secondary' : ''}`, onclick: reset }, 'Yeni Bilet Okut')));
    scan.hidden = true;
    result.hidden = false;
    result.focus();
}


async function checkIn(appointment, button) {
    const open = setLoading(button);
    try {
        await api.post(`/giris-dogrulama/${appointment.id}/onayla`);
        showToast('success', 'Giriş Onaylandı', `${getFullName(appointment)}, ${appointment.machineName}`);
        reset();
    } catch (error) {
        showError(error);
        open();
    }

    table.reload();
}


function reset() {
    form.reset();
    result.hidden = true;
    scan.hidden = false;
    if (isCameraWanted) {
        startCamera();
    }
}
