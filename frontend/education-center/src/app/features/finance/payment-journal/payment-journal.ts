import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { FinanceFilter, PaymentJournal } from '../../../core/models/finance.models';
import { FinanceService, LookupService } from '../../../core/services/finance.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { PaymentDialogComponent } from '../payment-dialog/payment-dialog';

@Component({
  selector: 'app-payment-journal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe, PaymentDialogComponent],
  templateUrl: './payment-journal.html',
  styleUrl: './payment-journal.scss'
})
export class PaymentJournalComponent implements OnChanges {
  private readonly financeService = inject(FinanceService);
  private readonly lookupService = inject(LookupService);
  private readonly fb = inject(FormBuilder);

  @Input() embedded = false;
  @Input() consolidated = false;
  @Output() filterChange = new EventEmitter<FinanceFilter>();

  journal: PaymentJournal | null = null;
  loading = false;
  selectedPeriodId: string | null = null;
  dialogVisible = false;
  courses: any[] = [];
  groups: any[] = [];

  filterForm = this.fb.group({
    year: [new Date().getFullYear()],
    month: [new Date().getMonth() + 1],
    courseId: [''],
    groupId: ['']
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['consolidated']) {
      this.loadLookups();
      this.loadJournal();
    }
  }

  loadLookups(): void {
    this.lookupService.getCourses().subscribe(c => this.courses = c);
    this.lookupService.getGroups().subscribe(g => this.groups = g);
  }

  loadJournal(): void {
    this.loading = true;
    const raw = this.filterForm.getRawValue();
    const filter: FinanceFilter = {
      year: Number(raw.year),
      month: Number(raw.month),
      courseId: raw.courseId || undefined,
      groupId: raw.groupId || undefined
    };
    this.filterChange.emit(filter);
    this.financeService.getPaymentJournal(filter, this.consolidated).subscribe({
      next: data => {
        this.journal = data;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  openCell(cell: { paymentPeriodId?: string; hasPeriod: boolean }): void {
    if (!cell.hasPeriod || !cell.paymentPeriodId) return;
    this.selectedPeriodId = cell.paymentPeriodId;
    this.dialogVisible = true;
  }

  onPaymentSaved(): void {
    this.loadJournal();
  }
}
