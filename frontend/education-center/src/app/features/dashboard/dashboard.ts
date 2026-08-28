import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { CenterContextService } from '../../core/services/center-context.service';
import { FinanceDashboardComponent } from '../finance/finance-dashboard/finance-dashboard';
import { TranslatePipe } from '../../core/pipes/translate.pipe';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FinanceDashboardComponent, TranslatePipe],
  template: `
    <div class="page-header">
      <div>
        <h2>{{ 'dashboard.title' | t }}</h2>
        <p *ngIf="!isOwner">{{ 'dashboard.subtitle' | t }}</p>
        <p *ngIf="isOwner && !centerName">{{ 'dashboard.subtitle' | t }}</p>
        <p *ngIf="isOwner && centerName">{{ 'dashboard.ownerCenter' | t }}: <strong>{{ centerName }}</strong></p>
      </div>
    </div>
    @for (key of [scopeKey]; track key) {
      <app-finance-dashboard [consolidated]="consolidated"></app-finance-dashboard>
    }
  `
})
export class DashboardComponent {
  private readonly auth = inject(AuthService);
  private readonly centerContext = inject(CenterContextService);

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  get centerName(): string | null {
    return this.centerContext.activeCenter?.name ?? null;
  }

  get scopeKey(): string {
    return `${this.consolidated}|${this.centerContext.activeCenter?.id ?? 'all'}`;
  }

  get consolidated(): boolean {
    return this.isOwner && !this.centerContext.hasActiveCenter;
  }
}
