import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CustomerLead, CreateLeadRequest, ReplyLeadRequest } from '../models/lead.models';
import { apiUrl } from '../config/api-config';

@Injectable({ providedIn: 'root' })
export class LeadService {
  private readonly http = inject(HttpClient);
  private readonly api = apiUrl('/api/leads');

  create(dto: CreateLeadRequest) {
    return this.http.post<CustomerLead>(this.api, dto);
  }

  getAll() {
    return this.http.get<CustomerLead[]>(this.api);
  }

  getNewCount() {
    return this.http.get<{ count: number }>(`${this.api}/new-count`);
  }

  reply(id: string, dto: ReplyLeadRequest) {
    return this.http.post<CustomerLead>(`${this.api}/${id}/reply`, dto);
  }
}
