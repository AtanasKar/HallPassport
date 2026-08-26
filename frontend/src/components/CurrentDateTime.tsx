import { useEffect, useState } from 'react';

export function CurrentDateTime() {
  const [now, setNow] = useState(() => new Date());

  useEffect(() => {
    const timer = window.setInterval(() => setNow(new Date()), 1000);
    return () => window.clearInterval(timer);
  }, []);

  const dateText = now.toLocaleDateString('bg-BG', {
    weekday: 'long',
    day: '2-digit',
    month: 'long',
    year: 'numeric',
  });

  const timeText = now.toLocaleTimeString('bg-BG', {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
  });

  return (
    <div className="site-datetime" aria-live="polite">
      <span className="site-datetime-date">{dateText}</span>
      <span className="site-datetime-time">{timeText}</span>
    </div>
  );
}
