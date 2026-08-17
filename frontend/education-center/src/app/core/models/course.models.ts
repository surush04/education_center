export interface DayScheduleItem {
  day: string;
  startTime: string;
  endTime?: string;
}

export interface CourseGroup {
  groupId: string;
  groupName: string;
  teacherId: string;
  teacherName: string;
  scheduleDays: string;
  startTime: string;
  endTime?: string;
  scheduleLabel: string;
  studentCount: number;
}

export interface AdminGroupCard {
  groupId: string;
  groupName: string;
  courseId: string;
  courseName: string;
  teacherId: string;
  teacherName: string;
  scheduleLabel: string;
  studentCount: number;
  isArchived: boolean;
}

export interface Course {
  id: string;
  name: string;
  description?: string;
  defaultMonthlyFee: number;
  durationMonths: number;
  isArchived: boolean;
  groups: CourseGroup[];
}

export interface CreateCourseRequest {
  name: string;
  description?: string;
  defaultMonthlyFee: number;
  durationMonths: number;
  teacherId: string;
  groupName?: string;
  daySchedules: DayScheduleItem[];
}

export interface GroupStudent {
  enrollmentId: string;
  studentId: string;
  studentName: string;
  phone?: string;
  startDate: string;
  monthlyFee: number;
  isNewStudent: boolean;
}

export interface StudentEnrollmentPick {
  studentId: string;
  fullName: string;
  phone?: string;
  activeEnrollmentId?: string;
  activeCourseName?: string;
  activeGroupName?: string;
  activeTeacherName?: string;
  activeCourseIsArchived?: boolean;
}

export interface AddStudentToGroupRequest {
  firstName: string;
  lastName: string;
  phone?: string;
  email?: string;
  startDate?: string;
  customMonthlyFee?: number;
  existingStudentId?: string;
  completeEnrollmentId?: string;
}

export const WEEK_DAYS = [
  { id: 'Mon', label: 'Душанбе' },
  { id: 'Tue', label: 'Сешанбе' },
  { id: 'Wed', label: 'Чоршанбе' },
  { id: 'Thu', label: 'Панҷшанбе' },
  { id: 'Fri', label: 'Ҷумъа' },
  { id: 'Sat', label: 'Шанбе' },
  { id: 'Sun', label: 'Якшанбе' }
];
