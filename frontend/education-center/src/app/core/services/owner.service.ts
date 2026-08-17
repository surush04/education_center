import { HttpClient } from '@angular/common/http';

import { inject, Injectable } from '@angular/core';

import {

  CenterAdmin,

  CreateCenterAdminRequest,

  CreateLearningCenterRequest,

  LearningCenter,

  UpdateCredentialsRequest

} from '../models/owner.models';



@Injectable({ providedIn: 'root' })

export class OwnerService {

  private readonly http = inject(HttpClient);

  private readonly baseUrl = 'http://localhost:5080/api/owner';



  getCenters() {

    return this.http.get<LearningCenter[]>(`${this.baseUrl}/centers`);

  }



  createCenter(dto: CreateLearningCenterRequest) {

    return this.http.post<LearningCenter>(`${this.baseUrl}/centers`, dto);

  }



  getAdmins(centerId: string) {

    return this.http.get<CenterAdmin[]>(`${this.baseUrl}/centers/${centerId}/admins`);

  }



  createAdmin(centerId: string, dto: CreateCenterAdminRequest) {

    return this.http.post<CenterAdmin>(`${this.baseUrl}/centers/${centerId}/admins`, dto);

  }

  updateAdminCredentials(centerId: string, adminId: string, dto: UpdateCredentialsRequest) {
    return this.http.put<CenterAdmin>(`${this.baseUrl}/centers/${centerId}/admins/${adminId}/credentials`, dto);
  }

}


