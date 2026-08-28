import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { CenterContextService } from '../../core/services/center-context.service';
import { LeadService } from '../../core/services/lead.service';
import { UserAccountMenuComponent } from '../../core/components/user-account-menu/user-account-menu';
import { HasPermissionDirective } from '../../core/directives/has-permission.directive';
import { PermissionService } from '../../core/services/permission.service';
import { PermissionKeys } from '../../core/models/permission.models';
import { TranslatePipe } from '../../core/pipes/translate.pipe';
import { AppIconComponent } from '../../core/components/app-icon/app-icon';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, UserAccountMenuComponent, TranslatePipe, CommonModule, HasPermissionDirective, AppIconComponent],
  templateUrl: './layout.html',
  styleUrl: './layout.scss'
})
export class LayoutComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly permissions = inject(PermissionService);
  private readonly leadService = inject(LeadService);
  private readonly centerContext = inject(CenterContextService);
  user = this.auth.currentUser;
  menuOpen = false;
  newLeads = 0;

  ngOnInit(): void {
    this.leadService.getNewCount().subscribe({
      next: r => this.newLeads = r.count,
      error: () => {}
    });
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
}
