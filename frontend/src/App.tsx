import { useEffect, useMemo, useState } from 'react';
import { AddClassForm } from './components/AddClassForm';
import { BuildingRooms } from './components/BuildingRooms';
import { CampusMap } from './components/CampusMap';
import { LoginPanel } from './components/LoginPanel';
import { RestrictHallForm } from './components/RestrictHallForm';
import { SiteFooter } from './components/SiteFooter';
import { SiteHeader } from './components/SiteHeader';
import { WeeklySchedule } from './components/WeeklySchedule';
import { useAuth } from './context/AuthContext';
import { buildings, type Building } from './data/buildings';
import type { HallSummary, HallDetail, WeeklyClassEntry, StatusRestriction } from './types/hall';
import {
  translateAccessMode,
  translateDay,
  translateReservationStatus,
  translateRole,
  translateStatus,
  yesNo,
} from './utils/labels';
import {
  canAddClass,
  canRemoveAnyClass,
  canRestrictHall,
  canViewAccessRights,
  canViewAdminInfo,
  canViewSchedule,
} from './utils/permissions';

function scrollToSection(sectionId: string) {
  const element = document.getElementById(sectionId);
  if (element) {
    element.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}

function formatDateTime(value?: string) {
  if (!value) return '—';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return date.toLocaleString('bg-BG');
}

function App() {
  const { user, authFetch } = useAuth();
  const [halls, setHalls] = useState<HallSummary[]>([]);
  const [selectedBuilding, setSelectedBuilding] = useState<Building | null>(null);
  const [selectedHall, setSelectedHall] = useState<HallDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [hallSearch, setHallSearch] = useState('');
  const [buildingFilter, setBuildingFilter] = useState('all');
  const [statusFilter, setStatusFilter] = useState('all');
  const [floorFilter, setFloorFilter] = useState('all');
  const [pendingSection, setPendingSection] = useState<string | null>(null);

  const drillDown = selectedBuilding !== null || selectedHall !== null;
  const userRole = user?.role ?? null;
  const showSchedule = canViewSchedule(userRole);
  const showAccessRights = canViewAccessRights(userRole);
  const showAdminInfo = canViewAdminInfo(userRole);
  const showAddClass = canAddClass(userRole);
  const showRestrictHall = canRestrictHall(userRole);
  const allowRemoveAnyClass = canRemoveAnyClass(userRole);

  useEffect(() => {
    fetch('/api/halls')
      .then((response) => {
        if (!response.ok) {
          throw new Error('Could not load halls');
        }
        return response.json();
      })
      .then((data: HallSummary[]) => {
        setHalls(data);
        setLoading(false);
      })
      .catch(() => {
        setError('Неуспешно зареждане на залите. API сървърът работи ли?');
        setLoading(false);
      });
  }, []);

  useEffect(() => {
    if (!pendingSection) return;

    // Wait until drill-down sections are closed and the target is in the DOM.
    if (drillDown && pendingSection !== 'map') return;

    const frame = window.requestAnimationFrame(() => {
      scrollToSection(pendingSection);
      setPendingSection(null);
    });

    return () => window.cancelAnimationFrame(frame);
  }, [pendingSection, drillDown, user]);

  async function openHall(hall: HallSummary) {
    setError('');
    const building = buildings.find((item) => item.name === hall.building);
    setSelectedBuilding(building ?? selectedBuilding);

    try {
      const response = await fetch(`/api/halls/${hall.id}`);
      if (!response.ok) throw new Error('Hall not found');
      const detail: HallDetail = await response.json();
      setSelectedHall(detail);
      scrollToSection('map');
    } catch {
      setError('Неуспешно зареждане на детайлите за залата.');
    }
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
    setSelectedBuilding(null);
    setSelectedHall(null);
    setPendingSection(sectionId);
  }

  const freeCount = halls.filter((h) => h.status === 'Free').length;
  const occupiedCount = halls.filter((h) => h.status === 'Occupied').length;
  const buildingHalls = selectedBuilding
    ? halls.filter((hall) => hall.building === selectedBuilding.name)
    : [];
  const buildingOptions = useMemo(
    () => [...new Set(halls.map((hall) => hall.building))].sort((a, b) => a.localeCompare(b, 'bg')),
    [halls],
  );
  const statusOptions = useMemo(
    () => [...new Set(halls.map((hall) => hall.status))].sort((a, b) => a.localeCompare(b)),
    [halls],
  );
  const floorOptions = useMemo(() => [...new Set(halls.map((hall) => hall.floor))].sort((a, b) => a - b), [halls]);
  const filteredHalls = useMemo(() => {
    const query = hallSearch.trim().toLowerCase();
    return halls
      .filter((hall) => buildingFilter === 'all' || hall.building === buildingFilter)
      .filter((hall) => statusFilter === 'all' || hall.status === statusFilter)
      .filter((hall) => floorFilter === 'all' || String(hall.floor) === floorFilter)
      .filter((hall) => {
        if (!query) return true;
        return `${hall.name} ${hall.building} ${hall.roomNumber}`.toLowerCase().includes(query);
      })
      .sort((a, b) => {
        const byBuilding = a.building.localeCompare(b.building, 'bg');
        if (byBuilding !== 0) return byBuilding;
        if (a.floor !== b.floor) return a.floor - b.floor;
        return a.roomNumber.localeCompare(b.roomNumber, undefined, { numeric: true });
      });
  }, [halls, hallSearch, buildingFilter, statusFilter, floorFilter]);
  const groupedFilteredHalls = useMemo(() => {
    const buildingMap = new Map<string, Map<number, HallSummary[]>>();

    for (const hall of filteredHalls) {
      let floorMap = buildingMap.get(hall.building);
      if (!floorMap) {
        floorMap = new Map();
        buildingMap.set(hall.building, floorMap);
      }

      const floorHalls = floorMap.get(hall.floor);
      if (floorHalls) {
        floorHalls.push(hall);
      } else {
        floorMap.set(hall.floor, [hall]);
      }
    }

    return Array.from(buildingMap.entries())
      .sort(([a], [b]) => a.localeCompare(b, 'bg'))
      .map(([building, floorMap]) => {
        const floors = Array.from(floorMap.entries())
          .sort(([a], [b]) => a - b)
          .map(([floor, floorHalls]) => ({
            floor,
            halls: floorHalls.sort((a, b) =>
              a.roomNumber.localeCompare(b.roomNumber, undefined, { numeric: true }),
            ),
          }));

        return {
          building,
          floors,
          totalCount: floors.reduce((sum, item) => sum + item.halls.length, 0),
        };
      });
  }, [filteredHalls]);

  return (
    <div className="site">
      <SiteHeader onNavigate={navigate} />

      {!drillDown && (
        <>
          <section id="home" className="hero">
            <div className="hero-inner">
              <p className="hero-tag">Система за статус на университетските зали</p>
              <h1>Разгледай корпусите, провери графика и получавай актуална информация за всяка промяна.</h1>
              <p className="hero-text">
                Паспорт на залите показва кои аудитории, лаборатории и семинарни
                зали са свободни, заети или в профилактика в целия кампус.
              </p>
              <div className="hero-actions">
                <button
                  type="button"
                  className="btn btn-primary"
                  onClick={() => navigate('map')}
                >
                  Отвори картата на кампуса
                </button>
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => navigate('about')}
                >
                  Научи повече
                </button>
              </div>
            </div>

            {!loading && halls.length > 0 && (
              <div className="hero-stats">
                <div className="stat-card">
                  <span className="stat-value">{halls.length}</span>
                  <span className="stat-label">Общо зали</span>
                </div>
                <div className="stat-card stat-free">
                  <span className="stat-value">{freeCount}</span>
                  <span className="stat-label">Свободни сега</span>
                </div>
                <div className="stat-card stat-occupied">
                  <span className="stat-value">{occupiedCount}</span>
                  <span className="stat-label">Заети</span>
                </div>
              </div>
            )}
          </section>

          <section id="about" className="content-section section-alt">
            <div className="section-inner">
              <h2>За проекта</h2>
              <p className="section-lead">
                Паспорт на залите е уеб приложение, разработено като дипломен
                проект, за да помага на университетската общност бързо да проверява
                наличността на зали без да обхожда целия кампус.
              </p>
              <div className="info-grid">
                <article className="info-card">
                  <h3>За студенти</h3>
                  <p>
                    Пропуснал си занятие или искаш да посетиш друго, което ти е интересно? Разгледай предстоящите занятия и провери къде и кога ще се проведат.
                  </p>
                </article>
                <article className="info-card">
                  <h3>За преподаватели</h3>
                  <p>
                    Преподаватели и администратори могат да проверяват статуса на
                    залите при планиране на допълнителни занятия, изпити или
                    гост-лекции.
                  </p>
                </article>
                <article className="info-card">
                  <h3>За посетители</h3>
                  <p>
                    Гости на събития в университета могат да намерят правилната сграда и зала лесно чрез картата на сайта.
                  </p>
                </article>
              </div>
            </div>
          </section>

          <section className="content-section">
            <div className="section-inner">
              <h2>Как работи</h2>
              <ol className="steps-list">
                <li>
                  <strong>Отвори картата на кампуса</strong> — кликни върху корпус
                  на плана.
                </li>
                <li>
                  <strong>Избери стая</strong> — виж залите в сградата и текущия
                  им статус.
                </li>
                <li>
                  <strong>Прегледай детайлите</strong> — капацитет, етаж, оборудване
                  и дали залата е свободна, заета или в профилактика.
                </li>
              </ol>
              <p className="notice-box">
                Показаните тук данни са примерни за разработка. В финалната версия
                статусите ще се обновяват от университетската система за разписание.
              </p>
            </div>
          </section>
        </>
      )}

      <section id="map" className="content-section section-alt">
        <div className="section-inner">
          {!selectedBuilding && !selectedHall && (
            <>
              <h2>Карта на кампуса</h2>
              <p className="section-lead">
                Кликни върху сграда на плана или използвай списъка под изображението.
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
                  ? `Назад към ${selectedBuilding.name}`
                  : 'Назад към картата на кампуса'}
              </button>

              <h3>{selectedHall.name}</h3>
              <p className={`detail-status status-${selectedHall.status.toLowerCase()}`}>
                {translateStatus(selectedHall.status)}
              </p>

              <dl className="detail-list">
                <div>
                  <dt>Корпус</dt>
                  <dd>{selectedHall.building}</dd>
                </div>
                <div>
                  <dt>Етаж</dt>
                  <dd>{selectedHall.floor}</dd>
                </div>
                <div>
                  <dt>Тип стая</dt>
                  <dd>{selectedHall.roomType}</dd>
                </div>
                <div>
                  <dt>Максимален капацитет</dt>
                  <dd>{selectedHall.maxCapacity} места</dd>
                </div>
                {selectedHall.recommendedCapacity && (
                  <div>
                    <dt>Препоръчителен капацитет</dt>
                    <dd>{selectedHall.recommendedCapacity} места</dd>
                  </div>
                )}
                {selectedHall.computerStations && (
                  <div>
                    <dt>Компютърни места</dt>
                    <dd>{selectedHall.computerStations}</dd>
                  </div>
                )}
                {selectedHall.purpose && (
                  <div>
                    <dt>Предназначение</dt>
                    <dd>{selectedHall.purpose}</dd>
                  </div>
                )}
              </dl>

              <p className="detail-description">{selectedHall.description}</p>

              {user && (
                <p className="role-notice">
                  Влязъл си като <strong>{translateRole(user.role)}</strong>.
                  {!showAdminInfo && ' Някои административни секции са скрити за твоята роля.'}
                </p>
              )}

              {!user && (
                <p className="role-notice">
                  Влез в системата, за да видиш разширена информация според ролята си.
                </p>
              )}

              <div className="detail-tags">
                {selectedHall.suitableForLectures && <span className="tag">Лекции</span>}
                {selectedHall.suitableForExercises && <span className="tag">Упражнения</span>}
                {selectedHall.suitableForExams && <span className="tag">Изпити</span>}
                {selectedHall.suitableForLabWork && <span className="tag">Лабораторни</span>}
                {selectedHall.suitableForMeetingsAndEvents && <span className="tag">Събития</span>}
              </div>

              <div className="equipment weekly-schedule-section">
                <h4>Седмично разписание</h4>
                <WeeklySchedule
                  classes={selectedHall.weeklyClasses ?? []}
                  restrictions={selectedHall.statusRestrictions ?? []}
                  currentUserId={user?.id}
                  canRemoveAny={allowRemoveAnyClass}
                  onRemoveClass={
                    showAddClass
                      ? async (classId) => {
                          const response = await authFetch(
                            `/api/halls/${selectedHall.id}/weekly-classes/${classId}`,
                            { method: 'DELETE' },
                          );
                          if (response.status === 403) {
                            return 'Можеш да махаш само занятия, които ти си добавил.';
                          }
                          if (!response.ok) {
                            return 'Неуспешно премахване на занятието.';
                          }
                          setSelectedHall({
                            ...selectedHall,
                            weeklyClasses: (selectedHall.weeklyClasses ?? []).filter(
                              (item) => item.id !== classId,
                            ),
                          });
                          return null;
                        }
                      : undefined
                  }
                />
              </div>

              {showAddClass && (
                <AddClassForm
                  hallId={selectedHall.id}
                  onAdded={(entry: WeeklyClassEntry) => {
                    setSelectedHall({
                      ...selectedHall,
                      weeklyClasses: [...(selectedHall.weeklyClasses ?? []), entry],
                    });
                  }}
                />
              )}

              {showRestrictHall && (
                <RestrictHallForm
                  hallId={selectedHall.id}
                  onCreated={(restriction: StatusRestriction, hallStatus: string) => {
                    setSelectedHall({
                      ...selectedHall,
                      status: hallStatus,
                      statusRestrictions: [...(selectedHall.statusRestrictions ?? []), restriction],
                    });
                    setHalls((prev) =>
                      prev.map((hall) =>
                        hall.id === selectedHall.id ? { ...hall, status: hallStatus } : hall,
                      ),
                    );
                  }}
                />
              )}

              {(showRestrictHall || showAdminInfo) && (selectedHall.statusRestrictions?.length ?? 0) > 0 && (
                <div className="equipment">
                  <h4>Ограничения / забрани</h4>
                  <ul className="restriction-list">
                    {selectedHall.statusRestrictions.map((restriction) => (
                      <li key={restriction.id}>
                        <div>
                          <strong>{translateStatus(restriction.status)}</strong>
                          {': '}
                          {formatDateTime(restriction.startDate)} - {formatDateTime(restriction.endDate)}
                          {restriction.reason ? ` | ${restriction.reason}` : ''}
                          {restriction.note ? ` | ${restriction.note}` : ''}
                        </div>
                        {showRestrictHall && (
                          <button
                            type="button"
                            className="restriction-remove"
                            onClick={async () => {
                              const response = await authFetch(
                                `/api/halls/${selectedHall.id}/restrictions/${restriction.id}`,
                                { method: 'DELETE' },
                              );
                              if (!response.ok) {
                                setError('Неуспешно премахване на забраната.');
                                return;
                              }
                              const data = (await response.json()) as { hallStatus?: string };
                              const nextStatus = data.hallStatus ?? selectedHall.status;
                              setSelectedHall({
                                ...selectedHall,
                                status: nextStatus,
                                statusRestrictions: selectedHall.statusRestrictions.filter(
                                  (item) => item.id !== restriction.id,
                                ),
                              });
                              setHalls((prev) =>
                                prev.map((hall) =>
                                  hall.id === selectedHall.id ? { ...hall, status: nextStatus } : hall,
                                ),
                              );
                            }}
                          >
                            Премахни
                          </button>
                        )}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {selectedHall.furniture && (
                <div className="equipment">
                  <h4>Мебели</h4>
                  <ul>
                    {selectedHall.furniture.hasTeacherDesk && <li>Бюро за преподавател</li>}
                    {selectedHall.furniture.hasStudentDesks && <li>Ученически бюра</li>}
                    {selectedHall.furniture.hasWhiteboard && <li>Бяла дъска</li>}
                    {selectedHall.furniture.hasChalkboard && <li>Дъска за мел</li>}
                    {selectedHall.furniture.hasCabinets && <li>Шкафове</li>}
                    {selectedHall.furniture.hasBookShelves && <li>Библиотечни рафтове</li>}
                    {selectedHall.furniture.hasWardrobes && <li>Гардероби</li>}
                  </ul>
                  {selectedHall.furniture.furnitureCondition && (
                    <p className="detail-description">
                      Състояние: {selectedHall.furniture.furnitureCondition}
                      {selectedHall.furniture.furnitureIsMovable ? ' (подвижни)' : ' (фиксирани)'}
                    </p>
                  )}
                </div>
              )}

              {selectedHall.equipment.length > 0 && (
                <div className="equipment">
                  <h4>Оборудване</h4>
                  <ul>
                    {selectedHall.equipment.map((item) => (
                      <li key={item.id}>
                        {item.equipmentType}
                        {item.quantity > 1 ? ` ×${item.quantity}` : ''}
                        {item.condition ? ` — ${item.condition}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              <div className="equipment">
                <h4>Свързаност</h4>
                <ul>
                  {selectedHall.hasWifi && (
                    <li>
                      Wi-Fi
                      {selectedHall.wifiNetworkName ? `: ${selectedHall.wifiNetworkName}` : ''}
                    </li>
                  )}
                  {selectedHall.hasWiredNetwork && <li>Кабелна мрежа</li>}
                  {selectedHall.hasInternet && <li>Интернет достъп</li>}
                </ul>
              </div>

              {showSchedule && selectedHall.weeklyAvailability.length > 0 && (
                <div className="equipment">
                  <h4>Седмична наличност</h4>
                  <ul>
                    {selectedHall.weeklyAvailability.map((slot) => (
                      <li key={slot.id}>
                        {translateDay(slot.dayOfWeek)}: {slot.startTime} - {slot.endTime}
                        {slot.isAvailable ? ' (свободна)' : ' (заета)'}
                        {slot.note ? ` — ${slot.note}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showSchedule && selectedHall.schedule.length > 0 && (
                <div className="equipment">
                  <h4>Резервации / разписание</h4>
                  <ul>
                    {selectedHall.schedule.map((entry) => (
                      <li key={entry.id}>
                        {formatDateTime(entry.startTime)} - {formatDateTime(entry.endTime)}
                        {entry.subject ? ` | ${entry.subject}` : ''}
                        {entry.teacher ? ` | ${entry.teacher}` : ''}
                        {entry.reservationStatus
                          ? ` | ${translateReservationStatus(entry.reservationStatus)}`
                          : ''}
                        {entry.activityType ? ` | ${entry.activityType}` : ''}
                        {entry.recurrencePattern ? ` | ${entry.recurrencePattern}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showAdminInfo && selectedHall.statusRestrictions.length > 0 && !showRestrictHall && (
                <div className="equipment">
                  <h4>Ограничения на статуса</h4>
                  <ul>
                    {selectedHall.statusRestrictions.map((restriction) => (
                      <li key={restriction.id}>
                        {translateStatus(restriction.status)}: {formatDateTime(restriction.startDate)} -{' '}
                        {formatDateTime(restriction.endDate)}
                        {restriction.reason ? ` | ${restriction.reason}` : ''}
                        {restriction.note ? ` | ${restriction.note}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showAccessRights && selectedHall.accessRights.length > 0 && (
                <div className="equipment">
                  <h4>Права за достъп</h4>
                  <ul>
                    {selectedHall.accessRights.map((right) => (
                      <li key={right.id}>
                        {translateAccessMode(right.accessMode)} | приоритет: {right.reservationPriority} | резервация:{' '}
                        {yesNo(right.canReserve)}
                        {right.note ? ` | ${right.note}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showAccessRights && selectedHall.authorizedUserGroups.length > 0 && (
                <div className="equipment">
                  <h4>Оторизирани групи</h4>
                  <ul>
                    {selectedHall.authorizedUserGroups.map((group) => (
                      <li key={group.id}>
                        група №{group.userGroupId} | приоритет: {group.priority} | резервация:{' '}
                        {yesNo(group.canReserve)}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showAdminInfo && selectedHall.history.length > 0 && (
                <div className="equipment">
                  <h4>История</h4>
                  <ul>
                    {selectedHall.history.map((item) => (
                      <li key={item.id}>
                        {formatDateTime(item.performedAt)} | {item.action}
                        {item.performedBy ? ` | от: ${item.performedBy}` : ''}
                        {item.details ? ` | ${item.details}` : ''}
                      </li>
                    ))}
                  </ul>
                </div>
              )}

              {showAdminInfo && (
              <div className="equipment">
                <h4>Административна информация</h4>
                <ul>
                  {selectedHall.ownerUnit && <li>Стопанска единица: {selectedHall.ownerUnit}</li>}
                  {selectedHall.materiallyResponsiblePerson && (
                    <li>Материално отговорно лице: {selectedHall.materiallyResponsiblePerson}</li>
                  )}
                  {selectedHall.inventoryNumbers && (
                    <li>Инвентарни номера: {selectedHall.inventoryNumbers}</li>
                  )}
                  {selectedHall.usageRules && <li>Правила за ползване: {selectedHall.usageRules}</li>}
                  {selectedHall.accessMode && (
                    <li>Режим на достъп: {translateAccessMode(selectedHall.accessMode)}</li>
                  )}
                  {selectedHall.authorizedPersons && (
                    <li>Оторизирани лица: {selectedHall.authorizedPersons}</li>
                  )}
                  <li>Приоритет на резервация: {selectedHall.reservationPriority}</li>
                  {selectedHall.allowedUserGroups && (
                    <li>Разрешени потребителски групи: {selectedHall.allowedUserGroups}</li>
                  )}
                  {selectedHall.internalNotes && (
                    <li>Вътрешни бележки: {selectedHall.internalNotes}</li>
                  )}
                  {selectedHall.lastModifiedBy && (
                    <li>Последна промяна от: {selectedHall.lastModifiedBy}</li>
                  )}
                  <li>Създадена: {formatDateTime(selectedHall.createdAt)}</li>
                  <li>Обновена: {formatDateTime(selectedHall.updatedAt)}</li>
                </ul>
              </div>
              )}

              {selectedHall.workingHours && (
                <p className="detail-description">Работно време: {selectedHall.workingHours}</p>
              )}
              {selectedHall.requiresKeyOrCard && (
                <p className="detail-description">Достъпът изисква ключ или карта.</p>
              )}
            </div>
          )}

          {error && <p className="message error">{error}</p>}
        </div>
      </section>

      {!drillDown && (
        <section id="halls" className="content-section">
          <div className="section-inner">
            <h2>Всички зали</h2>
            <p className="section-lead">
              Можеш да търсиш, филтрираш и отваряш зали директно от компактния списък.
            </p>

            {loading && <p className="message">Зареждане на залите...</p>}

            {!loading && (
              <div className="legend">
                <span className="legend-item">
                  <span className="legend-dot legend-free" /> Свободна
                </span>
                <span className="legend-item">
                  <span className="legend-dot legend-occupied" /> Заета
                </span>
                <span className="legend-item">
                  <span className="legend-dot legend-maintenance" /> В профилактика
                </span>
              </div>
            )}

            {!loading && (
              <div className="hall-browser">
                <div className="hall-filters">
                  <label>
                    Търсене
                    <input
                      type="search"
                      value={hallSearch}
                      onChange={(event) => setHallSearch(event.target.value)}
                      placeholder="Номер, име или корпус"
                    />
                  </label>
                  <label>
                    Корпус
                    <select value={buildingFilter} onChange={(event) => setBuildingFilter(event.target.value)}>
                      <option value="all">Всички</option>
                      {buildingOptions.map((building) => (
                        <option key={building} value={building}>
                          {building}
                        </option>
                      ))}
                    </select>
                  </label>
                  <label>
                    Статус
                    <select value={statusFilter} onChange={(event) => setStatusFilter(event.target.value)}>
                      <option value="all">Всички</option>
                      {statusOptions.map((status) => (
                        <option key={status} value={status}>
                          {translateStatus(status)}
                        </option>
                      ))}
                    </select>
                  </label>
                  <label>
                    Етаж
                    <select value={floorFilter} onChange={(event) => setFloorFilter(event.target.value)}>
                      <option value="all">Всички</option>
                      {floorOptions.map((floor) => (
                        <option key={floor} value={String(floor)}>
                          Етаж {floor}
                        </option>
                      ))}
                    </select>
                  </label>
                </div>

                <p className="hall-browser-result">Намерени зали: {filteredHalls.length}</p>

                {filteredHalls.length === 0 && (
                  <p className="message">Няма зали по избраните филтри.</p>
                )}

                {groupedFilteredHalls.map(({ building, floors, totalCount }) => (
                  <details key={building} className="hall-group">
                    <summary>
                      <span>{building}</span>
                      <span>{totalCount} зали</span>
                    </summary>
                    {floors.map(({ floor, halls: floorHalls }) => (
                      <details key={`${building}-${floor}`} className="hall-subgroup">
                        <summary>
                          <span>Етаж {floor}</span>
                          <span>{floorHalls.length} зали</span>
                        </summary>
                        <div className="hall-list">
                          {floorHalls.map((hall) => (
                            <button
                              key={hall.id}
                              type="button"
                              className={`hall-row status-${hall.status.toLowerCase()}`}
                              onClick={() => openHall(hall)}
                            >
                              <span className="hall-row-main">
                                <strong>{hall.name}</strong>
                                <small>{hall.roomType}</small>
                              </span>
                              <span className="hall-row-status">{translateStatus(hall.status)}</span>
                            </button>
                          ))}
                        </div>
                      </details>
                    ))}
                  </details>
                ))}
              </div>
            )}
          </div>
        </section>
      )}

      {!drillDown && !user && (
        <section id="login" className="content-section section-alt">
          <div className="section-inner login-section">
            <div>
              <h2>Вход в системата</h2>
              <p className="section-lead">
                Влез с потребителско име и парола, за да видиш информация според ролята си —
                студент, преподавател, управител на сградата или администратор.
              </p>
            </div>
            <LoginPanel />
          </div>
        </section>
      )}

      <SiteFooter />
    </div>
  );
}

export default App;
