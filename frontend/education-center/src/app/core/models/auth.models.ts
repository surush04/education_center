export enum UserRole {
  Owner = 0,
  CenterAdmin = 1,
  Teacher = 2
}

export type UserRoleValue = UserRole | `${UserRole}` | 'Owner' | 'CenterAdmin' | 'Teacher' | 'Admin';

export function normalizeUserRole(role: UserRoleValue | null | undefined): UserRole {
  if (role === null || role === undefined) return UserRole.CenterAdmin;
  if (typeof role === 'number') return role;
  if (typeof role === 'string') {
    const numeric = Number(role);
    if (!Number.isNaN(numeric) && numeric in UserRole) return numeric as UserRole;
    const map: Record<string, UserRole> = {
      Owner: UserRole.Owner,
      CenterAdmin: UserRole.CenterAdmin,
      Teacher: UserRole.Teacher,
      Admin: UserRole.CenterAdmin
    };
    return map[role] ?? UserRole.CenterAdmin;
  }
  return UserRole.CenterAdmin;
}



export enum AttendanceStatus {

  Absent = 0,

  Present = 1

}



export interface LoginRequest {

  username: string;

  password: string;

}



export interface LoginResponse {

  accessToken: string;

  expiresAt: string;

  role: UserRoleValue;

  username: string;

  displayName: string;

  teacherId?: string;

  centerId?: string;

  centerName?: string;

  canManagePayments: boolean;
  permissions?: string[];
}



export interface UserProfile {

  id: string;

  username: string;

  role: UserRoleValue;

  displayName: string;

  teacherId?: string;

  centerId?: string;

  centerName?: string;

  canManagePayments: boolean;
  permissions?: string[];
}



export interface Teacher {

  id: string;

  firstName: string;

  lastName: string;

  fullName: string;

  phone?: string;

  subject?: string;

  isActive: boolean;

  showOnWebsite: boolean;

  hasLogin: boolean;

  username?: string;

  userAccountId?: string;

  canManagePayments: boolean;

  groups: TeacherGroup[];

}



export interface TeacherGroup {

  id: string;

  name: string;

  courseId: string;

  courseName: string;

}



export interface CreateTeacherRequest {

  firstName: string;

  lastName: string;

  phone?: string;

  subject?: string;

  username: string;

  password: string;

}



export interface TeacherCabinetGroup {

  groupId: string;

  groupName: string;

  courseId: string;

  courseName: string;

  studentCount: number;

  scheduleDays: string;

  startTime: string;

  endTime?: string;

  scheduleLabel: string;

}



export interface AttendanceStudentRow {

  enrollmentId: string;

  studentId: string;

  studentName: string;

  status?: AttendanceStatus;

  attendanceRecordId?: string;

}



export interface GroupAttendance {

  groupId: string;

  groupName: string;

  courseName: string;

  date: string;

  students: AttendanceStudentRow[];

}


