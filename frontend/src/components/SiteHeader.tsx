type SiteHeaderProps = {
  onNavigate: (sectionId: string) => void;
};

export function SiteHeader({ onNavigate }: SiteHeaderProps) {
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
          Hall Passport
        </a>

        <nav className="site-nav" aria-label="Main navigation">
          <a href="#home" onClick={(event) => handleClick('home', event)}>
            Home
          </a>
          <a href="#map" onClick={(event) => handleClick('map', event)}>
            Map
          </a>
          <a href="#halls" onClick={(event) => handleClick('halls', event)}>
            Halls
          </a>
          <a href="#about" onClick={(event) => handleClick('about', event)}>
            About
          </a>
          <a href="#contact" onClick={(event) => handleClick('contact', event)}>
            Contact
          </a>
        </nav>
      </div>
    </header>
  );
}
