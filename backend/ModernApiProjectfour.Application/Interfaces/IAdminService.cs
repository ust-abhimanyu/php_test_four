using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Application.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Application.Models;

namespace ModernApiProjectfour.Application.Interfaces
{
    public interface IAdminService
    {
        Task<bool> ValidateAdminPasswordAsync(string password);

        Task<bool> UpdateAdminPasswordAsync(int adminId, string newPassword);

        Task<bool> CheckStudentRegnoExistsAsync(string regno);

        Task<CourseModel> CreateCourseAsync(string courseCode, string courseName, string courseUnit, int seatLimit);

        Task<bool> DeleteCourseWithDependencyCheckAsync(int courseId);

        Task<IEnumerable<CourseModel>> GetAllCoursesAsync();

        Task<DepartmentModel> CreateDepartmentAsync(string departmentName);

        Task<bool> DeleteDepartmentAsync(int id);

        Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync();

        Task<CourseModel> UpdateCourseAsync(int id, string courseCode, string courseName, string courseUnit, int seatLimit);

        Task<CourseModel?> GetCourseByIdAsync(int id);

        Task<bool> UpdateStudentProfileAsync(string regid, string studentname, string photo, decimal cgpa);

        Task<StudentModel?> GetStudentByRegnoAsync(string regid);

        Task<IEnumerable<EnrollmentHistoryModel>> GetEnrollmentHistoryAsync();

        Task<AdminModel?> AuthenticateAdminAsync(string username, string password);

        Task<LevelModel> CreateLevelAsync(string levelName);

        Task<bool> DeleteLevelAsync(int id);

        Task<IEnumerable<LevelModel>> GetAllLevelsAsync();

        Task<bool> AdminLogoutAsync();

        Task<bool> DeleteStudentAsync(string studentRegno);

        Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword);

        Task<IEnumerable<StudentModel>> GetAllStudentsAsync();

        Task<IEnumerable<CourseEnrollmentPrintModel>> GetPrintableCourseEnrollmentDetailsAsync(int courseId);

        Task<SemesterModel> CreateSemesterAsync(string semesterName);

        Task<bool> DeleteSemesterAsync(int semesterId);

        Task<IEnumerable<SemesterModel>> GetAllSemestersAsync();

        Task<SessionModel> CreateSessionAsync(string sessionName);

        Task<bool> DeleteSessionAsync(int sessionId);

        Task<IEnumerable<SessionModel>> GetAllSessionsAsync();

        Task<StudentModel> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode);

        Task<IEnumerable<UserlogModel>> GetAllUserlogsAsync();
    }
}
