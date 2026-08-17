import { CommonModule } from '@angular/common';
import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';

import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

import { PaymentMethod, PaymentTransaction } from '../../../core/models/finance.models';

import { FinanceService } from '../../../core/services/finance.service';

import { I18nService } from '../../../core/services/i18n.service';

import { TranslatePipe } from '../../../core/pipes/translate.pipe';



@Component({

  selector: 'app-transactions',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule, TranslatePipe],

  templateUrl: './transactions.html',

  styleUrl: './transactions.scss'

})

export class TransactionsComponent implements OnChanges {

  private readonly financeService = inject(FinanceService);

  private readonly i18n = inject(I18nService);

  private readonly fb = inject(FormBuilder);

  @Input() consolidated = false;

  transactions: PaymentTransaction[] = [];

  filterForm = this.fb.group({

    year: [new Date().getFullYear()],

    month: ['']

  });



  ngOnChanges(changes: SimpleChanges): void {
    if (changes['consolidated']) {
      this.load();
    }
  }

  methodLabel(method: PaymentMethod): string {

    return this.i18n.paymentMethod(method);

  }



  load(): void {

    const raw = this.filterForm.getRawValue();

    this.financeService.getPaymentTransactions({

      year: Number(raw.year),

      month: raw.month ? Number(raw.month) : undefined

    }, this.consolidated).subscribe(data => this.transactions = data);

  }

}

