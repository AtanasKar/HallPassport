import { useMemo } from 'react';
import type { WeeklyClassEntry } from '../types/hall';

type WeeklyScheduleProps = {
  classes: WeeklyClassEntry[];
};

const PERIODS = [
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

const DAYS = [
  { key: 'Monday', label: 'пн' },
  { key: 'Tuesday', label: 'вт' },
  { key: 'Wednesday', label: 'ср' },
  { key: 'Thursday', label: 'чт' },
  { key: 'Friday', label: 'пт' },
] as const;

const GROUPS = ['6а', '6б'] as const;

function toMinutes(value: string) {
  const parts = value.split(':').map(Number);
  return (parts[0] ?? 0) * 60 + (parts[1] ?? 0);
}

function normalizeTime(value: string) {
  const parts = value.split(':');
  return `${parts[0]?.padStart(2, '0')}:${parts[1]?.padStart(2, '0')}`;
}

function findStartIndex(startTime: string) {
  const start = toMinutes(normalizeTime(startTime));
  let best = 0;
  let bestDiff = Number.POSITIVE_INFINITY;
  PERIODS.forEach((period, index) => {
    const diff = Math.abs(toMinutes(period.start) - start);
    if (diff < bestDiff) {
      best = index;
      bestDiff = diff;
    }
  });
  return best;
}

function findSpan(startTime: string, endTime: string) {
  const startIndex = findStartIndex(startTime);
  const end = toMinutes(normalizeTime(endTime));
  let endIndex = startIndex;
  PERIODS.forEach((period, index) => {
    if (toMinutes(period.end) <= end) {
      endIndex = index;
    }
  });
  return Math.max(1, endIndex - startIndex + 1);
}

function formatLabel(entry: WeeklyClassEntry) {
  const activity = entry.activityType ? ` ${entry.activityType}` : '';
  return `${entry.subject}${activity}`.trim();
}

type PlacedCell =
  | { kind: 'class'; entry: WeeklyClassEntry; colSpan: number; rowSpan: number }
  | { kind: 'empty' }
  | { kind: 'skip' };

function buildDayRows(dayKey: string, dayClasses: WeeklyClassEntry[]) {
  const shared = dayClasses.filter((item) => !item.studentGroup);
  const byGroup = GROUPS.map((group) =>
    dayClasses.filter((item) => item.studentGroup === group),
  );

  const rows: PlacedCell[][] = GROUPS.map(() => Array(PERIODS.length).fill({ kind: 'empty' }));

  // Place shared classes on first group row with rowspan=2.
  for (const entry of shared) {
    const start = findStartIndex(entry.startTime);
    const span = findSpan(entry.startTime, entry.endTime);
    let canPlace = true;
    for (let row = 0; row < 2; row++) {
      for (let i = start; i < start + span; i++) {
        if (rows[row][i].kind !== 'empty') {
          canPlace = false;
          break;
        }
      }
    }
    if (!canPlace) continue;

    rows[0][start] = { kind: 'class', entry, colSpan: span, rowSpan: 2 };
    for (let i = start + 1; i < start + span; i++) {
      rows[0][i] = { kind: 'skip' };
    }
    for (let i = start; i < start + span; i++) {
      rows[1][i] = { kind: 'skip' };
    }
  }

  // Place group-specific classes.
  byGroup.forEach((groupClasses, rowIndex) => {
    for (const entry of groupClasses) {
      const start = findStartIndex(entry.startTime);
      const span = findSpan(entry.startTime, entry.endTime);
      let canPlace = true;
      for (let i = start; i < start + span; i++) {
        if (rows[rowIndex][i].kind !== 'empty') {
          canPlace = false;
          break;
        }
      }
      if (!canPlace) continue;

      rows[rowIndex][start] = { kind: 'class', entry, colSpan: span, rowSpan: 1 };
      for (let i = start + 1; i < start + span; i++) {
        rows[rowIndex][i] = { kind: 'skip' };
      }
    }
  });

  return rows;
}

export function WeeklySchedule({ classes }: WeeklyScheduleProps) {
  const dayRows = useMemo(() => {
    return DAYS.map((day) => {
      const dayClasses = classes.filter((item) => item.dayOfWeek === day.key);
      return {
        day,
        rows: buildDayRows(day.key, dayClasses),
      };
    });
  }, [classes]);

  if (classes.length === 0) {
    return <p className="message">Няма въведено седмично разписание за тази зала.</p>;
  }

  return (
    <div className="weekly-schedule-wrap">
      <table className="weekly-schedule">
        <thead>
          <tr>
            <th className="weekly-corner" colSpan={2}>
              <span className="weekly-corner-hour">час</span>
              <span className="weekly-corner-group">гр.</span>
            </th>
            {PERIODS.map((period) => (
              <th key={`${period.start}-${period.end}`}>
                <span>{period.start}</span>
                <span>{period.end}</span>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {dayRows.map(({ day, rows }) =>
            GROUPS.map((group, groupIndex) => (
              <tr key={`${day.key}-${group}`}>
                {groupIndex === 0 && (
                  <th className="weekly-day" rowSpan={2}>
                    {day.label}
                  </th>
                )}
                <th className="weekly-group">{group}</th>
                {rows[groupIndex].map((cell, periodIndex) => {
                  if (cell.kind === 'skip') return null;
                  if (cell.kind === 'empty') {
                    return <td key={`${day.key}-${group}-${periodIndex}`} />;
                  }
                  return (
                    <td
                      key={`${day.key}-${group}-${periodIndex}-${cell.entry.id}`}
                      colSpan={cell.colSpan}
                      rowSpan={cell.rowSpan}
                      className={`weekly-class${cell.entry.isHighlighted ? ' is-highlighted' : ''}${cell.rowSpan > 1 ? ' is-shared' : ''}`}
                    >
                      {formatLabel(cell.entry)}
                    </td>
                  );
                })}
              </tr>
            )),
          )}
        </tbody>
      </table>
    </div>
  );
}
