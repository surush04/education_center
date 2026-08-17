import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ManageableUser, PermissionModule } from '../../../core/models/permission.models';
import { UserRole } from '../../../core/models/auth.models';
import { AuthService } from '../../../core/services/auth.service';
import { CenterContextService } from '../../../core/services/center-context.service';
import { PermissionApiService } from '../../../core/services/permission.service';
import { RolePermissionsComponent } from '../role-permissions/role-permissions';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';
import { AppIconComponent } from '../../../core/components/app-icon/app-icon';

@Component({
  selector: 'app-roles-page',
  standalone: true,
  imports: [CommonModule, RolePermissionsComponent, TranslatePipe, AppIconComponent],
  templateUrl: './roles-page.html',
  styleUrl: './roles-page.scss'
})
export class RolesPageComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly permissionApi = inject(PermissionApiService);
  private readonly centerContext = inject(CenterContextService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly i18n = inject(I18nService);

  users: ManageableUser[] = [];
  modules: PermissionModule[] = [];
  selectedUserId: string | null = null;
  loading = true;
  error = '';

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  get targetRole(): UserRole {
    return this.isOwner ? UserRole.CenterAdmin : UserRole.Teacher;
  }

  get pageTitleKey(): string {
    return this.isOwner ? 'roles.titleAdmin' : 'roles.titleTeacher';
  }

  get pageSubtitleKey(): string {
    return this.isOwner ? 'roles.subtitleOwner' : 'roles.subtitleAdmin';
  }

  ngOnInit(): void {
    this.permissionApi.getCatalog().subscribe({
      next: catalog => { this.modules = catalog.modules; },
      error: () => {}
    });
    this.loadUsers();
    this.route.queryParamMap.subscribe(params => {
      const userId = params.get('userId');
      if (userId) this.selectedUserId = userId;
    });
  }

  loadUsers(): void {
    this.loading = true;
    this.error = '';
    const centerId = this.isOwner ? this.centerContext.activeCenter?.id : undefined;
    this.permissionApi.getManageableUsers(this.targetRole, centerId).subscribe({
      next: data => {
        this.users = data;
        if (this.selectedUserId && !data.some(u => u.userId === this.selectedUserId)) {
          this.selectedUserId = null;
        }
        this.loading = false;
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('roles.usersLoadError');
        this.loading = false;
      }
    });
  }

  selectUser(userId: string): void {
    this.selectedUserId = userId;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { userId },
      queryParamsHandling: 'merge'
    });
  }
}
