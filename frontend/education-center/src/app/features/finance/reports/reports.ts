import { CommonModule } from '@angular/common';
import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';

import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

import { FinanceReport } from '../../../core/models/finance.models';

import { FinanceService } from '../../../core/services/finance.service';

import { TranslatePipe } from '../../../core/pipes/translate.pipe';



@Component({

  selector: 'app-reports',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule, TranslatePipe],

  templateUrl: './reports.html',

  styleUrl: './reports.scss'

})

export class ReportsComponent implements OnChanges {

  private readonly financeService = inject(FinanceService);

  private readonly fb = inject(FormBuilder);

  @Input() consolidated = false;

  report: FinanceReport | null = null;



  filterForm = this.fb.group({

    year: [new Date().getFullYear()],

    month: ['']

  });



  ngOnChanges(changes: SimpleChanges): void {
    if (changes['consolidated']) {
      this.load();
    }
  }

  load(): void {

    const raw = this.filterForm.getRawValue();

    this.financeService.getReports({

      year: Number(raw.year),

      month: raw.month ? Number(raw.month) : undefined

    }, this.consolidated).subscribe(data => this.report = data);

  }

}

