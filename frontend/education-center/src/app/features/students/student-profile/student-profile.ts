import { CommonModule } from '@angular/common';

import { Component, inject, OnInit } from '@angular/core';

import { ActivatedRoute } from '@angular/router';

import { PaymentStatus, StudentFinanceSummary } from '../../../core/models/finance.models';

import { FinanceService, LookupService } from '../../../core/services/finance.service';

import { I18nService } from '../../../core/services/i18n.service';

import { TranslatePipe } from '../../../core/pipes/translate.pipe';



@Component({

  selector: 'app-student-profile',

  standalone: true,

  imports: [CommonModule, TranslatePipe],

  templateUrl: './student-profile.html',

  styleUrl: './student-profile.scss'

})

export class StudentProfileComponent implements OnInit {

  private readonly route = inject(ActivatedRoute);

  private readonly financeService = inject(FinanceService);

  private readonly lookupService = inject(LookupService);

  private readonly i18n = inject(I18nService);



  student: any = null;

  finance: StudentFinanceSummary | null = null;

  activeTab: 'overview' | 'payments' | 'debts' = 'overview';



  ngOnInit(): void {

    const id = this.route.snapshot.paramMap.get('id')!;

    this.lookupService.getStudent(id).subscribe(s => this.student = s);

    this.financeService.getStudentFinance(id).subscribe(f => this.finance = f);

  }



  setTab(tab: typeof this.activeTab): void {

    this.activeTab = tab;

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

