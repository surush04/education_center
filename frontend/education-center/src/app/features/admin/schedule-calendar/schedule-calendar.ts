import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  CALENDAR_DAY_FULL,
  CALENDAR_DAYS,
  ScheduleCalendarEntry
} from '../../../core/models/schedule.models';
import { ScheduleService } from '../../../core/services/schedule.service';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';
import { I18nService } from '../../../core/services/i18n.service';

@Component({
  selector: 'app-schedule-calendar',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslatePipe],
  templateUrl: './schedule-calendar.html',
  styleUrl: './schedule-calendar.scss'
})
export class ScheduleCalendarComponent implements OnInit {
  private readonly scheduleService = inject(ScheduleService);
  private readonly i18n = inject(I18nService);

  readonly days = CALENDAR_DAYS;
  entries: ScheduleCalendarEntry[] = [];
  loading = true;
  error = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.scheduleService.getCalendar().subscribe({
      next: data => {
        this.entries = data;
        this.loading = false;
      },
      error: () => {
        this.error = this.i18n.t('common.error');
        this.loading = false;
      }
    });
  }

  dayTitle(day: string): string {
    const key = CALENDAR_DAY_FULL[day as (typeof CALENDAR_DAYS)[number]];
    return key ? this.i18n.t(key) : day;
  }

  entriesForDay(day: string): ScheduleCalendarEntry[] {
    return this.entries.filter(e => e.day === day);
  }

  timeLabel(entry: ScheduleCalendarEntry): string {
    return entry.endTime ? `${entry.startTime}–${entry.endTime}` : entry.startTime;
  }
}
