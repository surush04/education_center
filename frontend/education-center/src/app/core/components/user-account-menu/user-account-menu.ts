import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Lang } from '../../i18n/translations';
import { TranslatePipe } from '../../pipes/translate.pipe';
import { AuthService } from '../../services/auth.service';
import { CenterContextService } from '../../services/center-context.service';
import { I18nService } from '../../services/i18n.service';
import { AppIconComponent } from '../app-icon/app-icon';

@Component({
  selector: 'app-user-account-menu',
  standalone: true,
  imports: [CommonModule, TranslatePipe, AppIconComponent],
  templateUrl: './user-account-menu.html',
  styleUrl: './user-account-menu.scss'
})
export class UserAccountMenuComponent {
  private readonly auth = inject(AuthService);
  private readonly centerContext = inject(CenterContextService);
  readonly i18n = inject(I18nService);
  private readonly router = inject(Router);

  menuOpen = false;
  readonly langs: Lang[] = ['tg', 'ru', 'en'];

  get user() {
    return this.auth.currentUser;
  }

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  get activeCenterName(): string | null {
    return this.centerContext.activeCenter?.name ?? null;
  }

  get showLeaveCenter(): boolean {
    return this.isOwner && !!this.activeCenterName;
  }

  get initials(): string {
    const name = this.user?.displayName?.trim() || '?';
    const parts = name.split(/\s+/);
    if (parts.length >= 2) return (parts[0][0] + parts[1][0]).toUpperCase();
    return name.slice(0, 2).toUpperCase();
  }

  get displayName(): string {
    return this.user?.displayName?.trim() || '—';
  }

  get centerLabel(): string | null {
    if (this.activeCenterName) return this.activeCenterName;
    return this.user?.centerName || null;
  }

  get roleLabel(): string {
    if (this.auth.isOwner) return 'Owner';
    if (this.auth.isCenterAdmin) return 'Admin';
    if (this.auth.isTeacher) return 'Teacher';
    return '';
  }

  toggleMenu(event: Event): void {
    event.stopPropagation();
    this.menuOpen = !this.menuOpen;
  }

  closeMenu(): void {
    this.menuOpen = false;
  }

  pickLang(code: Lang): void {
    this.i18n.setLang(code);
  }

  leaveCenter(): void {
    this.centerContext.leaveCenter();
    this.closeMenu();
    this.router.navigate(['/centers']);
  }

  logout(): void {
    this.closeMenu();
    this.auth.logout();
  }
}
