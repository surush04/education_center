export interface LearningCenter {

  id: string;

  name: string;

  address?: string;

  phone?: string;

  email?: string;

  isActive: boolean;

  teacherCount: number;

  courseCount: number;

  studentCount: number;

  adminCount: number;

}



export interface CreateLearningCenterRequest {

  name: string;

  address?: string;

  phone?: string;

  email?: string;

}



export interface CenterAdmin {

  id: string;

  username: string;

  isActive: boolean;

  createdAt: string;

}



export interface CreateCenterAdminRequest {

  username: string;

  password: string;

  displayName?: string;

}



export interface UpdateCredentialsRequest {

  username: string;

  password: string;

}


