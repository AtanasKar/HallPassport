import { useMemo, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { SCHEDULE_PERIODS } from '../data/schedulePeriods';
import type { StatusRestriction } from '../types/hall';

type RestrictHallFormProps = {
  hallId: number;
  onCreated: (restriction: StatusRestriction, hallStatus: string) => void;
};

function todayIsoDate() {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

export function RestrictHallForm({ hallId, onCreated }: RestrictHallFormProps) {
  const { authFetch } = useAuth();
  const [mode, setMode] = useState<'fullday' | 'timerange'>('fullday');
  const [startDate, setStartDate] = useState(todayIsoDate);
  const [endDate, setEndDate] = useState(todayIsoDate);
  const [startIndex, setStartIndex] = useState(0);
  const [endIndex, setEndIndex] = useState(0);
  const [reason, setReason] = useState('');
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

    const trimmedReason = reason.trim();
    if (!trimmedReason) {
      setError('Моля, въведи причина за забраната.');
      return;
    }

    if (mode === 'fullday' && endDate < startDate) {
      setError('Крайната дата трябва да е след началната.');
      return;
    }

    if (mode === 'timerange' && endIndex < startIndex) {
      setError('Крайният час трябва да е след началния.');
      return;
    }

    setSubmitting(true);
    try {
      const body =
        mode === 'fullday'
          ? {
              mode: 'fullday',
              startDate,
              endDate,
              reason: trimmedReason,
            }
          : {
              mode: 'timerange',
              startDate,
              startTime: SCHEDULE_PERIODS[startIndex].start,
              endTime: SCHEDULE_PERIODS[endIndex].end,
              reason: trimmedReason,
            };

      const response = await authFetch(`/api/halls/${hallId}/restrictions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      });

      if (response.status === 401 || response.status === 403) {
        setError('Нямаш права да забраняваш зали.');
        return;
      }

      if (!response.ok) {
        const data = (await response.json().catch(() => null)) as { message?: string } | null;
        setError(data?.message ?? 'Неуспешна забрана на залата.');
        return;
      }

      const created = (await response.json()) as StatusRestriction & { hallStatus?: string };
      onCreated(created, created.hallStatus ?? 'TemporarilyUnavailable');
      setSuccess('Забраната е записана.');
      setReason('');
    } catch {
      setError('Възникна грешка при връзка със сървъра.');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="restrict-hall-form" onSubmit={handleSubmit}>
      <h4>Забрани зала от експлоатация</h4>
      <p className="restrict-hall-note">
        Като управител можеш да забраниш залата за цели дни или само за определен часови
        диапазон в даден ден.
      </p>

      <div className="restrict-mode-tabs">
        <button
          type="button"
          className={`restrict-mode-tab${mode === 'fullday' ? ' is-active' : ''}`}
          onClick={() => setMode('fullday')}
        >
          Цели дни
        </button>
        <button
          type="button"
          className={`restrict-mode-tab${mode === 'timerange' ? ' is-active' : ''}`}
          onClick={() => setMode('timerange')}
        >
          Часов диапазон
        </button>
      </div>

      <div className="add-class-grid">
        <label>
          {mode === 'fullday' ? 'От дата' : 'Дата'}
          <input
            type="date"
            value={startDate}
            onChange={(event) => {
              setStartDate(event.target.value);
              if (endDate < event.target.value) setEndDate(event.target.value);
            }}
            required
          />
        </label>

        {mode === 'fullday' ? (
          <label>
            До дата
            <input
              type="date"
              value={endDate}
              min={startDate}
              onChange={(event) => setEndDate(event.target.value)}
              required
            />
          </label>
        ) : (
          <>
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
          </>
        )}

        <label className="restrict-reason">
          Причина
          <input
            type="text"
            value={reason}
            onChange={(event) => setReason(event.target.value)}
            placeholder="напр. Ремонт / профилактика / събитие"
            required
          />
        </label>
      </div>

      {error && <p className="message error">{error}</p>}
      {success && <p className="message success">{success}</p>}

      <button type="submit" className="btn btn-blue" disabled={submitting}>
        {submitting ? 'Записване...' : 'Забрани залата'}
      </button>
    </form>
  );
}
