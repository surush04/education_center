import { Component, EventEmitter, Input, Output, inject, OnChanges } from '@angular/core';

import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { CommonModule } from '@angular/common';

import {

  PaymentJournalCell,

  PaymentMethod,

  PaymentPeriodDetail

} from '../../../core/models/finance.models';

import { FinanceService } from '../../../core/services/finance.service';

import { TranslatePipe } from '../../../core/pipes/translate.pipe';

import { I18nService } from '../../../core/services/i18n.service';



@Component({

  selector: 'app-payment-dialog',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule, TranslatePipe],

  templateUrl: './payment-dialog.html',

  styleUrl: './payment-dialog.scss'

})

export class PaymentDialogComponent implements OnChanges {

  private readonly fb = inject(FormBuilder);

  private readonly financeService = inject(FinanceService);

  private readonly i18n = inject(I18nService);



  @Input() paymentPeriodId: string | null = null;

  @Input() visible = false;

  @Input() readOnly = false;

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();



  period: PaymentPeriodDetail | null = null;

  loading = false;

  error = '';



  get paymentMethods() {

    return [

      { value: PaymentMethod.Cash, label: this.i18n.t('payment.method.cash') },

      { value: PaymentMethod.Card, label: this.i18n.t('payment.method.card') },

      { value: PaymentMethod.BankTransfer, label: this.i18n.t('payment.method.transfer') },

      { value: PaymentMethod.Other, label: this.i18n.t('payment.method.other') }

    ];

  }



  form = this.fb.group({

    amount: [0, [Validators.required, Validators.min(0.01)]],

    paymentDate: [new Date().toISOString().slice(0, 10), Validators.required],

    paymentMethod: [PaymentMethod.Cash, Validators.required],

    note: ['']

  });



  ngOnChanges(): void {

    if (this.visible && this.paymentPeriodId) {

      this.loadPeriod(this.paymentPeriodId);

    }

  }



  loadPeriod(id: string): void {

    this.loading = true;

    this.error = '';

    this.financeService.getPaymentPeriod(id).subscribe({

      next: period => {

        this.period = period;

        this.form.patchValue({

          amount: period.remainingAmount > 0 ? period.remainingAmount : 0,

          paymentDate: new Date().toISOString().slice(0, 10)

        });

        this.loading = false;

      },

      error: () => {

        this.error = this.i18n.t('payment.loadError');

        this.loading = false;

      }

    });

  }



  save(): void {

    if (!this.period || this.form.invalid) return;

    this.loading = true;

    this.error = '';

    const value = this.form.getRawValue();

    this.financeService.createPaymentTransaction({

      paymentPeriodId: this.period.id,

      amount: Number(value.amount),

      paymentDate: value.paymentDate!,

      paymentMethod: Number(value.paymentMethod) as PaymentMethod,

      note: value.note || undefined

    }).subscribe({

      next: () => {

        this.loading = false;

        this.saved.emit();

        this.close();

      },

      error: err => {

        this.error = err.error?.message || this.i18n.t('payment.saveError');

        this.loading = false;

      }

    });

  }



  close(): void {

    this.visible = false;

    this.period = null;

    this.closed.emit();

  }

}


