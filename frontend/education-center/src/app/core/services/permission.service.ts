import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  ManageableUser,
  PermissionCatalog,
  UpdateUserPermissionsRequest,
  UserPermissions
} from '../models/permission.models';
import { UserRole } from '../models/auth.models';
import { AuthService } from './auth.service';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class PermissionApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api/permissions');

  getCatalog(): Observable<PermissionCatalog> {
    return this.http.get<PermissionCatalog>(`${this.baseUrl}/catalog`);
  }

  getManageableUsers(role: UserRole, centerId?: string): Observable<ManageableUser[]> {
    let params = new HttpParams().set('role', role);
    if (centerId) params = params.set('centerId', centerId);
    return this.http.get<ManageableUser[]>(`${this.baseUrl}/manageable-users`, { params });
  }

  getUserPermissions(userId: string): Observable<UserPermissions> {
    return this.http.get<UserPermissions>(`${this.baseUrl}/users/${userId}`);
  }

  updateUserPermissions(userId: string, dto: UpdateUserPermissionsRequest): Observable<UserPermissions> {
    return this.http.put<UserPermissions>(`${this.baseUrl}/users/${userId}`, dto);
  }
}

@Injectable({ providedIn: 'root' })
export class PermissionService {
  private readonly auth = inject(AuthService);

  has(permission: string): boolean {
    return this.auth.hasPermission(permission);
  }

  canView(module: string): boolean {
    return this.has(`${module}.view`);
  }

  canCreate(module: string): boolean {
    return this.has(`${module}.create`);
  }

  canEdit(module: string): boolean {
    return this.has(`${module}.edit`);
  }

  canDelete(module: string): boolean {
    return this.has(`${module}.delete`);
  }

  canManageRoles(): boolean {
    return this.auth.isOwner || this.has('roles.manage') || this.has('admins.permissions') || this.has('teachers.permissions');
  }
}
