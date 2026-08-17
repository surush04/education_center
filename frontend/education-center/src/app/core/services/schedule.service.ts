import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ScheduleCalendarEntry } from '../models/schedule.models';

@Injectable({ providedIn: 'root' })
export class ScheduleService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5080/api';

  getCalendar() {
    return this.http.get<ScheduleCalendarEntry[]>(`${this.baseUrl}/schedule/calendar`);
  }
}
