import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { StudentOverview, UpdateGroupStudentRequest } from '../models/student.models';
import { GroupStudent } from '../models/course.models';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class StudentAdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api');

  getOverview() {
    return this.http.get<StudentOverview[]>(`${this.baseUrl}/students/overview`);
  }

  updateGroupStudent(enrollmentId: string, dto: UpdateGroupStudentRequest) {
    return this.http.put<GroupStudent>(`${this.baseUrl}/groups/enrollments/${enrollmentId}/student`, dto);
  }
}
