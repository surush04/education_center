export interface ScheduleCalendarEntry {
  groupId: string;
  courseName: string;
  groupName: string;
  teacherName: string;
  day: string;
  startTime: string;
  endTime?: string;
  studentCount: number;
}

export const CALENDAR_DAYS = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'] as const;

export const CALENDAR_DAY_KEYS: Record<(typeof CALENDAR_DAYS)[number], string> = {
  Mon: 'courses.day.mon',
  Tue: 'courses.day.tue',
  Wed: 'courses.day.wed',
  Thu: 'courses.day.thu',
  Fri: 'courses.day.fri',
  Sat: 'courses.day.sat',
  Sun: 'courses.day.sun'
};

export const CALENDAR_DAY_FULL: Record<(typeof CALENDAR_DAYS)[number], string> = {
  Mon: 'calendar.day.mon',
  Tue: 'calendar.day.tue',
  Wed: 'calendar.day.wed',
  Thu: 'calendar.day.thu',
  Fri: 'calendar.day.fri',
  Sat: 'calendar.day.sat',
  Sun: 'calendar.day.sun'
};
