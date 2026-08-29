import type { UserRole } from '../types/auth';

export function canViewSchedule(role: UserRole | null) {
  return role === 'Teacher' || role === 'BuildingManager' || role === 'Administrator';
}

export function canViewAccessRights(role: UserRole | null) {
  return role === 'Teacher' || role === 'BuildingManager' || role === 'Administrator';
}

export function canViewAdminInfo(role: UserRole | null) {
  return role === 'BuildingManager' || role === 'Administrator';
}

export function canManageHalls(role: UserRole | null) {
  return role === 'BuildingManager' || role === 'Administrator';
}

/** Teacher, building manager and administrator can add a class into the hall timetable. */
export function canAddClass(role: UserRole | null) {
  return role === 'Teacher' || role === 'BuildingManager' || role === 'Administrator';
}

/** Building manager and administrator can ban halls from use for hours or full days. */
export function canRestrictHall(role: UserRole | null) {
  return role === 'BuildingManager' || role === 'Administrator';
}

/** Manager/admin can remove any timetable class; teacher only their own. */
export function canRemoveAnyClass(role: UserRole | null) {
  return role === 'BuildingManager' || role === 'Administrator';
}
