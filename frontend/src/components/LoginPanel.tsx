import { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { translateRole } from '../utils/labels';

const DEMO_ACCOUNTS = [
  { username: 'student', password: 'student123', role: 'Student' },
  { username: 'teacher', password: 'teacher123', role: 'Teacher' },
  { username: 'manager', password: 'manager123', role: 'BuildingManager' },
  { username: 'admin', password: 'admin123', role: 'Administrator' },
] as const;

export function LoginPanel() {
  const { login } = useAuth();
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSubmitting(true);
    setError('');
    const message = await login(username.trim(), password);
    if (message) setError(message);
    setSubmitting(false);
  }

  function fillDemoAccount(accountUsername: string, accountPassword: string) {
    setUsername(accountUsername);
    setPassword(accountPassword);
    setError('');
  }

  return (
    <div className="login-panel">
      <form className="login-form" onSubmit={handleSubmit}>
        <label>
          Потребителско име
          <input
            type="text"
            value={username}
            onChange={(event) => setUsername(event.target.value)}
            autoComplete="username"
            required
          />
        </label>
        <label>
          Парола
          <input
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            autoComplete="current-password"
            required
          />
        </label>
        {error && <p className="message error">{error}</p>}
        <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
          {submitting ? 'Влизане...' : 'Вход'}
        </button>
      </form>

      <div className="login-demo">
        <h3>Демо акаунти</h3>
        <p className="login-demo-note">Избери роля, за да попълниш формата автоматично.</p>
        <div className="login-demo-list">
          {DEMO_ACCOUNTS.map((account) => (
            <button
              key={account.username}
              type="button"
              className="login-demo-button"
              onClick={() => fillDemoAccount(account.username, account.password)}
            >
              <span>{translateRole(account.role)}</span>
              <small>{account.username}</small>
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}
