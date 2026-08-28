import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AppIconComponent } from '../../../core/components/app-icon/app-icon';
import { LocalizedField, WebsiteCenter, WebsiteCourse, WebsiteTeacher } from '../../../core/models/website.models';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';
import { AuthService } from '../../../core/services/auth.service';
import { WebsiteService } from '../../../core/services/website.service';
import { assetUrl } from '../../../core/config/api-config';

type Tab = 'teachers' | 'courses' | 'centers' | 'settings';

@Component({
  selector: 'app-website-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe, AppIconComponent],
  templateUrl: './website-page.html',
  styleUrl: './website-page.scss'
})
export class WebsitePageComponent implements OnInit {
  private readonly website = inject(WebsiteService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  tab: Tab = 'teachers';
  teachers: WebsiteTeacher[] = [];
  courses: WebsiteCourse[] = [];
  centers: WebsiteCenter[] = [];
  satisfactionPercent: number | null = null;
  editingTeacher: WebsiteTeacher | null = null;
  editingCourse: WebsiteCourse | null = null;
  editingCenter: WebsiteCenter | null = null;
  message = '';
  error = '';
  saving = false;
  uploadingPhoto = false;

  photoSrc(url?: string | null): string {
    return url ? assetUrl(url) : '';
  }

  teacherForm = this.fb.group({
    subject: [''],
    bioTg: [''], bioRu: [''], bioEn: [''],
    expTg: [''], expRu: [''], expEn: [''],
    photoUrl: [''],
    showOnWebsite: [true],
    order: [0]
  });

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  courseForm = this.fb.group({
    descTg: [''], descRu: [''], descEn: [''],
    durTg: [''], durRu: [''], durEn: [''],
    schTg: [''], schRu: [''], schEn: [''],
    showOnWebsite: [true],
    order: [0]
  });

  centerForm = this.fb.group({
    address: [''], phone: [''], email: [''],
    descTg: [''], descRu: [''], descEn: [''],
    workingHours: [''], mapUrl: [''],
    showOnWebsite: [true],
    order: [0]
  });

  settingsForm = this.fb.group({
    satisfactionPercent: [null as number | null]
  });

  ngOnInit(): void {
    this.loadAll();
  }

  setTab(tab: Tab): void {
    this.tab = tab;
    this.closeModals();
  }

  loadAll(): void {
    this.website.getTeachers().subscribe({ next: d => this.teachers = d, error: () => {} });
    this.website.getCourses().subscribe({ next: d => this.courses = d, error: () => {} });
    this.website.getCenters().subscribe({ next: d => this.centers = d, error: () => {} });
    if (this.isOwner) {
      this.website.getSettings().subscribe({
        next: s => {
          this.satisfactionPercent = s.satisfactionPercent;
          this.settingsForm.patchValue({ satisfactionPercent: s.satisfactionPercent });
        },
        error: () => {}
      });
    }
  }

  openTeacher(t: WebsiteTeacher): void {
    this.editingTeacher = t;
    this.teacherForm.reset({
      subject: t.subject ?? '',
      bioTg: t.bio?.tg ?? '', bioRu: t.bio?.ru ?? '', bioEn: t.bio?.en ?? '',
      expTg: t.experience?.tg ?? '', expRu: t.experience?.ru ?? '', expEn: t.experience?.en ?? '',
      photoUrl: t.photoUrl ?? '',
      showOnWebsite: t.showOnWebsite,
      order: t.websiteDisplayOrder
    });
  }

  openCourse(c: WebsiteCourse): void {
    this.editingCourse = c;
    this.courseForm.reset({
      descTg: c.description?.tg ?? '', descRu: c.description?.ru ?? '', descEn: c.description?.en ?? '',
      durTg: c.duration?.tg ?? '', durRu: c.duration?.ru ?? '', durEn: c.duration?.en ?? '',
      schTg: c.schedule?.tg ?? '', schRu: c.schedule?.ru ?? '', schEn: c.schedule?.en ?? '',
      showOnWebsite: c.showOnWebsite,
      order: c.websiteDisplayOrder
    });
  }

  openCenter(c: WebsiteCenter): void {
    this.editingCenter = c;
    this.centerForm.reset({
      address: c.address ?? '', phone: c.phone ?? '', email: c.email ?? '',
      descTg: c.description?.tg ?? '', descRu: c.description?.ru ?? '', descEn: c.description?.en ?? '',
      workingHours: c.workingHours ?? '', mapUrl: c.mapUrl ?? '',
      showOnWebsite: c.showOnWebsite,
      order: c.websiteDisplayOrder
    });
  }

  closeModals(): void {
    this.editingTeacher = this.editingCourse = this.editingCenter = null;
    this.error = '';
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || !this.editingTeacher) return;

    if (!file.type.startsWith('image/')) {
      this.error = this.i18n.t('website.uploadInvalid');
      input.value = '';
      return;
    }

    this.uploadingPhoto = true;
    this.error = '';
    this.website.uploadPhoto(file).subscribe({
      next: res => {
        this.teacherForm.patchValue({ photoUrl: res.url });
        this.message = this.i18n.t('website.uploadOk');
        this.uploadingPhoto = false;
        input.value = '';
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('common.error');
        this.uploadingPhoto = false;
        input.value = '';
      }
    });
  }

  toggleTeacherVisibility(t: WebsiteTeacher, event: Event): void {
    event.stopPropagation();
    const next = !t.showOnWebsite;
    this.website.setTeacherVisibility(t.id, next).subscribe({
      next: updated => {
        t.showOnWebsite = updated.showOnWebsite;
        this.message = this.i18n.t('website.saved');
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  toggleCourseVisibility(c: WebsiteCourse, event: Event): void {
    event.stopPropagation();
    const next = !c.showOnWebsite;
    this.website.setCourseVisibility(c.id, next).subscribe({
      next: updated => {
        c.showOnWebsite = updated.showOnWebsite;
        this.message = this.i18n.t('website.saved');
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  toggleCenterVisibility(c: WebsiteCenter, event: Event): void {
    event.stopPropagation();
    const next = !c.showOnWebsite;
    this.website.setCenterVisibility(c.id, next).subscribe({
      next: updated => {
        c.showOnWebsite = updated.showOnWebsite;
        this.message = this.i18n.t('website.saved');
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  saveTeacher(): void {
    if (!this.editingTeacher) return;
    const v = this.teacherForm.getRawValue();
    this.saving = true;
    this.website.updateTeacher(this.editingTeacher.id, {
      subject: v.subject || undefined,
      bio: { tg: v.bioTg!, ru: v.bioRu!, en: v.bioEn! },
      experience: { tg: v.expTg!, ru: v.expRu!, en: v.expEn! },
      photoUrl: v.photoUrl || undefined,
      showOnWebsite: !!v.showOnWebsite,
      websiteDisplayOrder: v.order ?? 0
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('website.saved');
        this.saving = false;
        this.closeModals();
        this.loadAll();
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('common.error');
        this.saving = false;
      }
    });
  }

  saveCourse(): void {
    if (!this.editingCourse) return;
    const v = this.courseForm.getRawValue();
    this.saving = true;
    this.website.updateCourse(this.editingCourse.id, {
      description: { tg: v.descTg!, ru: v.descRu!, en: v.descEn! },
      duration: { tg: v.durTg!, ru: v.durRu!, en: v.durEn! },
      schedule: { tg: v.schTg!, ru: v.schRu!, en: v.schEn! },
      showOnWebsite: !!v.showOnWebsite,
      websiteDisplayOrder: v.order ?? 0
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('website.saved');
        this.saving = false;
        this.closeModals();
        this.loadAll();
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('common.error');
        this.saving = false;
      }
    });
  }

  saveCenter(): void {
    if (!this.editingCenter) return;
    const v = this.centerForm.getRawValue();
    this.saving = true;
    this.website.updateCenter(this.editingCenter.id, {
      address: v.address || undefined,
      phone: v.phone || undefined,
      email: v.email || undefined,
      description: { tg: v.descTg!, ru: v.descRu!, en: v.descEn! },
      workingHours: v.workingHours || undefined,
      mapUrl: v.mapUrl || undefined,
      showOnWebsite: !!v.showOnWebsite,
      websiteDisplayOrder: v.order ?? 0
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('website.saved');
        this.saving = false;
        this.closeModals();
        this.loadAll();
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('common.error');
        this.saving = false;
      }
    });
  }

  saveSettings(): void {
    const raw = this.settingsForm.getRawValue().satisfactionPercent;
    const value = raw === null || raw === undefined || raw === ('' as unknown as number)
      ? null
      : Math.min(100, Math.max(0, Number(raw)));
    this.saving = true;
    this.website.updateSettings({ satisfactionPercent: value }).subscribe({
      next: s => {
        this.satisfactionPercent = s.satisfactionPercent;
        this.message = this.i18n.t('website.saved');
        this.saving = false;
      },
      error: err => {
        this.error = err.error?.message || this.i18n.t('common.error');
        this.saving = false;
      }
    });
  }
}
