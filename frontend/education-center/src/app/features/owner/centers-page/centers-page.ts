import { CommonModule } from '@angular/common';

import { Component, inject, OnInit } from '@angular/core';

import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';
import { PermissionKeys } from '../../../core/models/permission.models';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';
import { CenterAdmin, LearningCenter } from '../../../core/models/owner.models';
import { AuthService } from '../../../core/services/auth.service';
import { CenterContextService } from '../../../core/services/center-context.service';
import { OwnerService } from '../../../core/services/owner.service';
import { AppIconComponent } from '../../../core/components/app-icon/app-icon';



@Component({

  selector: 'app-centers-page',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule, HasPermissionDirective, TranslatePipe, AppIconComponent],

  templateUrl: './centers-page.html',

  styleUrl: './centers-page.scss'

})

export class CentersPageComponent implements OnInit {

  private readonly ownerService = inject(OwnerService);
  private readonly auth = inject(AuthService);
  private readonly centerContext = inject(CenterContextService);
  private readonly router = inject(Router);
  private readonly i18n = inject(I18nService);

  private readonly fb = inject(FormBuilder);



  centers: LearningCenter[] = [];

  admins: CenterAdmin[] = [];

  selectedCenter: LearningCenter | null = null;

  message = '';

  error = '';

  showCenterForm = false;

  showAdminForm = false;

  showCredentialsModal = false;

  selectedAdmin: CenterAdmin | null = null;



  centerForm = this.fb.group({

    name: ['', Validators.required],

    address: [''],

    phone: [''],

    email: ['']

  });



  adminForm = this.fb.group({

    username: ['', Validators.required],

    password: ['', [Validators.required, Validators.minLength(6)]]

  });

  credentialsForm = this.fb.group({

    username: ['', Validators.required],

    password: ['', [Validators.required, Validators.minLength(6)]]

  });

  readonly PermissionKeys = PermissionKeys;



  ngOnInit(): void {

    this.loadCenters();

  }



  loadCenters(): void {
    if (!this.auth.isOwner) {
      this.error = this.i18n.t('owner.centers.ownerOnly');
      return;
    }

    this.error = '';
    this.ownerService.getCenters().subscribe({
      next: data => {
        this.centers = data;
        if (this.selectedCenter) {
          this.selectedCenter = data.find(c => c.id === this.selectedCenter!.id) ?? null;
          if (this.selectedCenter) this.loadAdmins(this.selectedCenter.id);
        }
      },
      error: (err: { status?: number; error?: { message?: string } }) => {
        if (err.status === 0) {
          this.error = this.i18n.t('owner.centers.backendDown');
        } else if (err.status === 403) {
          this.error = this.i18n.t('owner.centers.ownerOnly');
        } else {
          this.error = err.error?.message || this.i18n.t('owner.centers.loadError');
        }
      }
    });
  }



  openCenterForm(): void {

    this.showCenterForm = true;

    this.centerForm.reset();

    this.error = '';

  }



  createCenter(): void {

    if (this.centerForm.invalid) return;

    const value = this.centerForm.getRawValue();

    this.ownerService.createCenter({

      name: value.name!,

      address: value.address || undefined,

      phone: value.phone || undefined,

      email: value.email || undefined

    }).subscribe({

      next: () => {

        this.message = this.i18n.t('owner.centers.created');

        this.showCenterForm = false;

        this.loadCenters();

      },

      error: err => this.error = err.error?.message || this.i18n.t('common.error')

    });

  }



  enterCenter(center: LearningCenter): void {
    this.centerContext.enterCenter(center);
    this.router.navigate(['/dashboard']);
  }

  selectCenter(center: LearningCenter): void {

    this.selectedCenter = center;

    this.showAdminForm = false;

    this.loadAdmins(center.id);

  }



  loadAdmins(centerId: string): void {

    this.ownerService.getAdmins(centerId).subscribe({

      next: data => this.admins = data,

      error: () => this.admins = []

    });

  }



  openAdminForm(): void {

    if (!this.selectedCenter) return;

    this.showAdminForm = true;

    this.adminForm.reset();

    this.error = '';

  }



  createAdmin(): void {

    if (!this.selectedCenter || this.adminForm.invalid) return;

    const value = this.adminForm.getRawValue();

    this.ownerService.createAdmin(this.selectedCenter.id, {

      username: value.username!,

      password: value.password!

    }).subscribe({

      next: () => {

        this.message = this.i18n.t('owner.centers.adminCreated');

        this.showAdminForm = false;

        this.loadAdmins(this.selectedCenter!.id);

        this.loadCenters();

      },

      error: err => this.error = err.error?.message || this.i18n.t('common.error')

    });

  }

  openCredentialsModal(admin: CenterAdmin): void {
    this.selectedAdmin = admin;
    this.credentialsForm.reset({
      username: admin.username,
      password: ''
    });
    this.error = '';
    this.showCredentialsModal = true;
  }

  closeCredentialsModal(): void {
    this.showCredentialsModal = false;
    this.selectedAdmin = null;
    this.error = '';
  }

  saveAdminCredentials(): void {
    if (!this.selectedCenter || !this.selectedAdmin || this.credentialsForm.invalid) return;
    const value = this.credentialsForm.getRawValue();
    this.ownerService.updateAdminCredentials(this.selectedCenter.id, this.selectedAdmin.id, {
      username: value.username!,
      password: value.password!
    }).subscribe({
      next: () => {
        this.message = this.i18n.t('owner.admins.credentialsUpdated');
        this.showCredentialsModal = false;
        this.selectedAdmin = null;
        this.loadAdmins(this.selectedCenter!.id);
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

}


