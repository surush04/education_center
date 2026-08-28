import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { AuthService } from '../../../core/services/auth.service';
import { CenterContextService } from '../../../core/services/center-context.service';
import { FinanceDashboardComponent } from '../finance-dashboard/finance-dashboard';
import { PaymentJournalComponent } from '../payment-journal/payment-journal';
import { TransactionsComponent } from '../transactions/transactions';
import { DebtsComponent } from '../debts/debts';
import { ReportsComponent } from '../reports/reports';

@Component({
  selector: 'app-finance-page',
  standalone: true,
  imports: [
    CommonModule,
    TranslatePipe,
    FinanceDashboardComponent,
    PaymentJournalComponent,
    TransactionsComponent,
    DebtsComponent,
    ReportsComponent
  ],
  templateUrl: './finance-page.html',
  styleUrl: './finance-page.scss'
})
export class FinancePageComponent {
  private readonly auth = inject(AuthService);
  private readonly centerContext = inject(CenterContextService);
  private readonly router = inject(Router);
  activeTab: 'overview' | 'journal' | 'transactions' | 'debts' | 'reports' = 'journal';

  get isOwner(): boolean {
    return this.auth.isOwner;
  }

  get isConsolidatedView(): boolean {
    return this.router.url.includes('/finance/all')
      || (this.isOwner && !this.centerContext.hasActiveCenter);
  }

  get centerName(): string | null {
    return this.centerContext.activeCenter?.name ?? null;
  }

  get scopeKey(): string {
    return `${this.isConsolidatedView}|${this.centerContext.activeCenter?.id ?? 'none'}`;
  }

  setTab(tab: typeof this.activeTab): void {
    this.activeTab = tab;
  }
}
