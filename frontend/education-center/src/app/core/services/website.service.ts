import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import {
  UpdateWebsiteCenterRequest,
  UpdateWebsiteCourseRequest,
  UpdateWebsiteSettingsRequest,
  UpdateWebsiteTeacherRequest,
  WebsiteCenter,
  WebsiteCourse,
  WebsiteSettings,
  WebsiteTeacher
} from '../models/website.models';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class WebsiteService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api/website');

  getTeachers() {
    return this.http.get<WebsiteTeacher[]>(`${this.baseUrl}/teachers`);
  }

  getCourses() {
    return this.http.get<WebsiteCourse[]>(`${this.baseUrl}/courses`);
  }

  getCenters() {
    return this.http.get<WebsiteCenter[]>(`${this.baseUrl}/centers`);
  }

  updateTeacher(id: string, dto: UpdateWebsiteTeacherRequest) {
    return this.http.put<WebsiteTeacher>(`${this.baseUrl}/teachers/${id}`, dto);
  }

  setTeacherVisibility(id: string, showOnWebsite: boolean) {
    return this.http.patch<WebsiteTeacher>(`${this.baseUrl}/teachers/${id}/visibility`, { showOnWebsite });
  }

  setCourseVisibility(id: string, showOnWebsite: boolean) {
    return this.http.patch<WebsiteCourse>(`${this.baseUrl}/courses/${id}/visibility`, { showOnWebsite });
  }

  setCenterVisibility(id: string, showOnWebsite: boolean) {
    return this.http.patch<WebsiteCenter>(`${this.baseUrl}/centers/${id}/visibility`, { showOnWebsite });
  }

  updateCourse(id: string, dto: UpdateWebsiteCourseRequest) {
    return this.http.put<WebsiteCourse>(`${this.baseUrl}/courses/${id}`, dto);
  }

  updateCenter(id: string, dto: UpdateWebsiteCenterRequest) {
    return this.http.put<WebsiteCenter>(`${this.baseUrl}/centers/${id}`, dto);
  }

  uploadPhoto(file: File) {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<{ url: string }>(`${this.baseUrl}/upload-photo`, form);
  }

  getSettings() {
    return this.http.get<WebsiteSettings>(`${this.baseUrl}/settings`);
  }

  updateSettings(dto: UpdateWebsiteSettingsRequest) {
    return this.http.put<WebsiteSettings>(`${this.baseUrl}/settings`, dto);
  }
}
