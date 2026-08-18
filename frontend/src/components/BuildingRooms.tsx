import type { Building } from '../data/buildings';
import type { Hall } from '../types/hall';
import { FloorScheme } from './FloorScheme';

type BuildingRoomsProps = {
  building: Building;
  halls: Hall[];
  onBack: () => void;
  onSelectHall: (hall: Hall) => void;
};

export function BuildingRooms({
  building,
  halls,
  onBack,
  onSelectHall,
}: BuildingRoomsProps) {
  return (
    <div className="building-rooms">
      <button type="button" className="back-button" onClick={onBack}>
        Back to campus map
      </button>

      <h2>{building.name}</h2>
      <p className="section-lead">Click a room on the floor plan.</p>

      <FloorScheme
        key={building.id}
        buildingName={building.name}
        halls={halls}
        onSelectHall={onSelectHall}
      />
    </div>
  );
}
