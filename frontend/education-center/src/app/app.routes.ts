import { Routes } from '@angular/router';
import { LayoutComponent } from './features/layout/layout';
import { DashboardComponent } from './features/dashboard/dashboard';
import { FinancePageComponent } from './features/finance/finance-page/finance-page';
import { StudentsListComponent } from './features/students/students-list/students-list';
import { StudentProfileComponent } from './features/students/student-profile/student-profile';
import { LoginComponent } from './features/auth/login/login';
import { TeachersAdminComponent } from './features/admin/teachers-admin/teachers-admin';
import { TeacherLayoutComponent } from './features/teacher/teacher-layout/teacher-layout';
import { TeacherCabinetComponent } from './features/teacher/teacher-cabinet/teacher-cabinet';
import { GroupJournalComponent } from './features/teacher/group-journal/group-journal';
import { CoursesAdminComponent } from './features/admin/courses-admin/courses-admin';
import { ScheduleCalendarComponent } from './features/admin/schedule-calendar/schedule-calendar';
import { LeadsListComponent } from './features/admin/leads-list/leads-list';
import { CentersPageComponent } from './features/owner/centers-page/centers-page';
import { RolesPageComponent } from './features/admin/roles-page/roles-page';
import { WebsitePageComponent } from './features/admin/website-page/website-page';
import { adminGuard, centerContextGuard, loginGuard, ownerOnlyGuard, teacherGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, canActivate: [loginGuard] },
  { path: 'owner', redirectTo: 'centers', pathMatch: 'full' },
  {
    path: 'teacher',
    component: TeacherLayoutComponent,
    canActivate: [teacherGuard],
    children: [
      { path: '', component: TeacherCabinetComponent },
      { path: 'groups/:groupId/journal', component: GroupJournalComponent },
      { path: 'groups/:groupId/students', redirectTo: 'groups/:groupId/journal', pathMatch: 'full' },
      { path: 'groups/:groupId/attendance', redirectTo: 'groups/:groupId/journal', pathMatch: 'full' }
    ]
  },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [adminGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'centers', component: CentersPageComponent, canActivate: [ownerOnlyGuard] },
      { path: 'roles', component: RolesPageComponent },
      { path: 'website', component: WebsitePageComponent },
      { path: 'finance/all', component: FinancePageComponent, canActivate: [ownerOnlyGuard] },
      { path: 'finance', component: FinancePageComponent, canActivate: [centerContextGuard] },
      { path: 'dashboard', component: DashboardComponent, canActivate: [centerContextGuard] },
      { path: 'students', component: StudentsListComponent, canActivate: [centerContextGuard] },
      { path: 'leads', component: LeadsListComponent, canActivate: [centerContextGuard] },
      { path: 'students/:id', component: StudentProfileComponent, canActivate: [centerContextGuard] },
      { path: 'teachers', component: TeachersAdminComponent, canActivate: [centerContextGuard] },
      { path: 'courses', component: CoursesAdminComponent, canActivate: [centerContextGuard] },
      { path: 'calendar', component: ScheduleCalendarComponent, canActivate: [centerContextGuard] },
      { path: 'courses/groups/:groupId/journal', component: GroupJournalComponent, canActivate: [centerContextGuard] }
    ]
  }
];
