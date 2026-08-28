export interface LocalizedField {
  tg: string;
  ru: string;
  en: string;
}

export interface WebsiteSettings {
  satisfactionPercent: number | null;
}

export interface UpdateWebsiteSettingsRequest {
  satisfactionPercent: number | null;
}

export interface WebsiteTeacher {
  id: string;
  fullName: string;
  centerName?: string;
  subject?: string;
  bio?: LocalizedField;
  experience?: LocalizedField;
  photoUrl?: string;
  isActive: boolean;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
}

export interface WebsiteCourse {
  id: string;
  name: string;
  description?: LocalizedField;
  duration?: LocalizedField;
  schedule?: LocalizedField;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
}

export interface WebsiteCenter {
  id: string;
  name: string;
  address?: string;
  phone?: string;
  email?: string;
  description?: LocalizedField;
  workingHours?: string;
  mapUrl?: string;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
}

export interface UpdateWebsiteTeacherRequest {
  bio?: LocalizedField;
  experience?: LocalizedField;
  photoUrl?: string;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
  subject?: string;
}

export interface UpdateWebsiteCourseRequest {
  description?: LocalizedField;
  duration?: LocalizedField;
  schedule?: LocalizedField;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
}

export interface UpdateWebsiteCenterRequest {
  description?: LocalizedField;
  workingHours?: string;
  mapUrl?: string;
  showOnWebsite: boolean;
  websiteDisplayOrder: number;
  address?: string;
  phone?: string;
  email?: string;
}
