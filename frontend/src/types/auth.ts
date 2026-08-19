export type UserRole = 'Student' | 'Teacher' | 'BuildingManager' | 'Administrator';

export type AuthUser = {
  id: number;
  username: string;
  fullName: string;
  role: UserRole;
  department?: string | null;
};

export type LoginResponse = {
  token: string;
  user: AuthUser;
};
