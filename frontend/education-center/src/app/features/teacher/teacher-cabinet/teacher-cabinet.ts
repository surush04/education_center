import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TeacherCabinetGroup } from '../../../core/models/auth.models';
import { TeacherCabinetService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-teacher-cabinet',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './teacher-cabinet.html',
  styleUrl: './teacher-cabinet.scss'
})
export class TeacherCabinetComponent implements OnInit {
  private readonly cabinetService = inject(TeacherCabinetService);
  groups: TeacherCabinetGroup[] = [];

  ngOnInit(): void {
    this.cabinetService.getMyGroups().subscribe(g => this.groups = g);
  }
}
