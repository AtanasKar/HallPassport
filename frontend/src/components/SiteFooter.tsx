export function SiteFooter() {
  return (
    <footer className="site-footer">
      <div className="site-footer-inner">
        <div className="footer-block">
          <h3>Hall Passport</h3>
          <p>
            Real-time hall availability for students, staff, and visitors at the
            university campus.
          </p>
        </div>

        <div className="footer-block">
          <h4>Quick links</h4>
          <ul>
            <li>
              <a href="#halls">Browse halls</a>
            </li>
            <li>
              <a href="#about">About the project</a>
            </li>
            <li>
              <a href="#contact">Contact us</a>
            </li>
            <li>
              <a href="#">Campus map (coming soon)</a>
            </li>
          </ul>
        </div>

        <div className="footer-block">
          <h4>Contact</h4>
          <ul className="footer-contact">
            <li>Faculty of Computer Science</li>
            <li>1 Studentska Street, Sofia</li>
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
        <p>&copy; 2026 Hall Passport. All rights reserved.</p>
        <p className="footer-note">Diploma project — dummy content for demonstration.</p>
      </div>
    </footer>
  );
}
