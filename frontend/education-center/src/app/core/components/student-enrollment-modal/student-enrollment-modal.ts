import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, Input, OnChanges, Output, SimpleChanges, ViewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { StudentEnrollmentPickerComponent } from '../student-enrollment-picker/student-enrollment-picker';
import { TranslatePipe } from '../../pipes/translate.pipe';
import { I18nService } from '../../services/i18n.service';
import { TeacherCabinetService } from '../../services/auth.service';

@Component({
  selector: 'app-student-enrollment-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe, StudentEnrollmentPickerComponent],
  templateUrl: './student-enrollment-modal.html',
  styleUrl: './student-enrollment-modal.scss'
})
export class StudentEnrollmentModalComponent implements OnChanges {
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);
  private readonly cabinetService = inject(TeacherCabinetService);

  @Input({ required: true }) groupId!: string;
  @Input() visible = false;
  @Input() subtitle = '';
  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<string>();

  @ViewChild(StudentEnrollmentPickerComponent) picker?: StudentEnrollmentPickerComponent;

  saving = false;
  error = '';

  form = this.fb.group({
    startDate: [new Date().toISOString().slice(0, 10)],
    customMonthlyFee: ['', [Validators.required, Validators.min(1)]]
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['visible']?.currentValue === true) {
      queueMicrotask(() => this.reset());
    }
  }

  close(): void {
    if (this.saving) return;
    this.error = '';
    this.closed.emit();
  }

  onOverlayClick(): void {
    this.close();
  }

  submit(): void {
    const picker = this.picker;
    if (!picker || this.saving) return;

    const validationError = picker.validate();
    if (validationError) {
      this.error = validationError;
      return;
    }

    const value = this.form.getRawValue();
    if (!value.customMonthlyFee || Number(value.customMonthlyFee) < 1) {
      this.error = this.i18n.t('enrollment.feeRequired');
      return;
    }
    const base = {
      startDate: value.startDate || undefined,
      customMonthlyFee: Number(value.customMonthlyFee)
    };
    const request = picker.buildRequest(base);
    const successKey = picker.isNewMode ? 'enrollment.addedNew' : 'enrollment.addedContinuing';

    this.saving = true;
    this.error = '';
    this.cabinetService.addStudentToGroup(this.groupId, request).subscribe({
      next: () => {
        this.saving = false;
        const message = this.i18n.t(successKey);
        this.reset();
        this.saved.emit(message);
      },
      error: err => {
        this.saving = false;
        this.error = err.error?.message || this.i18n.t('common.error');
      }
    });
  }

  reset(): void {
    this.form.reset({ startDate: new Date().toISOString().slice(0, 10), customMonthlyFee: '' });
    this.picker?.reset();
    this.error = '';
  }
}
