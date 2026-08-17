import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { GroupStudent } from '../../../core/models/course.models';
import { TeacherCabinetService } from '../../../core/services/auth.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { StudentEnrollmentModalComponent } from '../../../core/components/student-enrollment-modal/student-enrollment-modal';

@Component({
  selector: 'app-group-students',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslatePipe, StudentEnrollmentModalComponent],
  templateUrl: './group-students.html',
  styleUrl: './group-students.scss'
})
export class GroupStudentsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly cabinetService = inject(TeacherCabinetService);

  groupId = '';
  students: GroupStudent[] = [];
  message = '';
  showEnrollModal = false;

  ngOnInit(): void {
    this.groupId = this.route.snapshot.paramMap.get('groupId')!;
    this.load();
  }

  load(): void {
    this.cabinetService.getGroupStudents(this.groupId).subscribe(s => this.students = s);
  }

  onStudentEnrolled(message: string): void {
    this.message = message;
    this.showEnrollModal = false;
    this.load();
  }
}
