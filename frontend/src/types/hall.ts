// Lightweight hall (returned by GET /api/halls)
export interface HallSummary {
  id: number;
  roomNumber: string;
  name: string;
  building: string;
  floor: number;
  maxCapacity: number;
  status: string;
  roomType: string;
  description: string;
}

// Full hall details (returned by GET /api/halls/:id)
export interface HallDetail extends HallSummary {
  facultyOrDepartment?: string;
  responsiblePerson?: string;

  recommendedCapacity?: number;
  seatingPlaces?: number;
  workStations?: number;
  computerStations?: number;
  purpose?: string;
  allowedActivityTypes?: string;
  suitableForLectures: boolean;
  suitableForExercises: boolean;
  suitableForExams: boolean;
  suitableForLabWork: boolean;
  suitableForMeetingsAndEvents: boolean;

  furniture?: HallFurniture;
  equipment: HallEquipmentItem[];

  hasInternet: boolean;
  hasWiredNetwork: boolean;
  hasWifi: boolean;
  wifiNetworkName?: string;

  unavailabilityReason?: string;
  restrictionStart?: string;
  restrictionEnd?: string;
  expectedRestorationDate?: string;
  statusNote?: string;

  schedule: ScheduleEntry[];
  weeklyAvailability: WeeklyAvailabilityEntry[];
  weeklyClasses: WeeklyClassEntry[];
  accessRights: AccessRightEntry[];
  authorizedUserGroups: AuthorizedUserGroupEntry[];
  statusRestrictions: StatusRestriction[];
  history: HallHistoryEntry[];

  ownerUnit?: string;
  materiallyResponsiblePerson?: string;
  inventoryNumbers?: string;
  usageRules?: string;
  workingHours?: string;
  accessMode?: string;
  requiresKeyOrCard: boolean;
  authorizedPersons?: string;
  reservationPriority: number;
  allowedUserGroups?: string;
  internalNotes?: string;
  lastModifiedBy?: string;

  createdAt: string;
  updatedAt: string;
}

export interface HallFurniture {
  hasTeacherDesk: boolean;
  hasStudentDesks: boolean;
  hasCabinets: boolean;
  hasWardrobes: boolean;
  hasBookShelves: boolean;
  hasWhiteboard: boolean;
  hasChalkboard: boolean;
  furnitureIsMovable: boolean;
  furnitureCondition?: string;
}

export interface HallEquipmentItem {
  id: number;
  equipmentType: string;
  brand?: string;
  model?: string;
  quantity: number;
  condition?: string;
  notes?: string;
}

export interface ScheduleEntry {
  id: number;
  startTime: string;
  endTime: string;
  isRecurring: boolean;
  recurrencePattern?: string;
  teacher?: string;
  subject?: string;
  studentGroup?: string;
  activityType?: string;
  reservationPurpose?: string;
  reservationStatus: string;
  createdBy?: string;
  requiresAdminApproval: boolean;
  changeOrCancelReason?: string;
  createdAt: string;
}

export interface StatusRestriction {
  id: number;
  status: string;
  reason?: string;
  startDate: string;
  endDate?: string;
  expectedRestoration?: string;
  note?: string;
  createdBy?: string;
  createdAt: string;
}

export interface WeeklyAvailabilityEntry {
  id: number;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
  isAvailable: boolean;
  note?: string;
}

export interface WeeklyClassEntry {
  id: number;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
  subject: string;
  activityType?: string;
  studentGroup?: string;
  teacher?: string;
  isHighlighted: boolean;
  createdByUserId?: number | null;
}

export interface AccessRightEntry {
  id: number;
  accessMode: string;
  reservationPriority: number;
  canReserve: boolean;
  note?: string;
}

export interface AuthorizedUserGroupEntry {
  id: number;
  priority: number;
  canReserve: boolean;
  userGroupId: number;
}

export interface HallHistoryEntry {
  id: number;
  action: string;
  details?: string;
  performedBy?: string;
  performedAt: string;
}
