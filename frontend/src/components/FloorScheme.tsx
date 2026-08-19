import { useMemo, useState } from 'react';
import type { HallSummary } from '../types/hall';
import { translateStatus } from '../utils/labels';

type FloorSchemeProps = {
  buildingName: string;
  halls: HallSummary[];
  onSelectHall: (hall: HallSummary) => void;
};

type Cell =
  | { kind: 'room'; col: number; row: number; hall: HallSummary }
  | { kind: 'service'; col: number; row: number; label: string }
  | { kind: 'corridor'; col: number; row: number; colSpan?: number; rowSpan?: number; label?: string }
  | { kind: 'void'; col: number; row: number };

const ROOM_SLOTS: [number, number][] = [
  [2, 1],
  [3, 1],
  [4, 1],
  [5, 1],
  [6, 1],
  [7, 1],
  [8, 1],
  [9, 1],
  [2, 3],
  [3, 3],
  [4, 3],
  [6, 3],
  [7, 3],
  [8, 3],
  [9, 3],
  [3, 4],
  [4, 4],
  [6, 4],
];

function statusClass(status: string) {
  return `status-${status.toLowerCase()}`;
}

function padRooms(rooms: HallSummary[], buildingName: string, floor: number): HallSummary[] {
  const filled = [...rooms];
  const statuses = ['Free', 'Occupied', 'Free', 'UnderMaintenance'];

  while (filled.length < ROOM_SLOTS.length) {
    const index = filled.length;
    const roomNumber = `${floor}${String(index + 1).padStart(2, '0')}`;
    filled.push({
      id: -(floor * 100 + index + 1),
      roomNumber,
      name: `Зала ${roomNumber}`,
      building: buildingName,
      floor,
      maxCapacity: 6,
      status: statuses[index % statuses.length],
      roomType: 'Учебна зала',
      description: `Зала ${roomNumber} в ${buildingName}.`,
    });
  }

  return filled.slice(0, ROOM_SLOTS.length);
}

function buildLayout(rooms: HallSummary[]): { cols: number; rows: number; cells: Cell[] } {
  const cells: Cell[] = [];

  ROOM_SLOTS.forEach(([col, row], index) => {
    cells.push({ kind: 'room', col, row, hall: rooms[index] });
  });

  cells.push(
    { kind: 'service', col: 1, row: 1, label: 'Стълбище' },
    { kind: 'service', col: 10, row: 1, label: 'Стълбище' },
    { kind: 'service', col: 1, row: 2, label: 'Стълбище' },
    { kind: 'service', col: 1, row: 3, label: 'WC' },
    { kind: 'service', col: 10, row: 3, label: 'Асансьор' },
    { kind: 'corridor', col: 2, row: 2, colSpan: 9, label: 'Коридор' },
    { kind: 'corridor', col: 5, row: 3, rowSpan: 2 },
    { kind: 'void', col: 1, row: 4 },
    { kind: 'void', col: 2, row: 4 },
    { kind: 'void', col: 7, row: 4 },
    { kind: 'void', col: 8, row: 4 },
    { kind: 'void', col: 9, row: 4 },
    { kind: 'void', col: 10, row: 4 },
  );

  return { cols: 10, rows: 4, cells };
}

export function FloorScheme({ buildingName, halls, onSelectHall }: FloorSchemeProps) {
  const floors = useMemo(() => {
    const unique = [...new Set(halls.map((hall) => hall.floor))].sort((a, b) => a - b);
    return unique.length > 0 ? unique : [1];
  }, [halls]);

  const [floor, setFloor] = useState(floors[0] ?? 1);

  const roomsOnFloor = padRooms(
    halls
      .filter((hall) => hall.floor === floor)
      .filter((hall) => hall.roomNumber !== `${floor}12` && hall.roomNumber !== `${floor}19`)
      .sort((a, b) => a.roomNumber.localeCompare(b.roomNumber, undefined, { numeric: true })),
    buildingName,
    floor,
  );

  const layout = buildLayout(roomsOnFloor);

  return (
    <div className="floor-scheme">
      {floors.length > 1 && (
        <div className="floor-tabs">
          {floors.map((item) => (
            <button
              key={item}
              type="button"
              className={`floor-tab${item === floor ? ' is-active' : ''}`}
              onClick={() => setFloor(item)}
            >
              Етаж {item}
            </button>
          ))}
        </div>
      )}

      <div
        className="floor-board"
        style={{
          gridTemplateColumns: `repeat(${layout.cols}, 4.5rem)`,
          gridTemplateRows: `repeat(${layout.rows}, 4.5rem)`,
        }}
      >
        {layout.cells.map((cell, index) => {
          if (cell.kind === 'void') {
            return (
              <div
                key={`void-${index}`}
                className="floor-cell is-void"
                style={{ gridColumn: cell.col, gridRow: cell.row }}
              />
            );
          }

          if (cell.kind === 'room') {
            return (
              <button
                key={`${cell.hall.id}-${cell.col}-${cell.row}`}
                type="button"
                className={`floor-cell floor-room ${statusClass(cell.hall.status)}`}
                style={{ gridColumn: cell.col, gridRow: cell.row }}
                onClick={() => onSelectHall(cell.hall)}
                title={translateStatus(cell.hall.status)}
              >
                {cell.hall.roomNumber}
              </button>
            );
          }

          if (cell.kind === 'corridor') {
            return (
              <div
                key={`corridor-${index}`}
                className="floor-cell is-corridor"
                style={{
                  gridColumn: `${cell.col} / span ${cell.colSpan ?? 1}`,
                  gridRow: `${cell.row} / span ${cell.rowSpan ?? 1}`,
                }}
              >
                {cell.label}
              </div>
            );
          }

          return (
            <div
              key={`service-${index}`}
              className="floor-cell is-service"
              style={{ gridColumn: cell.col, gridRow: cell.row }}
            >
              {cell.label}
            </div>
          );
        })}
      </div>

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
    </div>
  );
}
