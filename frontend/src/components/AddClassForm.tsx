import { useMemo, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { SCHEDULE_DAYS, SCHEDULE_PERIODS } from '../data/schedulePeriods';
import type { WeeklyClassEntry } from '../types/hall';

type AddClassFormProps = {
  hallId: number;
  onAdded: (entry: WeeklyClassEntry) => void;
};

export function AddClassForm({ hallId, onAdded }: AddClassFormProps) {
  const { user, authFetch } = useAuth();
  const [dayOfWeek, setDayOfWeek] = useState('Monday');
  const [startIndex, setStartIndex] = useState(0);
  const [endIndex, setEndIndex] = useState(0);
  const [subject, setSubject] = useState('');
  const [activityType, setActivityType] = useState('у.');
  const [studentGroup, setStudentGroup] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const endOptions = useMemo(
    () => SCHEDULE_PERIODS.filter((_, index) => index >= startIndex),
    [startIndex],
  );

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError('');
    setSuccess('');

    const trimmedSubject = subject.trim();
    if (!trimmedSubject) {
      setError('Моля, въведи име на занятието.');
      return;
    }

    if (endIndex < startIndex) {
      setError('Крайният час трябва да е след началния.');
      return;
    }

    setSubmitting(true);
    try {
      const response = await authFetch(`/api/halls/${hallId}/weekly-classes`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          dayOfWeek,
          startTime: SCHEDULE_PERIODS[startIndex].start,
          endTime: SCHEDULE_PERIODS[endIndex].end,
          subject: trimmedSubject,
          activityType: activityType.trim() || null,
          studentGroup: studentGroup || null,
        }),
      });

      if (response.status === 401 || response.status === 403) {
        setError('Нямаш права да добавяш занятия.');
        return;
      }

      if (!response.ok) {
        const data = (await response.json().catch(() => null)) as { message?: string } | null;
        setError(data?.message ?? 'Неуспешно добавяне на занятието.');
        return;
      }

      const created = (await response.json()) as WeeklyClassEntry;
      onAdded(created);
      setSuccess('Занятието е добавено в разписанието.');
      setSubject('');
    } catch {
      setError('Възникна грешка при връзка със сървъра.');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="add-class-form" onSubmit={handleSubmit}>
      <h4>Добави занятие</h4>
      <p className="add-class-note">
        Като преподавател можеш да запишеш занятие за избран ден и часови диапазон.
        То ще се появи в таблицата за тази зала.
        {user ? ` Преподавател: ${user.fullName}.` : ''}
      </p>

      <div className="add-class-grid">
        <label>
          Ден
          <select value={dayOfWeek} onChange={(event) => setDayOfWeek(event.target.value)}>
            {SCHEDULE_DAYS.map((day) => (
              <option key={day.key} value={day.key}>
                {day.label}
              </option>
            ))}
          </select>
        </label>

        <label>
          Начало
          <select
            value={startIndex}
            onChange={(event) => {
              const nextStart = Number(event.target.value);
              setStartIndex(nextStart);
              if (endIndex < nextStart) setEndIndex(nextStart);
            }}
          >
            {SCHEDULE_PERIODS.map((period, index) => (
              <option key={period.start} value={index}>
                {period.start}
              </option>
            ))}
          </select>
        </label>

        <label>
          Край
          <select value={endIndex} onChange={(event) => setEndIndex(Number(event.target.value))}>
            {endOptions.map((period) => {
              const index = SCHEDULE_PERIODS.findIndex((item) => item.start === period.start);
              return (
                <option key={period.end} value={index}>
                  {period.end}
                </option>
              );
            })}
          </select>
        </label>

        <label>
          Занятие
          <input
            type="text"
            value={subject}
            onChange={(event) => setSubject(event.target.value)}
            placeholder="напр. Програмиране"
            required
          />
        </label>

        <label>
          Тип
          <select value={activityType} onChange={(event) => setActivityType(event.target.value)}>
            <option value="у.">Упражнение (у.)</option>
            <option value="л.">Лекция (л.)</option>
            <option value="л.у.">Лабораторно (л.у.)</option>
            <option value="с.у.">Семинар (с.у.)</option>
            <option value="">Без тип</option>
          </select>
        </label>

        <label>
          Група
          <select value={studentGroup} onChange={(event) => setStudentGroup(event.target.value)}>
            <option value="">И двете (6а и 6б)</option>
            <option value="6а">6а</option>
            <option value="6б">6б</option>
          </select>
        </label>
      </div>

      {error && <p className="message error">{error}</p>}
      {success && <p className="message success">{success}</p>}

      <button type="submit" className="btn btn-blue" disabled={submitting}>
        {submitting ? 'Записване...' : 'Добави в разписанието'}
      </button>
    </form>
  );
}
