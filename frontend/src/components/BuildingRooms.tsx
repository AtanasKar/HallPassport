import type { Building } from '../data/buildings';
import type { HallSummary } from '../types/hall';
import { FloorScheme } from './FloorScheme';

type BuildingRoomsProps = {
  building: Building;
  halls: HallSummary[];
  onBack: () => void;
  onSelectHall: (hall: HallSummary) => void;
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
        Назад към картата на кампуса
      </button>

      <h2>{building.name}</h2>
      <p className="section-lead">Кликни върху стая на етажната схема.</p>

      <FloorScheme
        key={building.id}
        buildingName={building.name}
        halls={halls}
        onSelectHall={onSelectHall}
      />
    </div>
  );
}
