# Migration Report

**Project**: None

**Frontend generated**: No

**Frontend files count**: 0

**Backend files generated**: 73

**API endpoints discovered**: 42

## Component coverage gaps (PHP pages with no Angular component)

- pincode-verification.php
- index.php
- admin\edit-student-profile.php
- admin\student-registration.php
- enroll.php
- admin\edit-course.php
- admin\includes\menubar.php
- change-password.php
- includes\footer.php
- enroll-history.php
- admin\semester.php
- admin\manage-students.php
- my-profile.php
- admin\index.php
- includes\header.php
- admin\logout.php
- admin\level.php
- admin\department.php
- print.php
- admin\course.php
- check_availability.php
- admin\includes\config.php
- admin\change-password.php
- admin\user-log.php
- admin\enroll-history.php
- logout.php
- admin\session.php
- admin\includes\footer.php
- admin\print.php
- includes\menubar.php
- includes\config.php
- admin\includes\header.php
- admin\check_availability.php

## Migration Plan

No automated migration plan generated. Manual review recommended.

## Frontend Coverage (PHP page -> Angular route mapping)

- **change-password** -> `/change-password` Confidence: 0.60
- **enroll-history** -> `/enroll-history` Confidence: 0.60
- **enroll** -> `/enroll` Confidence: 0.60
- **index** -> `/index` Confidence: 0.60
- **my-profile** -> `/my-profile` Confidence: 0.60
- **pincode-verification** -> `/pincode-verification` Confidence: 0.60
- **print** -> `/print` Confidence: 0.60
- **admin-change-password** -> `/admin/change-password` Confidence: 0.60
- **admin-course** -> `/admin/course` Confidence: 0.60
- **admin-department** -> `/admin/department` Confidence: 0.60
- **admin-edit-course** -> `/admin/edit-course` Confidence: 0.60
- **admin-edit-student-profile** -> `/admin/edit-student-profile` Confidence: 0.60
- **admin-enroll-history** -> `/admin/enroll-history` Confidence: 0.60
- **admin-index** -> `/admin/index` Confidence: 0.60
- **admin-level** -> `/admin/level` Confidence: 0.60
- **admin-manage-students** -> `/admin/manage-students` Confidence: 0.60
- **admin-print** -> `/admin/print` Confidence: 0.60
- **admin-semester** -> `/admin/semester` Confidence: 0.60
- **admin-session** -> `/admin/session` Confidence: 0.60
- **admin-student-registration** -> `/admin/student-registration` Confidence: 0.60
- **admin-user-log** -> `/admin/user-log` Confidence: 0.60
- **admin-includes-header** -> `/admin/includes/header` Confidence: 0.60
- **includes-header** -> `/includes/header` Confidence: 0.60

## Generated Angular Components / Files

No Angular files generated.

## Preprocessed PHP (intent summary)

- change-password.php: intent=login forms=1 tables=0 loops=0 includes=4
- check_availability.php: intent=generic forms=0 tables=0 loops=0 includes=1
- enroll-history.php: intent=report forms=0 tables=1 loops=0 includes=4
- enroll.php: intent=report forms=1 tables=0 loops=0 includes=4
- index.php: intent=login forms=1 tables=0 loops=0 includes=3
- logout.php: intent=generic forms=0 tables=0 loops=0 includes=1
- my-profile.php: intent=report forms=1 tables=0 loops=0 includes=4
- pincode-verification.php: intent=login forms=1 tables=0 loops=0 includes=4
- print.php: intent=report forms=0 tables=1 loops=0 includes=1
- admin\change-password.php: intent=login forms=1 tables=0 loops=0 includes=4
- admin\check_availability.php: intent=generic forms=0 tables=0 loops=0 includes=1
- admin\course.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\department.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\edit-course.php: intent=form forms=1 tables=0 loops=0 includes=4
- admin\edit-student-profile.php: intent=report forms=1 tables=0 loops=0 includes=4
- admin\enroll-history.php: intent=report forms=0 tables=1 loops=0 includes=4
- admin\index.php: intent=login forms=1 tables=0 loops=0 includes=3
- admin\level.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\logout.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\manage-students.php: intent=confirmation-dialog forms=0 tables=1 loops=0 includes=4
- admin\print.php: intent=report forms=0 tables=1 loops=0 includes=1
- admin\semester.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\session.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\student-registration.php: intent=login forms=1 tables=0 loops=0 includes=4
- admin\user-log.php: intent=generic forms=0 tables=1 loops=0 includes=4
- admin\includes\config.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\includes\footer.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\includes\header.php: intent=report forms=0 tables=0 loops=0 includes=0
- admin\includes\menubar.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\config.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\footer.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\header.php: intent=report forms=0 tables=0 loops=0 includes=1
- includes\menubar.php: intent=generic forms=0 tables=0 loops=0 includes=0

## API Endpoints (summary)

- **api/Admin/validate-password**: `POST` `api/Admin/validate-password`  Auth: None
- **api/Admin/change-password**: `PUT` `api/Admin/change-password`  Auth: None
- **api/Admin/check-student-regno/{regno}**: `GET` `api/Admin/check-student-regno/{regno}`  Auth: None
- **api/Admin/courses**: `GET` `api/Admin/courses`  Auth: None
- **api/Admin/courses/{id}**: `GET` `api/Admin/courses/{id}`  Auth: None
- **api/Admin/departments**: `GET` `api/Admin/departments`  Auth: None
- **api/Admin/departments/{id}**: `DELETE` `api/Admin/departments/{id}`  Auth: None
- **api/Admin/students/{regno}/profile**: `PUT` `api/Admin/students/{regno}/profile`  Auth: None
- **api/Admin/students/{regno}**: `DELETE` `api/Admin/students/{regno}`  Auth: None
- **api/Admin/enrollment-history**: `GET` `api/Admin/enrollment-history`  Auth: None
- **api/Admin/login**: `POST` `api/Admin/login`  Auth: None
- **api/Admin/levels**: `GET` `api/Admin/levels`  Auth: None
- **api/Admin/levels/{id}**: `DELETE` `api/Admin/levels/{id}`  Auth: None
- **api/Admin/logout**: `POST` `api/Admin/logout`  Auth: None
- **api/Admin/students/{regno}/password**: `PUT` `api/Admin/students/{regno}/password`  Auth: None
- **api/Admin/students**: `GET` `api/Admin/students`  Auth: None
- **api/Admin/courses/{courseId}/print**: `GET` `api/Admin/courses/{courseId}/print`  Auth: None
- **api/Admin/semesters**: `GET` `api/Admin/semesters`  Auth: None
- **api/Admin/semesters/{id}**: `DELETE` `api/Admin/semesters/{id}`  Auth: None
- **api/Admin/sessions**: `GET` `api/Admin/sessions`  Auth: None
- **api/Admin/sessions/{id}**: `DELETE` `api/Admin/sessions/{id}`  Auth: None
- **api/Admin/students/register**: `POST` `api/Admin/students/register`  Auth: None
- **api/Admin/userlogs**: `GET` `api/Admin/userlogs`  Auth: None
- **api/Standalone/validate-password**: `GET` `api/Standalone/validate-password`  Auth: None
- **api/Standalone/change-password**: `PUT` `api/Standalone/change-password`  Auth: None
- **api/Standalone/check-enrollment**: `GET` `api/Standalone/check-enrollment`  Auth: None
- **api/Standalone/course-enrollment-count**: `GET` `api/Standalone/course-enrollment-count`  Auth: None
- **api/Standalone/course-available-seats**: `GET` `api/Standalone/course-available-seats`  Auth: None
- **api/Standalone/enroll-history**: `GET` `api/Standalone/enroll-history`  Auth: None
- **api/Standalone/enroll**: `POST` `api/Standalone/enroll`  Auth: None
- **api/Standalone/student-by-regno**: `GET` `api/Standalone/student-by-regno`  Auth: None
- **api/Standalone/sessions**: `GET` `api/Standalone/sessions`  Auth: None
- **api/Standalone/departments**: `GET` `api/Standalone/departments`  Auth: None
- **api/Standalone/levels**: `GET` `api/Standalone/levels`  Auth: None
- **api/Standalone/semesters**: `GET` `api/Standalone/semesters`  Auth: None
- **api/Standalone/courses**: `GET` `api/Standalone/courses`  Auth: None
- **api/Standalone/login**: `POST` `api/Standalone/login`  Auth: None
- **api/Standalone/login-log**: `POST` `api/Standalone/login-log`  Auth: None
- **api/Standalone/logout**: `PUT` `api/Standalone/logout`  Auth: None
- **api/Standalone/my-profile**: `PUT` `api/Standalone/my-profile`  Auth: None
- **api/Standalone/verify-pincode**: `GET` `api/Standalone/verify-pincode`  Auth: None
- **api/Standalone/print-enrollment**: `GET` `api/Standalone/print-enrollment`  Auth: None

## TSC / TypeScript check (truncated)

No TSC log available.

## Manual review / notes

- Validate endpoints and DTO mappings manually.
- Check generated component templates that referenced raw PHP logic (e.g., server-side includes, sessions).
- Review any low-confidence pages/components reported by the UI extraction chain.

## Quick QA checklist

- [ ] Auth flow validated (login/refresh)
- [ ] Reactive forms validated
- [ ] Lazy loading applied for each feature
- [ ] TrackBy applied for large lists
- [ ] TSC errors zero
- [ ] Manual mapping of PHP includes -> shared components
