import { useEffect, useState } from 'react';
import { BuildingRooms } from './components/BuildingRooms';
import { CampusMap } from './components/CampusMap';
import { SiteFooter } from './components/SiteFooter';
import { SiteHeader } from './components/SiteHeader';
import { buildings, type Building } from './data/buildings';
import type { Hall } from './types/hall';

function scrollToSection(sectionId: string) {
  const element = document.getElementById(sectionId);
  if (element) {
    element.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}

function App() {
  const [halls, setHalls] = useState<Hall[]>([]);
  const [selectedBuilding, setSelectedBuilding] = useState<Building | null>(null);
  const [selectedHall, setSelectedHall] = useState<Hall | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const drillDown = selectedBuilding !== null || selectedHall !== null;

  useEffect(() => {
    fetch('/api/halls')
      .then((response) => {
        if (!response.ok) {
          throw new Error('Could not load halls');
        }
        return response.json();
      })
      .then((data: Hall[]) => {
        setHalls(data);
        setLoading(false);
      })
      .catch(() => {
        setError('Failed to load halls. Is the API running?');
        setLoading(false);
      });
  }, []);

  function openHall(hall: Hall) {
    setError('');
    const building = buildings.find((item) => item.name === hall.building);
    setSelectedBuilding(building ?? selectedBuilding);
    setSelectedHall(hall);
    scrollToSection('map');
  }

  function openBuilding(building: Building) {
    setSelectedHall(null);
    setSelectedBuilding(building);
    scrollToSection('map');
  }

  function backToMap() {
    setSelectedHall(null);
    setSelectedBuilding(null);
    scrollToSection('map');
  }

  function backFromHall() {
    setSelectedHall(null);
    scrollToSection('map');
  }

  function navigate(sectionId: string) {
    if (sectionId !== 'map') {
      setSelectedBuilding(null);
      setSelectedHall(null);
    } else {
      setSelectedHall(null);
      setSelectedBuilding(null);
    }
    scrollToSection(sectionId);
  }

  const freeCount = halls.filter((h) => h.status === 'Free').length;
  const occupiedCount = halls.filter((h) => h.status === 'Occupied').length;
  const buildingHalls = selectedBuilding
    ? halls.filter((hall) => hall.building === selectedBuilding.name)
    : [];

  return (
    <div className="site">
      <SiteHeader onNavigate={navigate} />

      {!drillDown && (
        <>
          <section id="home" className="hero">
            <div className="hero-inner">
              <p className="hero-tag">University hall status system</p>
              <h1>Find an available hall in seconds</h1>
              <p className="hero-text">
                Hall Passport shows which lecture halls, labs, and seminar rooms
                are free, occupied, or under maintenance across the campus.
              </p>
              <div className="hero-actions">
                <button
                  type="button"
                  className="btn btn-primary"
                  onClick={() => navigate('map')}
                >
                  Open campus map
                </button>
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => navigate('about')}
                >
                  Learn more
                </button>
              </div>
            </div>

            {!loading && halls.length > 0 && (
              <div className="hero-stats">
                <div className="stat-card">
                  <span className="stat-value">{halls.length}</span>
                  <span className="stat-label">Total halls</span>
                </div>
                <div className="stat-card stat-free">
                  <span className="stat-value">{freeCount}</span>
                  <span className="stat-label">Free now</span>
                </div>
                <div className="stat-card stat-occupied">
                  <span className="stat-value">{occupiedCount}</span>
                  <span className="stat-label">Occupied</span>
                </div>
              </div>
            )}
          </section>

          <section id="about" className="content-section section-alt">
            <div className="section-inner">
              <h2>About Hall Passport</h2>
              <p className="section-lead">
                Hall Passport is a web application developed as a diploma project
                to help the university community quickly check room availability
                without walking across campus.
              </p>
              <div className="info-grid">
                <article className="info-card">
                  <h3>For students</h3>
                  <p>
                    Need a quiet place between lectures? See which halls are free
                    and how many seats they offer before you go.
                  </p>
                </article>
                <article className="info-card">
                  <h3>For staff</h3>
                  <p>
                    Teachers and administrators can check room status when
                    planning extra sessions, exams, or guest lectures.
                  </p>
                </article>
                <article className="info-card">
                  <h3>For visitors</h3>
                  <p>
                    Guests attending events on campus can find the right building
                    and hall with up-to-date occupancy information.
                  </p>
                </article>
              </div>
            </div>
          </section>

          <section className="content-section">
            <div className="section-inner">
              <h2>How it works</h2>
              <ol className="steps-list">
                <li>
                  <strong>Open the campus map</strong> — click a building
                  (корпус) on the plan.
                </li>
                <li>
                  <strong>Pick a room</strong> — see the rooms in that building
                  and their current status.
                </li>
                <li>
                  <strong>Read the details</strong> — capacity, floor, equipment,
                  and whether the hall is free, occupied, or in maintenance.
                </li>
              </ol>
              <p className="notice-box">
                Status data shown here is sample data for development. In the
                final version, hall states will be updated from the university
                scheduling system.
              </p>
            </div>
          </section>
        </>
      )}

      <section id="map" className="content-section section-alt">
        <div className="section-inner">
          {!selectedBuilding && !selectedHall && (
            <>
              <h2>Campus map</h2>
              <p className="section-lead">
                Click a building on the plan, or use the list under the image.
              </p>
              <CampusMap onSelectBuilding={openBuilding} />
            </>
          )}

          {selectedBuilding && !selectedHall && (
            <BuildingRooms
              building={selectedBuilding}
              halls={buildingHalls}
              onBack={backToMap}
              onSelectHall={openHall}
            />
          )}

          {selectedHall && (
            <div className="hall-detail">
              <button type="button" className="back-button" onClick={backFromHall}>
                {selectedBuilding
                  ? `Back to ${selectedBuilding.name}`
                  : 'Back to campus map'}
              </button>

              <h3>{selectedHall.name}</h3>
              <p className={`detail-status status-${selectedHall.status.toLowerCase()}`}>
                {selectedHall.status}
              </p>

              <dl className="detail-list">
                <div>
                  <dt>Building</dt>
                  <dd>{selectedHall.building}</dd>
                </div>
                <div>
                  <dt>Floor</dt>
                  <dd>{selectedHall.floor}</dd>
                </div>
                <div>
                  <dt>Capacity</dt>
                  <dd>{selectedHall.capacity} seats</dd>
                </div>
              </dl>

              <p className="detail-description">{selectedHall.description}</p>

              <div className="equipment">
                <h4>Equipment</h4>
                <ul>
                  {selectedHall.equipment.map((item) => (
                    <li key={item}>{item}</li>
                  ))}
                </ul>
              </div>
            </div>
          )}

          {error && <p className="message error">{error}</p>}
        </div>
      </section>

      {!drillDown && (
        <section id="halls" className="content-section">
          <div className="section-inner">
            <h2>All halls</h2>
            <p className="section-lead">
              You can also open a hall directly from this list.
            </p>

            {loading && <p className="message">Loading halls...</p>}

            {!loading && (
              <div className="legend">
                <span className="legend-item">
                  <span className="legend-dot legend-free" /> Free
                </span>
                <span className="legend-item">
                  <span className="legend-dot legend-occupied" /> Occupied
                </span>
                <span className="legend-item">
                  <span className="legend-dot legend-maintenance" /> Maintenance
                </span>
              </div>
            )}

            {!loading && (
              <div className="hall-grid">
                {halls.map((hall) => (
                  <button
                    key={hall.id}
                    type="button"
                    className={`hall-box status-${hall.status.toLowerCase()}`}
                    onClick={() => openHall(hall)}
                  >
                    <span className="hall-name">{hall.name}</span>
                    <span className="hall-building">{hall.building}</span>
                    <span className="hall-status">{hall.status}</span>
                  </button>
                ))}
              </div>
            )}
          </div>
        </section>
      )}

      {!drillDown && (
        <section id="contact" className="content-section section-alt">
          <div className="section-inner contact-section">
            <div>
              <h2>Contact &amp; support</h2>
              <p className="section-lead">
                Questions about a hall, incorrect status, or technical issues?
                Reach out to the campus facilities team.
              </p>

              <dl className="contact-list">
                <div>
                  <dt>Address</dt>
                  <dd>
                    Faculty of Computer Science
                    <br />
                    1 Studentska Street, Building A
                    <br />
                    1700 Sofia, Bulgaria
                  </dd>
                </div>
                <div>
                  <dt>Email</dt>
                  <dd>
                    <a href="mailto:hallpassport@university.bg">
                      hallpassport@university.bg
                    </a>
                  </dd>
                </div>
                <div>
                  <dt>Phone</dt>
                  <dd>
                    <a href="tel:+35921234567">+359 2 123 4567</a>
                  </dd>
                </div>
                <div>
                  <dt>Office hours</dt>
                  <dd>
                    Monday – Friday, 08:30 – 17:00
                    <br />
                    Saturday – closed
                  </dd>
                </div>
              </dl>
            </div>

            <aside className="contact-card">
              <h3>Report an issue</h3>
              <p>
                If a hall shows the wrong status or equipment is missing, send a
                short description and the hall number. We aim to respond within
                one business day.
              </p>
              <p className="contact-card-note">
                Example: &ldquo;Hall 204 — projector not working, status still
                shows Free.&rdquo;
              </p>
              <a className="btn btn-primary btn-block" href="mailto:hallpassport@university.bg">
                Send email
              </a>
            </aside>
          </div>
        </section>
      )}

      <SiteFooter />
    </div>
  );
}

export default App;
