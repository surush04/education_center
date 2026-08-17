import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { UserRole, normalizeUserRole } from '../../../core/models/auth.models';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly i18n = inject(I18nService);

  error = '';
  loading = false;

  form = this.fb.group({
    username: ['', Validators.required],
    password: ['', Validators.required]
  });

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;
    this.error = '';
    const value = this.form.getRawValue();
    this.auth.login({ username: value.username!, password: value.password! }).subscribe({
      next: res => {
        this.loading = false;
        const role = normalizeUserRole(res.role);
        if (role === UserRole.Teacher) {
          this.router.navigate(['/teacher']);
        } else if (role === UserRole.Owner) {
          this.router.navigate(['/centers']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: () => {
        this.error = this.i18n.t('login.invalidCredentials');
        this.loading = false;
      }
    });
  }
}
