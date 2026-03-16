import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private api: ApiService) {}
  post_api_Admin_validate_password(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Admin/validate-password`, body); }
  put_api_Admin_change_password(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Admin/change-password`, body); }
  get_api_Admin_check_student_regno__regno(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/check-student-regno/{regno}`, { params }); }
  get_api_Admin_courses(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/courses`, { params }); }
  get_api_Admin_courses__id(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/courses/{id}`, { params }); }
  get_api_Admin_departments(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/departments`, { params }); }
  delete_api_Admin_departments__id(params?: any) : Observable<any> { return this.http.delete<any>(`${this.base}api/Admin/departments/{id}`); }
  put_api_Admin_students__regno__profile(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Admin/students/{regno}/profile`, body); }
  delete_api_Admin_students__regno(params?: any) : Observable<any> { return this.http.delete<any>(`${this.base}api/Admin/students/{regno}`); }
  get_api_Admin_enrollment_history(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/enrollment-history`, { params }); }
  post_api_Admin_login(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Admin/login`, body); }
  get_api_Admin_levels(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/levels`, { params }); }
  delete_api_Admin_levels__id(params?: any) : Observable<any> { return this.http.delete<any>(`${this.base}api/Admin/levels/{id}`); }
  post_api_Admin_logout(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Admin/logout`, body); }
  put_api_Admin_students__regno__password(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Admin/students/{regno}/password`, body); }
  get_api_Admin_students(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/students`, { params }); }
  get_api_Admin_courses__courseId__print(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/courses/{courseId}/print`, { params }); }
  get_api_Admin_semesters(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/semesters`, { params }); }
  delete_api_Admin_semesters__id(params?: any) : Observable<any> { return this.http.delete<any>(`${this.base}api/Admin/semesters/{id}`); }
  get_api_Admin_sessions(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/sessions`, { params }); }
  delete_api_Admin_sessions__id(params?: any) : Observable<any> { return this.http.delete<any>(`${this.base}api/Admin/sessions/{id}`); }
  post_api_Admin_students_register(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Admin/students/register`, body); }
  get_api_Admin_userlogs(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Admin/userlogs`, { params }); }
  get_api_Standalone_validate_password(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/validate-password`, { params }); }
  put_api_Standalone_change_password(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Standalone/change-password`, body); }
  get_api_Standalone_check_enrollment(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/check-enrollment`, { params }); }
  get_api_Standalone_course_enrollment_count(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/course-enrollment-count`, { params }); }
  get_api_Standalone_course_available_seats(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/course-available-seats`, { params }); }
  get_api_Standalone_enroll_history(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/enroll-history`, { params }); }
  post_api_Standalone_enroll(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Standalone/enroll`, body); }
  get_api_Standalone_student_by_regno(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/student-by-regno`, { params }); }
  get_api_Standalone_sessions(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/sessions`, { params }); }
  get_api_Standalone_departments(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/departments`, { params }); }
  get_api_Standalone_levels(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/levels`, { params }); }
  get_api_Standalone_semesters(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/semesters`, { params }); }
  get_api_Standalone_courses(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/courses`, { params }); }
  post_api_Standalone_login(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Standalone/login`, body); }
  post_api_Standalone_login_log(body: any) : Observable<any> { return this.http.post<any>(`${this.base}api/Standalone/login-log`, body); }
  put_api_Standalone_logout(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Standalone/logout`, body); }
  put_api_Standalone_my_profile(body: any) : Observable<any> { return this.http.put<any>(`${this.base}api/Standalone/my-profile`, body); }
  get_api_Standalone_verify_pincode(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/verify-pincode`, { params }); }
  get_api_Standalone_print_enrollment(params?: any) : Observable<any> { return this.http.get<any>(`${this.base}api/Standalone/print-enrollment`, { params }); }
}