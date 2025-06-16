// The status names and the detail window that the check-in page and the manager's list share.

import { badge, details, el, formatClock, formatDate } from './elements.js';
import { showDetail } from './management.js';

export const APPOINTMENT_STATUSES = {
    Booked: ['Onaylı', 'primary'],
    CheckedIn: ['Giriş Yapıldı', 'teal'],
    Completed: ['Tamamlandı', 'success'],
    Cancelled: ['İptal Edildi', 'neutral'],
    NoShow: ['Gelinmedi', 'danger']
};
const CANCELLATION_REASONS = {
    ByStudent: 'Öğrenci iptal etti',
    ByManager: 'Yurt yönetimi iptal etti',
    MachineFault: 'Makine arızası',
    MachineRemoved: 'Makine kaldırıldı',
    RoomClosed: 'Çamaşırhane kapalı',
    ScheduleChanged: 'Çalışma saatleri değişti'
};


export const getFullName = row => `${row.firstName} ${row.lastName}`;
export const getHours = row => `${formatClock(row.startsAt)} – ${formatClock(row.endsAt)}`;
export const getRoom = row => row.roomNumber ? `Oda ${row.roomNumber}` : null;


export function showAppointment(id, getActions = () => []) {
    showDetail('appointment-detail', `/randevular/${id}`, row => ({
        title: getFullName(row),
        body: [
            el('div', { class: 'row' }, badge(...APPOINTMENT_STATUSES[row.status])),
            details(['Oda', row.roomNumber], ['Bilet Kodu', row.ticketCode], ['Makine', row.machineName], ['Çamaşırhane', row.laundryRoomName],
                ['Tarih', formatDate(row.startsAt)], ['Saat', getHours(row)],
                ['Giriş Aralığı', `${formatClock(row.checkInOpensAt)} – ${formatClock(row.checkInClosesAt)}`],
                ['Giriş Saati', row.checkedInAt ? formatClock(row.checkedInAt) : null],
                ...row.cancellationReason ? [['İptal Nedeni', CANCELLATION_REASONS[row.cancellationReason], true]] : [])
        ],
        actions: getActions(row)
    }));
}
