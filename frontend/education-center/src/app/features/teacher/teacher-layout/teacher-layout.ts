import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { LanguageSwitcherComponent } from '../../../core/components/language-switcher/language-switcher';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';

@Component({
  selector: 'app-teacher-layout',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, LanguageSwitcherComponent, TranslatePipe],
  templateUrl: './teacher-layout.html',
  styleUrl: './teacher-layout.scss'
})
export class TeacherLayoutComponent {
  private readonly auth = inject(AuthService);
  user = this.auth.currentUser;
  logout = () => this.auth.logout();

  get initials(): string {
    const name = this.user?.displayName?.trim() || '?';
    const parts = name.split(/\s+/);
    if (parts.length >= 2) return (parts[0][0] + parts[1][0]).toUpperCase();
    return name.slice(0, 2).toUpperCase();
  }
}
