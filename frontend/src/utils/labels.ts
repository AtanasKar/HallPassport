const STATUS_LABELS: Record<string, string> = {
  Active: 'Активна',
  Free: 'Свободна',
  Occupied: 'Заета',
  Reserved: 'Резервирана',
  TemporarilyUnavailable: 'Временно недостъпна',
  UnderRepair: 'В ремонт',
  UnderMaintenance: 'В профилактика',
  BlockedForAdminEvent: 'Блокирана',
  TechnicalMalfunction: 'Техническа неизправност',
};

const DAY_LABELS: Record<string, string> = {
  Monday: 'Понеделник',
  Tuesday: 'Вторник',
  Wednesday: 'Сряда',
  Thursday: 'Четвъртък',
  Friday: 'Петък',
  Saturday: 'Събота',
  Sunday: 'Неделя',
};

const RESERVATION_STATUS_LABELS: Record<string, string> = {
  Pending: 'Чака одобрение',
  Approved: 'Одобрена',
  Rejected: 'Отхвърлена',
  Cancelled: 'Отменена',
};

export function translateStatus(status: string) {
  return STATUS_LABELS[status] ?? status;
}

export function translateDay(day: string) {
  return DAY_LABELS[day] ?? day;
}

export function translateReservationStatus(status: string) {
  return RESERVATION_STATUS_LABELS[status] ?? status;
}

const ACCESS_MODE_LABELS: Record<string, string> = {
  full: 'Пълен достъп',
  read: 'Само преглед',
  reserve: 'Само резервация',
};

const ROLE_LABELS: Record<string, string> = {
  Student: 'Студент',
  Teacher: 'Преподавател',
  BuildingManager: 'Управител на сградата',
  Administrator: 'Администратор',
};

export function translateRole(role: string) {
  return ROLE_LABELS[role] ?? role;
}

export function translateAccessMode(mode: string) {
  return ACCESS_MODE_LABELS[mode.toLowerCase()] ?? mode;
}

export function yesNo(value: boolean) {
  return value ? 'да' : 'не';
}
