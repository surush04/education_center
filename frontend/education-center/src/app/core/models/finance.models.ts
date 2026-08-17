export enum PaymentStatus {
  Unpaid = 0,
  PartiallyPaid = 1,
  Paid = 2,
  Overdue = 3
}

export enum PaymentMethod {
  Cash = 0,
  Card = 1,
  BankTransfer = 2,
  Other = 3
}

export interface PaymentPeriod {
  id: string;
  studentId: string;
  studentName: string;
  courseEnrollmentId: string;
  courseName: string;
  groupName: string;
  year: number;
  month: number;
  monthLabel: string;
  requiredAmount: number;
  paidAmount: number;
  remainingAmount: number;
  overpaidAmount: number;
  status: PaymentStatus;
  dueDate: string;
}

export interface PaymentPeriodDetail extends PaymentPeriod {
  transactions: PaymentTransaction[];
}

export interface PaymentTransaction {
  id: string;
  studentId: string;
  studentName: string;
  courseEnrollmentId: string;
  courseName: string;
  paymentPeriodId: string;
  year: number;
  month: number;
  amount: number;
  paymentDate: string;
  paymentMethod: PaymentMethod;
  note?: string;
  createdBy: string;
  createdAt: string;
}

export interface PaymentJournalColumn {
  year: number;
  month: number;
  label: string;
}

export interface PaymentJournalCell {
  paymentPeriodId?: string;
  year: number;
  month: number;
  requiredAmount: number;
  paidAmount: number;
  remainingAmount: number;
  status: PaymentStatus;
  displayText: string;
  hasPeriod: boolean;
}

export interface PaymentJournalRow {
  studentId: string;
  studentName: string;
  courseEnrollmentId: string;
  courseName: string;
  cells: PaymentJournalCell[];
}

export interface PaymentJournal {
  columns: PaymentJournalColumn[];
  rows: PaymentJournalRow[];
}

export interface StudentFinanceSummary {
  studentId: string;
  studentName: string;
  enrollments: StudentEnrollmentFinance[];
  totalRequired: number;
  totalPaid: number;
  totalDebt: number;
}

export interface StudentEnrollmentFinance {
  enrollmentId: string;
  courseName: string;
  monthlyFee: number;
  totalRequired: number;
  totalPaid: number;
  totalDebt: number;
  paymentHistory: PaymentPeriod[];
}

export interface DebtItem {
  studentId: string;
  studentName: string;
  courseEnrollmentId: string;
  courseName: string;
  debt: number;
  overdueDebt: number;
  currentDebt: number;
  worstStatus: PaymentStatus;
}

export interface DebtSummary {
  totalDebt: number;
  numberOfDebtors: number;
  overdueDebt: number;
  currentDebt: number;
  items: DebtItem[];
}

export interface FinanceDashboard {
  expectedThisMonth: number;
  collectedThisMonth: number;
  outstandingDebt: number;
  overduePayments: number;
  studentsWithDebt: number;
  newStudentsThisMonth: number;
  continuingStudentsThisMonth: number;
  monthlyRevenue: ChartPoint[];
  monthlyExpectedRevenue: ChartPoint[];
  outstandingDebtTrend: ChartPoint[];
  monthlyNewStudents: ChartPoint[];
  paidUnpaidStudents: PaidUnpaidStudents;
}

export interface ChartPoint {
  label: string;
  amount: number;
}

export interface PaidUnpaidStudents {
  paidStudents: number;
  partialStudents: number;
  unpaidStudents: number;
}

export interface FinanceReport {
  year: number;
  month?: number;
  totalExpected: number;
  totalCollected: number;
  totalOutstanding: number;
  transactionCount: number;
  transactions: PaymentTransaction[];
}

export interface FinanceFilter {
  year?: number;
  month?: number;
  courseId?: string;
  groupId?: string;
  studentId?: string;
  teacherId?: string;
  status?: PaymentStatus;
  paymentMethod?: PaymentMethod;
  dateFrom?: string;
  dateTo?: string;
  consolidated?: boolean;
}

export interface CreatePaymentTransaction {
  paymentPeriodId: string;
  amount: number;
  paymentDate: string;
  paymentMethod: PaymentMethod;
  note?: string;
}

export interface StudentListItem {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phone?: string;
  email?: string;
  isActive: boolean;
}

export interface CourseListItem {
  id: string;
  name: string;
  defaultMonthlyFee: number;
  durationMonths: number;
  isArchived: boolean;
}

export interface GroupListItem {
  id: string;
  name: string;
  courseId: string;
  courseName: string;
  teacherId: string;
  teacherName: string;
}

export const PAYMENT_STATUS_LABELS: Record<PaymentStatus, string> = {
  [PaymentStatus.Unpaid]: 'Unpaid',
  [PaymentStatus.PartiallyPaid]: 'Partially Paid',
  [PaymentStatus.Paid]: 'Paid',
  [PaymentStatus.Overdue]: 'Overdue'
};

export const PAYMENT_METHOD_LABELS: Record<PaymentMethod, string> = {
  [PaymentMethod.Cash]: 'Cash',
  [PaymentMethod.Card]: 'Card',
  [PaymentMethod.BankTransfer]: 'Bank Transfer',
  [PaymentMethod.Other]: 'Other'
};
