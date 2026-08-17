import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { apiUrl } from '../config/api-config';
import {
  CreatePaymentTransaction,
  DebtSummary,
  FinanceDashboard,
  FinanceFilter,
  FinanceReport,
  PaymentJournal,
  PaymentPeriod,
  PaymentPeriodDetail,
  PaymentTransaction,
  StudentFinanceSummary
} from '../models/finance.models';

@Injectable({ providedIn: 'root' })
export class FinanceService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api/finance');

  getPaymentPeriods(filter: FinanceFilter = {}, consolidated = false): Observable<PaymentPeriod[]> {
    return this.http.get<PaymentPeriod[]>(`${this.baseUrl}/payment-periods`, { params: this.toParams(filter, consolidated) });
  }

  getPaymentPeriod(id: string): Observable<PaymentPeriodDetail> {
    return this.http.get<PaymentPeriodDetail>(`${this.baseUrl}/payment-periods/${id}`);
  }

  getPaymentTransactions(filter: FinanceFilter = {}, consolidated = false): Observable<PaymentTransaction[]> {
    return this.http.get<PaymentTransaction[]>(`${this.baseUrl}/payment-transactions`, { params: this.toParams(filter, consolidated) });
  }

  createPaymentTransaction(dto: CreatePaymentTransaction): Observable<PaymentTransaction> {
    return this.http.post<PaymentTransaction>(`${this.baseUrl}/payment-transactions`, dto);
  }

  getPaymentJournal(filter: FinanceFilter = {}, consolidated = false): Observable<PaymentJournal> {
    return this.http.get<PaymentJournal>(`${this.baseUrl}/payment-journal`, { params: this.toParams(filter, consolidated) });
  }

  getStudentFinance(studentId: string): Observable<StudentFinanceSummary> {
    return this.http.get<StudentFinanceSummary>(`${this.baseUrl}/student/${studentId}`);
  }

  getDebts(filter: FinanceFilter = {}, consolidated = false): Observable<DebtSummary> {
    return this.http.get<DebtSummary>(`${this.baseUrl}/debts`, { params: this.toParams(filter, consolidated) });
  }

  getReports(filter: FinanceFilter = {}, consolidated = false): Observable<FinanceReport> {
    return this.http.get<FinanceReport>(`${this.baseUrl}/reports`, { params: this.toParams(filter, consolidated) });
  }

  getDashboard(year?: number, month?: number, consolidated = false): Observable<FinanceDashboard> {
    let params = new HttpParams();
    if (year) params = params.set('year', year);
    if (month) params = params.set('month', month);
    if (consolidated) params = params.set('consolidated', 'true');
    return this.http.get<FinanceDashboard>(`${this.baseUrl}/dashboard`, { params });
  }

  private toParams(filter: FinanceFilter, consolidated = false): HttpParams {
    let params = new HttpParams();
    Object.entries(filter).forEach(([key, value]) => {
      if (key === 'consolidated') return;
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, String(value));
      }
    });
    if (consolidated || filter.consolidated) {
      params = params.set('consolidated', 'true');
    }
    return params;
  }
}

@Injectable({ providedIn: 'root' })
export class LookupService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = apiUrl('/api');

  getStudents() {
    return this.http.get<any[]>(`${this.baseUrl}/students`);
  }

  getStudent(id: string) {
    return this.http.get<any>(`${this.baseUrl}/students/${id}`);
  }

  getCourses() {
    return this.http.get<any[]>(`${this.baseUrl}/courses`);
  }

  getGroups() {
    return this.http.get<any[]>(`${this.baseUrl}/groups`);
  }
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);

  getDashboard(year?: number, month?: number) {
    let params = new HttpParams();
    if (year) params = params.set('year', year);
    if (month) params = params.set('month', month);
    return this.http.get<FinanceDashboard>(apiUrl('/api/dashboard'), { params });
  }
}
