import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService, TeacherAdminService } from '../../../core/services/auth.service';
import { Teacher } from '../../../core/models/auth.models';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';
import { PermissionKeys } from '../../../core/models/permission.models';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';
import { AppIconComponent } from '../../../core/components/app-icon/app-icon';

@Component({
  selector: 'app-teachers-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe, HasPermissionDirective, AppIconComponent],
  templateUrl: './teachers-admin.html',
  styleUrl: './teachers-admin.scss'
})
export class TeachersAdminComponent implements OnInit {
  private readonly teacherService = inject(TeacherAdminService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  readonly PermissionKeys = PermissionKeys;

  teachers: Teacher[] = [];
  showModal = false;
  showCredentialsModal = false;
  selectedTeacher: Teacher | null = null;
  message = '';
  error = '';

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    phone: [''],
    subject: ['', Validators.required],
    username: ['', Validators.required],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  credentialsForm = this.fb.group({
    username: ['', Validators.required],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  get canEditTeachers(): boolean {
    return this.auth.isOwner || this.auth.hasPermission(PermissionKeys.TeachersEdit);
  }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.teacherService.getTeachers().subscribe(t => this.teachers = t);
  }

  openModal(): void {
    this.error = '';
    this.message = '';
    this.form.reset();
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.error = '';
  }

  openCredentialsModal(teacher: Teacher): void {
    if (!teacher.hasLogin) return;
    this.selectedTeacher = teacher;
    this.credentialsForm.reset({
      username: teacher.username ?? '',
      password: ''
    });
    this.error = '';
    this.showCredentialsModal = true;
  }

  closeCredentialsModal(): void {
    this.showCredentialsModal = false;
    this.selectedTeacher = null;
    this.error = '';
  }

  toggleActive(teacher: Teacher): void {
    this.teacherService.setStatus(teacher.id, { isActive: !teacher.isActive }).subscribe({
      next: updated => {
        teacher.isActive = updated.isActive;
        this.message = this.i18n.t('teachers.statusUpdated');
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  toggleWebsite(teacher: Teacher): void {
    this.teacherService.setStatus(teacher.id, { showOnWebsite: !teacher.showOnWebsite }).subscribe({
      next: updated => {
        teacher.showOnWebsite = updated.showOnWebsite;
        this.message = this.i18n.t('teachers.statusUpdated');
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  togglePaymentAccess(teacher: Teacher): void {
    if (!teacher.hasLogin) return;
    const next = !teacher.canManagePayments;
    this.teacherService.setPaymentAccess(teacher.id, next).subscribe({
      next: () => {
        teacher.canManagePayments = next;
        this.message = teacher.fullName + (next ? this.i18n.t('teachers.payment.granted') : this.i18n.t('teachers.payment.revoked'));
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  create(): void {
    if (this.form.invalid) return;
    this.message = '';
    this.error = '';
    const value = this.form.getRawValue();
    this.teacherService.createTeacher({
      firstName: value.firstName!,
      lastName: value.lastName!,
      phone: value.phone || undefined,
      subject: value.subject!,
      username: value.username!,
      password: value.password!
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('teachers.created');
        this.showModal = false;
        this.form.reset();
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  saveCredentials(): void {
    if (!this.selectedTeacher || this.credentialsForm.invalid) return;
    const value = this.credentialsForm.getRawValue();
    this.teacherService.updateCredentials(this.selectedTeacher.id, {
      username: value.username!,
      password: value.password!
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('teachers.credentialsUpdated');
        this.showCredentialsModal = false;
        this.selectedTeacher = null;
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }
}
