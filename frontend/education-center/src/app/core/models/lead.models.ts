export interface CustomerLead {
  id: string;
  fullName: string;
  phone: string;
  email?: string;
  message?: string;
  status: 'New' | 'Contacted';
  adminMessage?: string;
  createdAt: string;
  contactedAt?: string;
}

export interface CreateLeadRequest {
  fullName: string;
  phone: string;
  email?: string;
  message?: string;
}

export interface ReplyLeadRequest {
  message: string;
}
