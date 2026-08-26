import { useMemo, useState } from 'react';
import { SCHEDULE_DAYS, SCHEDULE_PERIODS } from '../data/schedulePeriods';
import type { StatusRestriction, WeeklyClassEntry } from '../types/hall';

type WeeklyScheduleProps = {
  classes: WeeklyClassEntry[];
  restrictions?: StatusRestriction[];
  currentUserId?: number | null;
  canRemoveAny?: boolean;
  onRemoveClass?: (classId: number) => Promise<string | null>;
};

type RestrictionOverlay = {
  id: number;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
  reason?: string;
};

const PERIODS = SCHEDULE_PERIODS;
const DAYS = SCHEDULE_DAYS.map((day) => ({ key: day.key, label: day.short }));
const GROUPS = ['6а', '6б'] as const;

const JS_DAY_TO_KEY: Record<number, string | undefined> = {
  1: 'Monday',
  2: 'Tuesday',
  3: 'Wednesday',
  4: 'Thursday',
  5: 'Friday',
};

function toMinutes(value: string) {
  const parts = value.split(':').map(Number);
  return (parts[0] ?? 0) * 60 + (parts[1] ?? 0);
}

function normalizeTime(value: string) {
  const parts = value.split(':');
  return `${parts[0]?.padStart(2, '0')}:${parts[1]?.padStart(2, '0')}`;
}

function formatClock(date: Date) {
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  return `${hours}:${minutes}`;
}

function sameCalendarDay(a: Date, b: Date) {
  return (
    a.getFullYear() === b.getFullYear() &&
    a.getMonth() === b.getMonth() &&
    a.getDate() === b.getDate()
  );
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

function isRestrictionRelevant(restriction: StatusRestriction) {
  const end = restriction.endDate
    ? new Date(restriction.endDate)
    : new Date(restriction.startDate);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  return end >= today;
}

function restrictionsToOverlays(restrictions: StatusRestriction[]): RestrictionOverlay[] {
  const overlays: RestrictionOverlay[] = [];
  const dayStartMinutes = toMinutes(PERIODS[0].start);
  const dayEndMinutes = toMinutes(PERIODS[PERIODS.length - 1].end);

  for (const restriction of restrictions) {
    if (!restriction.startDate || !isRestrictionRelevant(restriction)) continue;

    const start = new Date(restriction.startDate);
    const end = restriction.endDate ? new Date(restriction.endDate) : new Date(start);
    if (Number.isNaN(start.getTime()) || Number.isNaN(end.getTime()) || end < start) continue;

    const cursor = new Date(start.getFullYear(), start.getMonth(), start.getDate());
    const last = new Date(end.getFullYear(), end.getMonth(), end.getDate());

    while (cursor <= last) {
      const dayKey = JS_DAY_TO_KEY[cursor.getDay()];
      if (dayKey) {
        const isFirst = sameCalendarDay(cursor, start);
        const isLast = sameCalendarDay(cursor, end);

        let slotStart = isFirst ? formatClock(start) : PERIODS[0].start;
        let slotEnd = isLast ? formatClock(end) : PERIODS[PERIODS.length - 1].end;

        if (toMinutes(slotStart) < dayStartMinutes) slotStart = PERIODS[0].start;
        if (toMinutes(slotEnd) > dayEndMinutes || toMinutes(slotEnd) === 0) {
          slotEnd = PERIODS[PERIODS.length - 1].end;
        }

        if (toMinutes(slotEnd) > toMinutes(slotStart)) {
          overlays.push({
            id: restriction.id,
            dayOfWeek: dayKey,
            startTime: slotStart,
            endTime: slotEnd,
            reason: restriction.reason,
          });
        }
      }

      cursor.setDate(cursor.getDate() + 1);
    }
  }

  return overlays;
}

type PlacedCell =
  | { kind: 'class'; entry: WeeklyClassEntry; colSpan: number; rowSpan: number }
  | { kind: 'restriction'; overlay: RestrictionOverlay; colSpan: number; rowSpan: number }
  | { kind: 'empty' }
  | { kind: 'skip' };

function clearClassAt(rows: PlacedCell[][], rowIndex: number, periodIndex: number) {
  const cell = rows[rowIndex][periodIndex];
  if (cell.kind !== 'class') return;

  const end = periodIndex + cell.colSpan;
  for (let row = rowIndex; row < rowIndex + cell.rowSpan && row < 2; row++) {
    for (let col = periodIndex; col < end; col++) {
      rows[row][col] = { kind: 'empty' };
    }
  }
}

function clearOverlappingClasses(rows: PlacedCell[][], start: number, span: number) {
  for (let row = 0; row < 2; row++) {
    for (let col = 0; col < PERIODS.length; col++) {
      const cell = rows[row][col];
      if (cell.kind !== 'class') continue;
      const end = col + cell.colSpan;
      if (col < start + span && end > start) {
        clearClassAt(rows, row, col);
      }
    }
  }
}

function clearRestrictionAt(rows: PlacedCell[][], periodIndex: number) {
  const cell = rows[0][periodIndex];
  if (cell.kind !== 'restriction') return;
  const end = periodIndex + cell.colSpan;
  for (let row = 0; row < 2; row++) {
    for (let col = periodIndex; col < end; col++) {
      rows[row][col] = { kind: 'empty' };
    }
  }
}

function placeRestrictions(rows: PlacedCell[][], overlays: RestrictionOverlay[]) {
  for (const overlay of overlays) {
    const start = findStartIndex(overlay.startTime);
    const span = findSpan(overlay.startTime, overlay.endTime);
    clearOverlappingClasses(rows, start, span);

    for (let col = 0; col < PERIODS.length; col++) {
      const cell = rows[0][col];
      if (cell.kind !== 'restriction') continue;
      const end = col + cell.colSpan;
      if (col < start + span && end > start) {
        clearRestrictionAt(rows, col);
      }
    }

    for (let row = 0; row < 2; row++) {
      for (let i = start; i < start + span; i++) {
        rows[row][i] = { kind: 'empty' };
      }
    }

    rows[0][start] = { kind: 'restriction', overlay, colSpan: span, rowSpan: 2 };
    for (let i = start + 1; i < start + span; i++) {
      rows[0][i] = { kind: 'skip' };
    }
    for (let i = start; i < start + span; i++) {
      rows[1][i] = { kind: 'skip' };
    }
  }
}

function buildDayRows(dayClasses: WeeklyClassEntry[], dayOverlays: RestrictionOverlay[]) {
  const shared = dayClasses.filter((item) => !item.studentGroup);
  const byGroup = GROUPS.map((group) =>
    dayClasses.filter((item) => item.studentGroup === group),
  );

  const rows: PlacedCell[][] = GROUPS.map(() => Array(PERIODS.length).fill({ kind: 'empty' }));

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

  placeRestrictions(rows, dayOverlays);
  return rows;
}

export function WeeklySchedule({
  classes,
  restrictions = [],
  currentUserId,
  canRemoveAny = false,
  onRemoveClass,
}: WeeklyScheduleProps) {
  const [removingId, setRemovingId] = useState<number | null>(null);
  const [error, setError] = useState('');

  const overlays = useMemo(() => restrictionsToOverlays(restrictions), [restrictions]);

  const dayRows = useMemo(() => {
    return DAYS.map((day) => {
      const dayClasses = classes.filter((item) => item.dayOfWeek === day.key);
      const dayOverlays = overlays.filter((item) => item.dayOfWeek === day.key);
      return {
        day,
        rows: buildDayRows(dayClasses, dayOverlays),
      };
    });
  }, [classes, overlays]);

  async function handleRemove(classId: number) {
    if (!onRemoveClass) return;
    setError('');
    setRemovingId(classId);
    const message = await onRemoveClass(classId);
    if (message) setError(message);
    setRemovingId(null);
  }

  if (classes.length === 0 && overlays.length === 0) {
    return <p className="message">Няма въведено седмично разписание за тази зала.</p>;
  }

  return (
    <div className="weekly-schedule-wrap">
      {error && <p className="message error">{error}</p>}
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

                  if (cell.kind === 'restriction') {
                    return (
                      <td
                        key={`${day.key}-${group}-${periodIndex}-r${cell.overlay.id}`}
                        colSpan={cell.colSpan}
                        rowSpan={cell.rowSpan}
                        className="weekly-class is-restriction is-shared"
                        title={cell.overlay.reason || 'Забрана'}
                      >
                        <span className="weekly-class-label">
                          Забрана{cell.overlay.reason ? `: ${cell.overlay.reason}` : ''}
                        </span>
                      </td>
                    );
                  }

                  const canRemove =
                    Boolean(onRemoveClass) &&
                    (canRemoveAny ||
                      (currentUserId != null && cell.entry.createdByUserId === currentUserId));

                  return (
                    <td
                      key={`${day.key}-${group}-${periodIndex}-${cell.entry.id}`}
                      colSpan={cell.colSpan}
                      rowSpan={cell.rowSpan}
                      className={`weekly-class${cell.entry.isHighlighted ? ' is-highlighted' : ''}${cell.rowSpan > 1 ? ' is-shared' : ''}`}
                    >
                      <span className="weekly-class-label">{formatLabel(cell.entry)}</span>
                      {canRemove && (
                        <button
                          type="button"
                          className="weekly-class-remove"
                          title="Премахни занятието"
                          disabled={removingId === cell.entry.id}
                          onClick={() => handleRemove(cell.entry.id)}
                        >
                          {removingId === cell.entry.id ? '...' : '×'}
                        </button>
                      )}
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
