export interface StudentOverview {
  enrollmentId: string;
  studentId: string;
  groupId: string;
  firstName: string;
  lastName: string;
  phone?: string;
  courseName: string;
  teacherName: string;
  groupName: string;
  paidAmount: number;
  remainingAmount: number;
  isArchived: boolean;
  isNewStudent: boolean;
}

export interface UpdateGroupStudentRequest {
  firstName: string;
  lastName: string;
  phone?: string;
  email?: string;
  customMonthlyFee?: number;
  startDate?: string;
}
