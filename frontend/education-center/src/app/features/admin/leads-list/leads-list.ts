import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CustomerLead } from '../../../core/models/lead.models';
import { LeadService } from '../../../core/services/lead.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

@Component({
  selector: 'app-leads-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslatePipe],
  templateUrl: './leads-list.html',
  styleUrl: './leads-list.scss'
})
export class LeadsListComponent implements OnInit {
  private readonly leadService = inject(LeadService);
  private readonly fb = inject(FormBuilder);
  private readonly i18n = inject(I18nService);

  leads: CustomerLead[] = [];
  message = '';
  error = '';
  replyTarget: CustomerLead | null = null;

  replyForm = this.fb.group({
    message: ['', Validators.required]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.leadService.getAll().subscribe({
      next: data => this.leads = data,
      error: () => this.error = this.i18n.t('common.error')
    });
  }

  get newLeadsCount(): number {
    return this.leads.filter(l => this.isNew(l)).length;
  }

  isNew(lead: CustomerLead): boolean {
    return lead.status === 'New';
  }

  openReply(lead: CustomerLead): void {
    this.replyTarget = lead;
    this.replyForm.reset({ message: lead.adminMessage || '' });
    this.error = '';
  }

  closeReply(): void {
    this.replyTarget = null;
    this.error = '';
  }

  sendReply(): void {
    if (!this.replyTarget || this.replyForm.invalid) return;
    const msg = this.replyForm.getRawValue().message!;
    this.leadService.reply(this.replyTarget.id, { message: msg }).subscribe({
      next: () => {
        this.message = this.i18n.t('leads.replied');
        this.closeReply();
        this.load();
      },
      error: err => this.error = err.error?.message || this.i18n.t('common.error')
    });
  }

  callPhone(phone: string): void {
    window.open(`tel:${phone}`, '_self');
  }
}
