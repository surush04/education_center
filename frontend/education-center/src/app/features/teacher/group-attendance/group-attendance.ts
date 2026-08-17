import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AttendanceStatus, GroupAttendance } from '../../../core/models/auth.models';
import { TeacherCabinetService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-group-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './group-attendance.html',
  styleUrl: './group-attendance.scss'
})
export class GroupAttendanceComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly cabinetService = inject(TeacherCabinetService);

  attendance: GroupAttendance | null = null;
  selectedDate = new Date().toISOString().slice(0, 10);
  message = '';
  AttendanceStatus = AttendanceStatus;
  groupId = '';

  ngOnInit(): void {
    this.groupId = this.route.snapshot.paramMap.get('groupId')!;
    this.load();
  }

  load(): void {
    this.cabinetService.getAttendance(this.groupId, this.selectedDate).subscribe(data => this.attendance = data);
  }

  setStatus(enrollmentId: string, status: AttendanceStatus): void {
    if (!this.attendance) return;
    const row = this.attendance.students.find(s => s.enrollmentId === enrollmentId);
    if (row) row.status = status;
  }

  save(): void {
    if (!this.attendance) return;
    const items = this.attendance.students
      .filter(s => s.status !== undefined && s.status !== null)
      .map(s => ({ enrollmentId: s.enrollmentId, status: s.status! }));

    this.cabinetService.saveAttendance(this.groupId, this.selectedDate, items).subscribe({
      next: () => {
        this.message = 'Ҳузур сабт шуд.';
        this.load();
      }
    });
  }
}
