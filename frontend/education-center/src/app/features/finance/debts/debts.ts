import { CommonModule } from '@angular/common';
import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { DebtSummary, PaymentStatus } from '../../../core/models/finance.models';
import { FinanceService } from '../../../core/services/finance.service';
import { I18nService } from '../../../core/services/i18n.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';

@Component({
  selector: 'app-debts',
  standalone: true,
  imports: [CommonModule, TranslatePipe],
  templateUrl: './debts.html',
  styleUrl: './debts.scss'
})
export class DebtsComponent implements OnChanges {
  private readonly financeService = inject(FinanceService);
  private readonly i18n = inject(I18nService);

  @Input() consolidated = false;

  summary: DebtSummary | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['consolidated']) {
      this.load();
    }
  }

  load(): void {
    this.financeService.getDebts({}, this.consolidated).subscribe(data => this.summary = data);
  }

  statusLabel(status: PaymentStatus): string {
    return this.i18n.paymentStatus(status);
  }

  statusClass(status: PaymentStatus): string {
    switch (status) {
      case PaymentStatus.Paid: return 'paid';
      case PaymentStatus.PartiallyPaid: return 'partial';
      case PaymentStatus.Overdue: return 'overdue';
      default: return 'unpaid';
    }
  }
}
