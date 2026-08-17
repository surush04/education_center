import { HttpClient, HttpHeaders, HttpInterceptorFn } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import {
  AttendanceStatus,
  CreateTeacherRequest,
  GroupAttendance,
  LoginRequest,
  LoginResponse,
  Teacher,
  TeacherCabinetGroup,
  UserProfile,
  UserRole,
  normalizeUserRole
} from '../models/auth.models';

const TOKEN_KEY = 'ec_token';
const USER_KEY = 'ec_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = 'http://localhost:5080/api/auth';
  private readonly userSubject = new BehaviorSubject<UserProfile | null>(this.loadUser());

  user$ = this.userSubject.asObservable();

  get token(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  get currentUser(): UserProfile | null {
    return this.userSubject.value;
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }

  get isAdmin(): boolean {
    return this.isCenterAdmin;
  }

  get isCenterAdmin(): boolean {
    return this.currentUser?.role === UserRole.CenterAdmin;
  }

  get isOwner(): boolean {
    return this.currentUser?.role === UserRole.Owner;
  }

  get isTeacher(): boolean {
    return this.currentUser?.role === UserRole.Teacher;
  }

  get canManagePayments(): boolean {
    return !!this.currentUser?.canManagePayments;
  }

  hasPermission(permission: string): boolean {
    const user = this.currentUser;
    if (!user) return false;
    if (normalizeUserRole(user.role) === UserRole.Owner) return true;
    return (user.permissions ?? []).includes(permission);
  }

  updateStoredPermissions(permissions: string[]): void {
    const user = this.currentUser;
    if (!user) return;
    const updated = { ...user, permissions };
    localStorage.setItem(USER_KEY, JSON.stringify(updated));
    this.userSubject.next(updated);
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/login`, request).pipe(
      tap(response => {
        localStorage.setItem(TOKEN_KEY, response.accessToken);
        const profile: UserProfile = {
          id: '',
          username: response.username,
          role: normalizeUserRole(response.role),
          displayName: response.displayName,
          teacherId: response.teacherId,
          centerId: response.centerId,
          centerName: response.centerName,
          canManagePayments: response.canManagePayments,
          permissions: response.permissions ?? []
        };
        localStorage.setItem(USER_KEY, JSON.stringify(profile));
        this.userSubject.next(profile);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.userSubject.next(null);
    this.router.navigate(['/login']);
  }

  loadProfile(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${this.baseUrl}/me`).pipe(
      tap(profile => {
        const normalized: UserProfile = { ...profile, role: normalizeUserRole(profile.role) };
        localStorage.setItem(USER_KEY, JSON.stringify(normalized));
        this.userSubject.next(normalized);
      })
    );
  }

  private loadUser(): UserProfile | null {
    const raw = localStorage.getItem(USER_KEY);
    if (!raw) return null;
    const profile = JSON.parse(raw) as UserProfile;
    return { ...profile, role: normalizeUserRole(profile.role) };
  }
}

@Injectable({ providedIn: 'root' })
export class TeacherAdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5080/api/teachers';

  getTeachers() {
    return this.http.get<Teacher[]>(this.baseUrl);
  }

  createTeacher(dto: CreateTeacherRequest) {
    return this.http.post<Teacher>(this.baseUrl, dto);
  }

  updateCredentials(teacherId: string, dto: { username: string; password: string }) {
    return this.http.put<Teacher>(`${this.baseUrl}/${teacherId}/credentials`, dto);
  }

  assignGroups(teacherId: string, groupIds: string[]) {
    return this.http.put(`${this.baseUrl}/${teacherId}/groups`, { groupIds });
  }

  setPaymentAccess(teacherId: string, canManagePayments: boolean) {
    return this.http.put(`${this.baseUrl}/${teacherId}/payment-access`, { canManagePayments });
  }
}

@Injectable({ providedIn: 'root' })
export class TeacherCabinetService {
  private readonly http = inject(HttpClient);

  getMyGroups() {
    return this.http.get<TeacherCabinetGroup[]>('http://localhost:5080/api/teacher/my-groups');
  }

  getAttendance(groupId: string, date: string) {
    return this.http.get<GroupAttendance>(`http://localhost:5080/api/attendance?groupId=${groupId}&date=${date}`);
  }

  saveAttendance(groupId: string, date: string, items: { enrollmentId: string; status: AttendanceStatus; note?: string }[]) {
    return this.http.post('http://localhost:5080/api/attendance', { groupId, date, items });
  }

  getGroupStudents(groupId: string) {
    return this.http.get<import('../models/course.models').GroupStudent[]>(`http://localhost:5080/api/groups/${groupId}/students`);
  }

  addStudentToGroup(groupId: string, dto: import('../models/course.models').AddStudentToGroupRequest) {
    return this.http.post<import('../models/course.models').GroupStudent>(`http://localhost:5080/api/groups/${groupId}/students`, dto);
  }

  searchStudentsForEnrollment(search: string, groupId: string) {
    return this.http.get<import('../models/course.models').StudentEnrollmentPick[]>(
      'http://localhost:5080/api/students/for-enrollment',
      { params: { search, groupId } }
    );
  }

  getGroupJournal(groupId: string) {
    return this.http.get<import('../models/journal.models').GroupJournal>(`http://localhost:5080/api/groups/${groupId}/journal`);
  }

  saveJournalAttendanceCell(groupId: string, dto: import('../models/journal.models').SaveJournalAttendanceCellRequest) {
    return this.http.post(`http://localhost:5080/api/groups/${groupId}/journal/attendance`, dto);
  }

  updateEnrollmentJournal(enrollmentId: string, dto: import('../models/journal.models').UpdateEnrollmentJournalRequest) {
    return this.http.put(`http://localhost:5080/api/groups/enrollments/${enrollmentId}/journal`, dto);
  }

  updateGroupStudent(enrollmentId: string, dto: import('../models/student.models').UpdateGroupStudentRequest) {
    return this.http.put(`http://localhost:5080/api/groups/enrollments/${enrollmentId}/student`, dto);
  }
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem(TOKEN_KEY);
  const headers: Record<string, string> = {};

  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  const rawUser = localStorage.getItem(USER_KEY);
  const user = rawUser ? JSON.parse(rawUser) as UserProfile : null;
  const activeCenterId = sessionStorage.getItem('ec_active_center_id');
  const isOwner = user ? normalizeUserRole(user.role) === UserRole.Owner : false;

  if (isOwner && activeCenterId) {
    headers['X-Center-Id'] = activeCenterId;
  }

  if (Object.keys(headers).length > 0) {
    req = req.clone({ setHeaders: headers });
  }

  return next(req);
};
