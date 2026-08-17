import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ScheduleCalendarEntry } from '../models/schedule.models';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class ScheduleService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api');

  getCalendar() {
    return this.http.get<ScheduleCalendarEntry[]>(`${this.baseUrl}/schedule/calendar`);
  }
}
