import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Course, CreateCourseRequest } from '../models/course.models';
import { Teacher } from '../models/auth.models';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class CourseAdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api');

  getCourses() {
    return this.http.get<Course[]>(`${this.baseUrl}/coursesadmin`);
  }

  createCourse(dto: CreateCourseRequest) {
    return this.http.post<Course>(`${this.baseUrl}/coursesadmin`, dto);
  }

  archiveCourse(courseId: string) {
    return this.http.post(`${this.baseUrl}/coursesadmin/${courseId}/archive`, {});
  }

  getTeachers() {
    return this.http.get<Teacher[]>(`${this.baseUrl}/teachers`);
  }
}
