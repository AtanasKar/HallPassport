import { useState } from 'react';
import { buildings, CAMPUS_PLAN_IMAGE, type Building } from '../data/buildings';

type CampusMapProps = {
  onSelectBuilding: (building: Building) => void;
};

function toSvgPoints(polygon: [number, number][]) {
  return polygon.map(([x, y]) => `${x},${y}`).join(' ');
}

export function CampusMap({ onSelectBuilding }: CampusMapProps) {
  const [hoveredId, setHoveredId] = useState<string | null>(null);

  const hoveredBuilding = buildings.find((building) => building.id === hoveredId);

  function hover(id: string | null) {
    setHoveredId(id);
  }

  return (
    <div className="campus-map">
      <div className="campus-map-frame">
        <img
          src={CAMPUS_PLAN_IMAGE}
          alt="План на кампуса с университетските сгради"
        />
        <svg
          className="campus-map-overlay"
          viewBox="0 0 100 100"
          preserveAspectRatio="none"
          role="img"
          aria-label="Кликаеми сгради на кампуса"
        >
          {buildings.map((building) => (
            <g
              key={building.id}
              className={hoveredId === building.id ? 'is-hovered' : undefined}
              role="button"
              tabIndex={0}
              aria-label={building.name}
              onClick={() => onSelectBuilding(building)}
              onKeyDown={(event) => {
                if (event.key === 'Enter' || event.key === ' ') {
                  event.preventDefault();
                  onSelectBuilding(building);
                }
              }}
              onMouseEnter={() => hover(building.id)}
              onMouseLeave={() => hover(null)}
              onFocus={() => hover(building.id)}
              onBlur={() => hover(null)}
            >
              <polygon points={toSvgPoints(building.polygon)} />
              <circle cx={building.cx} cy={building.cy} r={building.radius} />
            </g>
          ))}
        </svg>
        <p className="campus-map-hint">
          {hoveredBuilding
            ? hoveredBuilding.name
            : 'Кликни върху номерирана сграда, за да видиш залите'}
        </p>
      </div>

      <ul className="building-chip-list">
        {buildings
          .slice()
          .sort((a, b) => {
            if (a.id === 'sport') {
              return 1;
            }
            if (b.id === 'sport') {
              return -1;
            }
            return Number(a.id) - Number(b.id);
          })
          .map((building) => (
            <li key={building.id}>
              <button
                type="button"
                className={`building-chip${hoveredId === building.id ? ' is-hovered' : ''}`}
                onClick={() => onSelectBuilding(building)}
                onMouseEnter={() => hover(building.id)}
                onMouseLeave={() => hover(null)}
              >
                {building.name}
              </button>
            </li>
          ))}
      </ul>
    </div>
  );
}
