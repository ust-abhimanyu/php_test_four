import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: 'change-password', loadComponent: () => import('./features/change-password/change-password.component').then(m => m.ChangePasswordComponent) },
  { path: 'enroll-history', loadComponent: () => import('./features/enroll-history/enroll-history.component').then(m => m.EnrollHistoryComponent) },
  { path: 'enroll', loadComponent: () => import('./features/enroll/enroll.component').then(m => m.EnrollComponent) },
  { path: 'index', loadComponent: () => import('./features/index/index.component').then(m => m.IndexComponent) },
  { path: 'my-profile', loadComponent: () => import('./features/my-profile/my-profile.component').then(m => m.MyProfileComponent) },
  { path: 'pincode-verification', loadComponent: () => import('./features/pincode-verification/pincode-verification.component').then(m => m.PincodeVerificationComponent) },
  { path: 'print', loadComponent: () => import('./features/print/print.component').then(m => m.PrintComponent) },
  { path: 'admin/change-password', loadComponent: () => import('./features/admin-change-password/admin-change-password.component').then(m => m.AdminChangePasswordComponent) },
  { path: 'admin/course', loadComponent: () => import('./features/admin-course/admin-course.component').then(m => m.AdminCourseComponent) },
  { path: 'admin/department', loadComponent: () => import('./features/admin-department/admin-department.component').then(m => m.AdminDepartmentComponent) },
  { path: 'admin/edit-course', loadComponent: () => import('./features/admin-edit-course/admin-edit-course.component').then(m => m.AdminEditCourseComponent) },
  { path: 'admin/edit-student-profile', loadComponent: () => import('./features/admin-edit-student-profile/admin-edit-student-profile.component').then(m => m.AdminEditStudentProfileComponent) },
  { path: 'admin/enroll-history', loadComponent: () => import('./features/admin-enroll-history/admin-enroll-history.component').then(m => m.AdminEnrollHistoryComponent) },
  { path: 'admin/index', loadComponent: () => import('./features/admin-index/admin-index.component').then(m => m.AdminIndexComponent) },
  { path: 'admin/level', loadComponent: () => import('./features/admin-level/admin-level.component').then(m => m.AdminLevelComponent) },
  { path: 'admin/manage-students', loadComponent: () => import('./features/admin-manage-students/admin-manage-students.component').then(m => m.AdminManageStudentsComponent) },
  { path: 'admin/print', loadComponent: () => import('./features/admin-print/admin-print.component').then(m => m.AdminPrintComponent) },
  { path: 'admin/semester', loadComponent: () => import('./features/admin-semester/admin-semester.component').then(m => m.AdminSemesterComponent) },
  { path: 'admin/session', loadComponent: () => import('./features/admin-session/admin-session.component').then(m => m.AdminSessionComponent) },
  { path: 'admin/student-registration', loadComponent: () => import('./features/admin-student-registration/admin-student-registration.component').then(m => m.AdminStudentRegistrationComponent) },
  { path: 'admin/user-log', loadComponent: () => import('./features/admin-user-log/admin-user-log.component').then(m => m.AdminUserLogComponent) },
  { path: 'admin/includes/header', loadComponent: () => import('./features/admin-includes-header/admin-includes-header.component').then(m => m.AdminIncludesHeaderComponent) },
  { path: 'includes/header', loadComponent: () => import('./features/includes-header/includes-header.component').then(m => m.IncludesHeaderComponent) },
  { path: '', pathMatch: 'full', redirectTo: 'home' },
  { path: '**', redirectTo: 'home' }
];