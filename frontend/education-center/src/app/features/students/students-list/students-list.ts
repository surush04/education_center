import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StudentOverview } from '../../../core/models/student.models';
import { StudentAdminService } from '../../../core/services/student.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

@Component({
  selector: 'app-students-list',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslatePipe],
  templateUrl: './students-list.html',
  styleUrl: './students-list.scss'
})
export class StudentsListComponent implements OnInit {
  private readonly studentService = inject(StudentAdminService);
  private readonly i18n = inject(I18nService);

  students: StudentOverview[] = [];
  loading = true;
  error = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.studentService.getOverview().subscribe({
      next: data => {
        this.students = this.sortStudents(data);
        this.loading = false;
      },
      error: () => {
        this.error = this.i18n.t('common.error');
        this.loading = false;
      }
    });
  }

  private sortStudents(list: StudentOverview[]): StudentOverview[] {
    return [...list].sort((a, b) => {
      if (a.isArchived !== b.isArchived) return a.isArchived ? 1 : -1;
      if (a.paidAmount !== b.paidAmount) return a.paidAmount - b.paidAmount;
      const debtA = a.remainingAmount ?? 0;
      const debtB = b.remainingAmount ?? 0;
      if (debtA !== debtB) return debtB - debtA;
      const nameA = `${a.lastName} ${a.firstName}`;
      const nameB = `${b.lastName} ${b.firstName}`;
      return nameA.localeCompare(nameB);
    });
  }
}
