import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CustomerLead, CreateLeadRequest, ReplyLeadRequest } from '../models/lead.models';

const API = 'http://localhost:5080/api/leads';

@Injectable({ providedIn: 'root' })
export class LeadService {
  private readonly http = inject(HttpClient);

  create(dto: CreateLeadRequest) {
    return this.http.post<CustomerLead>(API, dto);
  }

  getAll() {
    return this.http.get<CustomerLead[]>(API);
  }

  getNewCount() {
    return this.http.get<{ count: number }>(`${API}/new-count`);
  }

  reply(id: string, dto: ReplyLeadRequest) {
    return this.http.post<CustomerLead>(`${API}/${id}/reply`, dto);
  }
}
