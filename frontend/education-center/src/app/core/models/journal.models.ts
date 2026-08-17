import { AttendanceStatus } from './auth.models';

export enum PaymentStatus {
  Unpaid = 0,
  PartiallyPaid = 1,
  Paid = 2,
  Overdue = 3
}

export interface GroupJournalColumn {
  date: string;
  label: string;
}

export interface GroupJournalAttendanceCell {
  date: string;
  status?: AttendanceStatus;
  note?: string;
  attendanceRecordId?: string;
}

export interface GroupJournalPayment {
  paymentPeriodId?: string;
  requiredAmount: number;
  paidAmount: number;
  remainingAmount: number;
  status: PaymentStatus;
  displayText: string;
}

export interface GroupJournalRow {
  enrollmentId: string;
  studentId: string;
  studentName: string;
  firstName: string;
  lastName: string;
  phone?: string;
  email?: string;
  customMonthlyFee?: number;
  startDate: string;
  attendanceCells: GroupJournalAttendanceCell[];
  payment: GroupJournalPayment;
  notes?: string;
  completionPercent?: number;
}

export interface GroupJournal {
  groupId: string;
  groupName: string;
  courseName: string;
  isArchived: boolean;
  columns: GroupJournalColumn[];
  rows: GroupJournalRow[];
}

export interface SaveJournalAttendanceCellRequest {
  enrollmentId: string;
  date: string;
  status?: AttendanceStatus;
  note?: string;
  clear?: boolean;
}

export interface UpdateEnrollmentJournalRequest {
  notes?: string;
  completionPercent?: number;
}
