import { CommonModule } from '@angular/common';
import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FinanceDashboard } from '../../../core/models/finance.models';
import { FinanceService } from '../../../core/services/finance.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';

@Component({
  selector: 'app-finance-dashboard',
  standalone: true,
  imports: [CommonModule, TranslatePipe],
  templateUrl: './finance-dashboard.html',
  styleUrl: './finance-dashboard.scss'
})
export class FinanceDashboardComponent implements OnChanges {
  private readonly financeService = inject(FinanceService);

  @Input() compact = false;
  @Input() consolidated = false;

  dashboard: FinanceDashboard | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['consolidated'] || changes['compact']) {
      this.load();
    }
  }

  load(): void {
    const now = new Date();
    this.financeService.getDashboard(now.getFullYear(), now.getMonth() + 1, this.consolidated)
      .subscribe(data => this.dashboard = data);
  }

  barWidth(amount: number, points: { amount: number }[]): number {
    const max = Math.max(...points.map(p => p.amount), 1);
    return (amount / max) * 100;
  }
}
