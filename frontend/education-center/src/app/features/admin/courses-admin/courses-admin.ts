import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AdminGroupCard, Course, DayScheduleItem } from '../../../core/models/course.models';
import { CourseAdminService } from '../../../core/services/course.service';
import { Teacher } from '../../../core/models/auth.models';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';
import { PermissionKeys } from '../../../core/models/permission.models';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

const WEEK_DAY_IDS = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'] as const;
const WEEK_DAY_KEYS: Record<(typeof WEEK_DAY_IDS)[number], string> = {
  Mon: 'courses.day.mon',
  Tue: 'courses.day.tue',
  Wed: 'courses.day.wed',
  Thu: 'courses.day.thu',
  Fri: 'courses.day.fri',
  Sat: 'courses.day.sat',
  Sun: 'courses.day.sun'
};

const DEFAULT_START = '09:00';
const DEFAULT_END = '10:30';

@Component({
  selector: 'app-courses-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, TranslatePipe, HasPermissionDirective],
  templateUrl: './courses-admin.html',
  styleUrl: './courses-admin.scss'
})
export class CoursesAdminComponent implements OnInit {
  private readonly courseService = inject(CourseAdminService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  courses: Course[] = [];
  activeGroups: AdminGroupCard[] = [];
  archivedGroups: AdminGroupCard[] = [];
  teachers: Teacher[] = [];
  daySchedules: DayScheduleItem[] = [];
  activeTab: 'active' | 'archive' = 'active';
  showModal = false;
  message = '';
  error = '';
  readonly PermissionKeys = PermissionKeys;

  get weekDays() {
    return WEEK_DAY_IDS.map(id => ({
      id,
      label: this.i18n.t(WEEK_DAY_KEYS[id])
    }));
  }

  form = this.fb.group({
    name: ['', Validators.required],
    description: [''],
    defaultMonthlyFee: [500, [Validators.required, Validators.min(1)]],
    durationMonths: [6, [Validators.required, Validators.min(1)]],
    teacherId: ['', Validators.required],
    groupName: ['']
  });

  ngOnInit(): void {
    this.load();
    this.courseService.getTeachers().subscribe(t => this.teachers = t);
  }

  load(): void {
    this.courseService.getCourses().subscribe(c => {
      this.courses = c;
      this.rebuildGroups();
    });
  }

  rebuildGroups(): void {
    const all: AdminGroupCard[] = [];
    for (const course of this.courses) {
      for (const group of course.groups) {
        all.push({
          groupId: group.groupId,
          groupName: group.groupName,
          courseId: course.id,
          courseName: course.name,
          teacherId: group.teacherId,
          teacherName: group.teacherName,
          scheduleLabel: group.scheduleLabel,
          studentCount: group.studentCount,
          isArchived: course.isArchived
        });
      }
    }
    this.activeGroups = all.filter(g => !g.isArchived);
    this.archivedGroups = all.filter(g => g.isArchived);
  }

  dayLabel(dayId: string): string {
    const key = WEEK_DAY_KEYS[dayId as (typeof WEEK_DAY_IDS)[number]];
    return key ? this.i18n.t(key) : dayId;
  }

  isDaySelected(dayId: string): boolean {
    return this.daySchedules.some(d => d.day === dayId);
  }

  openModal(): void {
    this.error = '';
    this.message = '';
    this.form.reset({ defaultMonthlyFee: 500, durationMonths: 6 });
    this.daySchedules = [];
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.error = '';
  }

  toggleDay(dayId: string): void {
    if (this.isDaySelected(dayId)) {
      this.daySchedules = this.daySchedules.filter(d => d.day !== dayId);
      return;
    }
    this.daySchedules = this.sortDaySchedules([
      ...this.daySchedules,
      { day: dayId, startTime: DEFAULT_START, endTime: DEFAULT_END }
    ]);
  }

  updateDayTime(dayId: string, field: 'startTime' | 'endTime', value: string): void {
    this.daySchedules = this.daySchedules.map(d =>
      d.day === dayId ? { ...d, [field]: value || undefined } : d
    );
  }

  create(): void {
    if (this.form.invalid || this.daySchedules.length === 0) {
      this.error = this.daySchedules.length === 0
        ? this.i18n.t('courses.errDays')
        : this.i18n.t('courses.errRequired');
      return;
    }

    this.error = '';
    this.message = '';
    const value = this.form.getRawValue();

    this.courseService.createCourse({
      name: value.name!,
      description: value.description || undefined,
      defaultMonthlyFee: Number(value.defaultMonthlyFee),
      durationMonths: Number(value.durationMonths),
      teacherId: value.teacherId!,
      groupName: value.groupName || undefined,
      daySchedules: this.daySchedules
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('courses.created');
        this.showModal = false;
        this.form.reset({ defaultMonthlyFee: 500, durationMonths: 6 });
        this.daySchedules = [];
        this.activeTab = 'active';
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  archive(group: AdminGroupCard, event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    const msg = this.i18n.t('courses.archiveConfirm').replace('{name}', group.courseName);
    if (!confirm(msg)) return;
    this.courseService.archiveCourse(group.courseId).subscribe({
      next: () => {
        this.message = this.i18n.t('courses.archiveSuccess');
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  private sortDaySchedules(items: DayScheduleItem[]): DayScheduleItem[] {
    return [...items].sort(
      (a, b) => WEEK_DAY_IDS.indexOf(a.day as typeof WEEK_DAY_IDS[number])
        - WEEK_DAY_IDS.indexOf(b.day as typeof WEEK_DAY_IDS[number])
    );
  }
}
