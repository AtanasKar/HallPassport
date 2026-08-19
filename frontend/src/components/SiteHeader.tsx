import { useAuth } from '../context/AuthContext';
import { translateRole } from '../utils/labels';

type SiteHeaderProps = {
  onNavigate: (sectionId: string) => void;
};

export function SiteHeader({ onNavigate }: SiteHeaderProps) {
  const { user, logout } = useAuth();

  function handleClick(sectionId: string, event: React.MouseEvent<HTMLAnchorElement>) {
    event.preventDefault();
    onNavigate(sectionId);
  }

  return (
    <header className="site-header">
      <div className="site-header-inner">
        <a
          href="#home"
          className="site-logo"
          onClick={(event) => handleClick('home', event)}
        >
          Паспорт на залите
        </a>

        <nav className="site-nav" aria-label="Основна навигация">
          <a href="#home" onClick={(event) => handleClick('home', event)}>
            Начало
          </a>
          <a href="#map" onClick={(event) => handleClick('map', event)}>
            Карта
          </a>
          <a href="#halls" onClick={(event) => handleClick('halls', event)}>
            Зали
          </a>
          <a href="#about" onClick={(event) => handleClick('about', event)}>
            За проекта
          </a>
          <a href="#contact" onClick={(event) => handleClick('contact', event)}>
            Контакт
          </a>
          {!user && (
            <a href="#login" onClick={(event) => handleClick('login', event)}>
              Вход
            </a>
          )}
        </nav>

        {user && (
          <div className="site-auth">
            <div className="site-auth-info">
              <span className="auth-user">{user.fullName}</span>
              <span className="auth-role">{translateRole(user.role)}</span>
            </div>
            <button type="button" className="auth-logout" onClick={logout}>
              Изход
            </button>
          </div>
        )}
      </div>
    </header>
  );
}
