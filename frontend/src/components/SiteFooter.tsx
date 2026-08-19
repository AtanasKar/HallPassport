export function SiteFooter() {
  return (
    <footer className="site-footer">
      <div className="site-footer-inner">
        <div className="footer-block">
          <h3>Паспорт на залите</h3>
          <p>
            Статус на залите в реално време за студенти, преподаватели и
            посетители на университетския кампус.
          </p>
        </div>

        <div className="footer-block">
          <h4>Бързи връзки</h4>
          <ul>
            <li>
              <a href="#map">Карта на кампуса</a>
            </li>
            <li>
              <a href="#halls">Преглед на залите</a>
            </li>
            <li>
              <a href="#about">За проекта</a>
            </li>
            <li>
              <a href="#contact">Контакт</a>
            </li>
          </ul>
        </div>

        <div className="footer-block">
          <h4>Контакт</h4>
          <ul className="footer-contact">
            <li>Факултет по информатика</li>
            <li>ул. „Студентска“ 1, София</li>
            <li>
              <a href="mailto:hallpassport@university.bg">hallpassport@university.bg</a>
            </li>
            <li>
              <a href="tel:+35921234567">+359 2 123 4567</a>
            </li>
          </ul>
        </div>
      </div>

      <div className="site-footer-bottom">
        <p>&copy; 2026 Паспорт на залите. Всички права запазени.</p>
        <p className="footer-note">Дипломен проект — демонстрационни данни.</p>
      </div>
    </footer>
  );
}
