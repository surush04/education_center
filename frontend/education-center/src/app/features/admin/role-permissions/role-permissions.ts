import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges, inject } from '@angular/core';
import { AppIconComponent, AppIconName } from '../../../core/components/app-icon/app-icon';
import { PermissionModule, UserPermissions } from '../../../core/models/permission.models';
import { PermissionApiService } from '../../../core/services/permission.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

const MODULE_ICONS: Record<string, AppIconName> = {
  dashboard: 'dashboard', students: 'students', teachers: 'teachers', courses: 'courses', leads: 'leads',
  finance: 'finance', calendar: 'calendar', attendance: 'attendance', journal: 'journal', roles: 'roles',
  centers: 'centers', admins: 'admins'
};

const ACTION_ICONS: Record<string, AppIconName> = {
  view: 'view', create: 'create', edit: 'edit', delete: 'delete', archive: 'archive',
  permissions: 'permissions', manage: 'manage', payments: 'payments'
};

@Component({
  selector: 'app-role-permissions',
  standalone: true,
  imports: [CommonModule, TranslatePipe, AppIconComponent],
  templateUrl: './role-permissions.html',
  styleUrl: './role-permissions.scss'
})
export class RolePermissionsComponent implements OnChanges {
  private readonly permissionApi = inject(PermissionApiService);
  private readonly i18n = inject(I18nService);

  @Input() userId: string | null = null;
  @Input() modules: PermissionModule[] = [];
  @Output() saved = new EventEmitter<UserPermissions>();

  loading = false;
  saving = false;
  error = '';
  message = '';
  selected = new Set<string>();
  userInfo: UserPermissions | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['userId'] && this.userId) {
      this.loadUser();
    }
  }

  loadUser(): void {
    if (!this.userId) return;
    this.loading = true;
    this.error = '';
    this.permissionApi.getUserPermissions(this.userId).subscribe({
      next: data => {
        this.userInfo = data;
        this.selected = new Set(data.permissions);
        this.loading = false;
      },
      error: () => {
        this.error = this.i18n.t('roles.loadError');
        this.loading = false;
      }
    });
  }

  moduleLabel(module: string): string {
    return this.i18n.t(`roles.module.${module}`) || module;
  }

  actionLabel(action: string): string {
    return this.i18n.t(`roles.action.${action}`) || action;
  }

  moduleIcon(module: string): AppIconName {
    return MODULE_ICONS[module] ?? 'manage';
  }

  actionIcon(action: string): AppIconName {
    return ACTION_ICONS[action] ?? 'manage';
  }

  isChecked(key: string): boolean {
    return this.selected.has(key);
  }

  toggle(key: string, checked: boolean): void {
    if (checked) this.selected.add(key);
    else this.selected.delete(key);
  }

  toggleModule(module: PermissionModule, checked: boolean): void {
    module.actions.forEach(a => this.toggle(a.key, checked));
  }

  moduleChecked(module: PermissionModule): boolean {
    return module.actions.every(a => this.selected.has(a.key));
  }

  moduleIndeterminate(module: PermissionModule): boolean {
    const count = module.actions.filter(a => this.selected.has(a.key)).length;
    return count > 0 && count < module.actions.length;
  }

  resetDefaults(): void {
    if (!this.userInfo) return;
    this.selected = new Set(this.userInfo.defaults);
  }

  save(): void {
    if (!this.userId) return;
    this.saving = true;
    this.error = '';
    this.message = '';
    this.permissionApi.updateUserPermissions(this.userId, {
      permissions: Array.from(this.selected)
    }).subscribe({
      next: data => {
        this.userInfo = data;
        this.selected = new Set(data.permissions);
        this.message = this.i18n.t('roles.saved');
        this.saving = false;
        this.saved.emit(data);
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('roles.saveError');
        this.saving = false;
      }
    });
  }
}
