import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { CenterContextService } from '../../core/services/center-context.service';
import { LeadService } from '../../core/services/lead.service';
import { LanguageSwitcherComponent } from '../../core/components/language-switcher/language-switcher';
import { HasPermissionDirective } from '../../core/directives/has-permission.directive';
import { PermissionService } from '../../core/services/permission.service';
import { PermissionKeys } from '../../core/models/permission.models';
import { TranslatePipe } from '../../core/pipes/translate.pipe';
import { AppIconComponent } from '../../core/components/app-icon/app-icon';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, LanguageSwitcherComponent, TranslatePipe, CommonModule, HasPermissionDirective, AppIconComponent],
  templateUrl: './layout.html',
  styleUrl: './layout.scss'
})
export class LayoutComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly permissions = inject(PermissionService);
  private readonly leadService = inject(LeadService);
  private readonly centerContext = inject(CenterContextService);
  private readonly router = inject(Router);
  user = this.auth.currentUser;
  menuOpen = false;
  newLeads = 0;
  logout = () => this.auth.logout();

  ngOnInit(): void {
    if (!this.auth.isOwner || this.centerContext.hasActiveCenter) {
      this.leadService.getNewCount().subscribe({
        next: r => this.newLeads = r.count,
        error: () => {}
      });
    }
  }

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  readonly PermissionKeys = PermissionKeys;

  get canManageRoles(): boolean {
    return this.permissions.canManageRoles();
  }

  get activeCenterName(): string | null {
    return this.centerContext.activeCenter?.name ?? null;
  }

  leaveCenter(): void {
    this.centerContext.leaveCenter();
    this.router.navigate(['/centers']);
  }

  get initials(): string {
    const name = this.user?.displayName?.trim() || '?';
    const parts = name.split(/\s+/);
    if (parts.length >= 2) return (parts[0][0] + parts[1][0]).toUpperCase();
    return name.slice(0, 2).toUpperCase();
  }

  /** Owner already sees center in the banner — pill shows only the person. */
  get headerPrimaryLabel(): string {
    if (this.isOwner && this.activeCenterName) {
      return this.user?.displayName?.trim() || '';
    }
    const center = this.activeCenterName || this.user?.centerName;
    if (center) return center;
    return this.user?.displayName?.trim() || '';
  }

  get headerSecondaryLabel(): string | null {
    if (this.isOwner && this.activeCenterName) return null;
    const center = this.activeCenterName || this.user?.centerName;
    const name = this.user?.displayName?.trim();
    if (center && name && name !== center) return name;
    return null;
  }

  get headerTooltip(): string {
    return [this.headerPrimaryLabel, this.headerSecondaryLabel].filter(Boolean).join(' · ');
  }
}
