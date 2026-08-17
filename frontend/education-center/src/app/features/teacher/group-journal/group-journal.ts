import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AttendanceStatus } from '../../../core/models/auth.models';
import { GroupJournal, GroupJournalAttendanceCell, GroupJournalRow, PaymentStatus } from '../../../core/models/journal.models';
import { AuthService, TeacherCabinetService } from '../../../core/services/auth.service';
import { PaymentDialogComponent } from '../../finance/payment-dialog/payment-dialog';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';
import { StudentEnrollmentModalComponent } from '../../../core/components/student-enrollment-modal/student-enrollment-modal';

@Component({
  selector: 'app-group-journal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, RouterLink, PaymentDialogComponent, TranslatePipe, StudentEnrollmentModalComponent],
  templateUrl: './group-journal.html',
  styleUrl: './group-journal.scss'
})
export class GroupJournalComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly cabinetService = inject(TeacherCabinetService);
  private readonly authService = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  groupId = '';
  journal: GroupJournal | null = null;
  message = '';
  error = '';
  showEnrollModal = false;
  editTarget: GroupJournalRow | null = null;
  reasonDraft = '';
  reasonTarget: { enrollmentId: string; date: string } | null = null;
  paymentDialogVisible = false;
  selectedPeriodId: string | null = null;
  PaymentStatus = PaymentStatus;
  AttendanceStatus = AttendanceStatus;

  editForm = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    phone: [''],
    email: [''],
    startDate: [''],
    customMonthlyFee: ['']
  });

  get isAdmin(): boolean {
    return this.authService.isOwner || this.authService.isCenterAdmin;
  }

  get backLink(): string {
    return this.isAdmin ? '/courses' : '/teacher';
  }

  get canEditAttendance(): boolean {
    return !this.isAdmin && !this.journal?.isArchived;
  }

  get canAddStudent(): boolean {
    return !this.journal?.isArchived;
  }

  get canEditPayments(): boolean {
    return !this.journal?.isArchived && (this.isAdmin || this.authService.canManagePayments);
  }

  get canEditStudent(): boolean {
    return this.isAdmin && !this.journal?.isArchived;
  }

  ngOnInit(): void {
    this.groupId = this.route.snapshot.paramMap.get('groupId')!;
    this.load();
    const editId = this.route.snapshot.queryParamMap.get('edit');
    if (editId) {
      this.pendingEditId = editId;
    }
  }

  private pendingEditId: string | null = null;

  load(): void {
    this.cabinetService.getGroupJournal(this.groupId).subscribe({
      next: data => {
        this.journal = data;
        if (this.pendingEditId) {
          const row = data.rows.find(r => r.enrollmentId === this.pendingEditId);
          if (row) this.openEdit(row);
          this.pendingEditId = null;
        }
      },
      error: () => this.error = 'Журнал бор нашуд.'
    });
  }

  cellValue(cell: GroupJournalAttendanceCell): string {
    if (cell.status === AttendanceStatus.Present) return 'present';
    if (cell.status === AttendanceStatus.Absent) return 'absent';
    return '';
  }

  onCellSelect(row: GroupJournalRow, cell: GroupJournalAttendanceCell, value: string): void {
    if (!this.canEditAttendance) return;
    const date = cell.date.slice(0, 10);

    if (value === '') {
      this.clearCell(row.enrollmentId, date);
      return;
    }

    if (value === 'present') {
      this.saveCell(row.enrollmentId, date, AttendanceStatus.Present);
      return;
    }

    if (value === 'absent') {
      this.reasonTarget = { enrollmentId: row.enrollmentId, date };
      this.reasonDraft = cell.note || '';
    }
  }

  markAbsent(): void {
    if (!this.reasonTarget) return;
    this.saveCell(
      this.reasonTarget.enrollmentId,
      this.reasonTarget.date,
      AttendanceStatus.Absent,
      this.reasonDraft.trim() || undefined
    );
    this.reasonTarget = null;
    this.reasonDraft = '';
  }

  cancelReason(): void {
    this.reasonTarget = null;
    this.reasonDraft = '';
    this.load();
  }

  saveCell(enrollmentId: string, date: string, status: AttendanceStatus, note?: string): void {
    this.cabinetService.saveJournalAttendanceCell(this.groupId, { enrollmentId, date, status, note }).subscribe({
      next: () => this.load(),
      error: () => this.error = 'Сабт нашуд.'
    });
  }

  clearCell(enrollmentId: string, date: string): void {
    this.cabinetService.saveJournalAttendanceCell(this.groupId, { enrollmentId, date, clear: true }).subscribe({
      next: () => this.load(),
      error: () => this.error = 'Сабт нашуд.'
    });
  }

  openPayment(row: GroupJournalRow): void {
    if (!this.canEditPayments || !row.payment.paymentPeriodId) return;
    this.selectedPeriodId = row.payment.paymentPeriodId;
    this.paymentDialogVisible = true;
  }

  onPaymentSaved(): void {
    this.load();
  }

  saveCompletion(row: GroupJournalRow, value: string): void {
    if (!this.canEditAttendance) return;
    const percent = value === '' ? undefined : Math.min(100, Math.max(0, Number(value)));
    this.cabinetService.updateEnrollmentJournal(row.enrollmentId, { completionPercent: percent }).subscribe({
      next: () => {
        row.completionPercent = percent;
        this.message = percent === 100 ? 'Курс барои ин донишҷӯ хатм шуд.' : '';
      },
      error: () => this.error = 'Фоиз сабт нашуд.'
    });
  }

  get enrollSubtitle(): string {
    if (!this.journal) return '';
    return `${this.journal.courseName} · ${this.journal.groupName}`;
  }

  onStudentEnrolled(message: string): void {
    this.message = message;
    this.showEnrollModal = false;
    this.load();
  }

  openEdit(row: GroupJournalRow): void {
    if (!this.canEditStudent) return;
    this.editTarget = row;
    this.editForm.patchValue({
      firstName: row.firstName,
      lastName: row.lastName,
      phone: row.phone || '',
      email: row.email || '',
      startDate: row.startDate?.slice(0, 10) || '',
      customMonthlyFee: row.customMonthlyFee != null ? String(row.customMonthlyFee) : ''
    });
  }

  closeEdit(): void {
    this.editTarget = null;
    this.error = '';
  }

  saveEdit(): void {
    if (!this.editTarget || this.editForm.invalid) return;
    const value = this.editForm.getRawValue();
    this.cabinetService.updateGroupStudent(this.editTarget.enrollmentId, {
      firstName: value.firstName!,
      lastName: value.lastName!,
      phone: value.phone || undefined,
      email: value.email || undefined,
      startDate: value.startDate || undefined,
      customMonthlyFee: value.customMonthlyFee ? Number(value.customMonthlyFee) : undefined
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('students.updated');
        this.editTarget = null;
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  paymentClass(status: PaymentStatus): string {
    if (status === PaymentStatus.Paid) return 'paid';
    if (status === PaymentStatus.PartiallyPaid) return 'partial';
    return 'unpaid';
  }
}
