export const SCHEDULE_PERIODS = [
  { start: '07:30', end: '08:15' },
  { start: '08:30', end: '09:15' },
  { start: '09:30', end: '10:15' },
  { start: '10:30', end: '11:15' },
  { start: '11:30', end: '12:15' },
  { start: '12:30', end: '13:15' },
  { start: '13:45', end: '14:30' },
  { start: '14:45', end: '15:30' },
  { start: '15:45', end: '16:30' },
  { start: '16:45', end: '17:30' },
  { start: '17:45', end: '18:30' },
  { start: '18:45', end: '19:30' },
  { start: '19:45', end: '20:30' },
  { start: '20:45', end: '21:30' },
] as const;

export const SCHEDULE_DAYS = [
  { key: 'Monday', label: 'Понеделник', short: 'пн' },
  { key: 'Tuesday', label: 'Вторник', short: 'вт' },
  { key: 'Wednesday', label: 'Сряда', short: 'ср' },
  { key: 'Thursday', label: 'Четвъртък', short: 'чт' },
  { key: 'Friday', label: 'Петък', short: 'пт' },
] as const;

export type ScheduleDayKey = (typeof SCHEDULE_DAYS)[number]['key'];
