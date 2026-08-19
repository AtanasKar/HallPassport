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
