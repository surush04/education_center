export const PermissionKeys = {
  DashboardView: 'dashboard.view',
  StudentsView: 'students.view',
  StudentsCreate: 'students.create',
  StudentsEdit: 'students.edit',
  StudentsDelete: 'students.delete',
  TeachersView: 'teachers.view',
  TeachersCreate: 'teachers.create',
  TeachersEdit: 'teachers.edit',
  TeachersDelete: 'teachers.delete',
  TeachersPermissions: 'teachers.permissions',
  CoursesView: 'courses.view',
  CoursesCreate: 'courses.create',
  CoursesEdit: 'courses.edit',
  CoursesDelete: 'courses.delete',
  CoursesArchive: 'courses.archive',
  LeadsView: 'leads.view',
  LeadsCreate: 'leads.create',
  LeadsEdit: 'leads.edit',
  LeadsDelete: 'leads.delete',
  FinanceView: 'finance.view',
  FinanceCreate: 'finance.create',
  FinanceEdit: 'finance.edit',
  FinanceDelete: 'finance.delete',
  CalendarView: 'calendar.view',
  CalendarEdit: 'calendar.edit',
  CalendarDelete: 'calendar.delete',
  CentersView: 'centers.view',
  CentersCreate: 'centers.create',
  CentersEdit: 'centers.edit',
  CentersDelete: 'centers.delete',
  AdminsView: 'admins.view',
  AdminsCreate: 'admins.create',
  AdminsEdit: 'admins.edit',
  AdminsDelete: 'admins.delete',
  AdminsPermissions: 'admins.permissions',
  RolesManage: 'roles.manage',
  AttendanceView: 'attendance.view',
  AttendanceEdit: 'attendance.edit',
  JournalView: 'journal.view',
  JournalEdit: 'journal.edit',
  JournalPayments: 'journal.payments'
} as const;

export type PermissionKey = typeof PermissionKeys[keyof typeof PermissionKeys];

export interface PermissionAction {
  key: string;
  label: string;
  action: string;
}

export interface PermissionModule {
  module: string;
  label: string;
  actions: PermissionAction[];
}

export interface PermissionCatalog {
  modules: PermissionModule[];
  currentUserPermissions: string[];
}

export interface ManageableUser {
  userId: string;
  username: string;
  displayName: string;
  role: string;
  centerId?: string;
  centerName?: string;
}

export interface UserPermissions {
  userId: string;
  username: string;
  displayName: string;
  role: string;
  permissions: string[];
  defaults: string[];
  usesCustomPermissions: boolean;
}

export interface UpdateUserPermissionsRequest {
  permissions: string[];
}
