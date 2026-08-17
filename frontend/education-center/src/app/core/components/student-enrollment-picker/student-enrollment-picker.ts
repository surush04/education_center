import { CommonModule } from '@angular/common';
import { Component, inject, Input } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AddStudentToGroupRequest, StudentEnrollmentPick } from '../../models/course.models';
import { TeacherCabinetService } from '../../services/auth.service';
import { TranslatePipe } from '../../pipes/translate.pipe';
import { I18nService } from '../../services/i18n.service';

@Component({
  selector: 'app-student-enrollment-picker',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, TranslatePipe],
  templateUrl: './student-enrollment-picker.html',
  styleUrl: './student-enrollment-picker.scss'
})
export class StudentEnrollmentPickerComponent {
  private readonly cabinetService = inject(TeacherCabinetService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  @Input({ required: true }) groupId!: string;

  filter = '';
  completePrevious = true;
  loading = false;
  searched = false;
  loadError = '';
  isNewMode = false;

  searchResults: StudentEnrollmentPick[] = [];
  selectedPick: StudentEnrollmentPick | null = null;

  private searchTimer?: ReturnType<typeof setTimeout>;

  newForm = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    phone: [''],
    email: ['']
  });

  get minChars(): number {
    return 2;
  }

  get canSearch(): boolean {
    return this.filter.trim().length >= this.minChars;
  }

  get showResults(): boolean {
    return this.canSearch && !this.isNewMode && !this.selectedPick && (this.loading || this.searched);
  }

  get showTypeHint(): boolean {
    return !this.canSearch && !this.selectedPick && !this.isNewMode;
  }

  get showNotFoundHint(): boolean {
    return this.canSearch && this.searched && !this.loading && this.searchResults.length === 0 && !this.isNewMode && !this.selectedPick;
  }

  onFilterChange(): void {
    if (this.isNewMode) return;

    if (this.selectedPick && this.filter.trim() !== this.selectedPick.fullName) {
      this.selectedPick = null;
    }

    clearTimeout(this.searchTimer);
    this.loadError = '';
    this.searched = false;
    this.searchResults = [];

    if (!this.canSearch) return;

    this.searchTimer = setTimeout(() => this.search(this.filter.trim()), 320);
  }

  private search(term: string): void {
    this.loading = true;
    this.cabinetService.searchStudentsForEnrollment(term, this.groupId).subscribe({
      next: data => {
        this.searchResults = data;
        this.loading = false;
        this.searched = true;
      },
      error: () => {
        this.loadError = this.i18n.t('common.error');
        this.loading = false;
        this.searched = true;
      }
    });
  }

  pickStudent(pick: StudentEnrollmentPick): void {
    this.selectedPick = pick;
    this.isNewMode = false;
    this.filter = pick.fullName;
    this.searchResults = [];
    this.searched = false;
  }

  clearSelection(): void {
    this.selectedPick = null;
    this.filter = '';
    this.searchResults = [];
    this.searched = false;
  }

  switchToNewStudent(): void {
    this.isNewMode = true;
    this.selectedPick = null;
    this.searchResults = [];
    this.searched = false;
    const parts = this.filter.trim().split(/\s+/).filter(Boolean);
    this.newForm.patchValue({
      firstName: parts[0] ?? '',
      lastName: parts.slice(1).join(' ') ?? '',
      phone: '',
      email: ''
    });
  }

  cancelNewMode(): void {
    this.isNewMode = false;
    this.newForm.reset({ firstName: '', lastName: '', phone: '', email: '' });
  }

  validate(): string | null {
    if (this.isNewMode) {
      if (this.newForm.invalid) return this.i18n.t('courses.errRequired');
      return null;
    }
    if (!this.selectedPick) return this.i18n.t('enrollment.selectStudent');
    return null;
  }

  buildRequest(base: Pick<AddStudentToGroupRequest, 'startDate' | 'customMonthlyFee'>): AddStudentToGroupRequest {
    if (this.isNewMode) {
      const value = this.newForm.getRawValue();
      return {
        firstName: value.firstName!,
        lastName: value.lastName!,
        phone: value.phone || undefined,
        email: value.email || undefined,
        ...base
      };
    }

    const pick = this.selectedPick!;
    const canCompletePrevious = !!pick.activeEnrollmentId && !pick.activeCourseIsArchived;
    return {
      firstName: '',
      lastName: '',
      ...base,
      existingStudentId: pick.studentId,
      completeEnrollmentId: canCompletePrevious && this.completePrevious && pick.activeEnrollmentId
        ? pick.activeEnrollmentId
        : undefined
    };
  }

  reset(): void {
    clearTimeout(this.searchTimer);
    this.filter = '';
    this.completePrevious = true;
    this.loading = false;
    this.searched = false;
    this.loadError = '';
    this.isNewMode = false;
    this.searchResults = [];
    this.selectedPick = null;
    this.newForm.reset({ firstName: '', lastName: '', phone: '', email: '' });
  }
}
