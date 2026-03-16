using ModernApiProjectfour.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ModernApiProjectfour.Application.Models;
using ModernApiProjectfour.Application.Interfaces;
using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Infrastructure.Data;

namespace ModernApiProjectfour.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly ILevelRepository _levelRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(ApplicationDbContext context, ILogger<AdminService> logger, ILevelRepository levelRepository, IStudentRepository studentRepository)
        {
            _context = context;
            _logger = logger;
            _levelRepository = levelRepository;
            _studentRepository = studentRepository;

        }

        public async Task<bool> ValidateAdminPasswordAsync(string password)
{
    if (string.IsNullOrWhiteSpace(password))
    {
        return false;
    }

    var admin = await _context.Admins
        .AsNoTracking()
        .FirstOrDefaultAsync(a => a.Password == password);

    return admin != null;
}

        public async Task<bool> UpdateAdminPasswordAsync(int adminId, string newPassword)
{
    if (string.IsNullOrWhiteSpace(newPassword))
    {
        _logger.LogWarning("UpdateAdminPasswordAsync called with empty password");
        return false;
    }

    var admin = await _context.Admins.FindAsync(adminId);
    if (admin == null)
    {
        _logger.LogWarning("Admin with ID {AdminId} not found", adminId);
        return false;
    }

    admin.Password = newPassword;
    admin.UpdationDate = DateTime.UtcNow;

    _context.Admins.Update(admin);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Password updated for admin ID {AdminId}", adminId);
    return true;
}

        public async Task<bool> CheckStudentRegnoExistsAsync(string regno)
{
    if (string.IsNullOrWhiteSpace(regno))
    {
        return false;
    }

    return await _context.Students
        .AsNoTracking()
        .AnyAsync(s => s.StudentRegno == regno);
}

        public async Task<CourseModel> CreateCourseAsync(string courseCode, string courseName, string courseUnit, int seatLimit)
{
    if (string.IsNullOrWhiteSpace(courseCode) || string.IsNullOrWhiteSpace(courseName))
    {
        throw new ArgumentException("Course code and name are required");
    }

    var course = new Course
    {
        CourseCode = courseCode,
        CourseName = courseName,
        CourseUnit = courseUnit,
        NoofSeats = seatLimit,
        CreationDate = DateTime.UtcNow
    };

    await _context.Courses.AddAsync(course);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Course created with ID {CourseId}", course.Id);

    return new CourseModel
    {
        Id = course.Id,
        CourseCode = course.CourseCode,
        CourseName = course.CourseName,
        CourseUnit = course.CourseUnit,
        NoofSeats = course.NoofSeats,
        CreationDate = course.CreationDate
    };
}

        public async Task<bool> DeleteCourseWithDependencyCheckAsync(int courseId)
{
    var course = await _context.Courses.FindAsync(courseId);
    if (course == null)
    {
        _logger.LogWarning("Course with ID {CourseId} not found", courseId);
        return false;
    }

    // Check for dependent records in courseenrolls table
    var hasDependentEnrollments = await _context.Courseenrolls
        .AsNoTracking()
        .AnyAsync(ce => ce.Course == courseId);

    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete course ID {CourseId} - dependent enrollment records exist", courseId);
        return false;
    }

    _context.Courses.Remove(course);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Course with ID {CourseId} deleted successfully", courseId);
    return true;
}

        public async Task<IEnumerable<CourseModel>> GetAllCoursesAsync()
{
    try
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.CourseName)
            .ToListAsync();

        return courses.Select(c => new CourseModel
        {
            Id = c.Id,
            CourseCode = c.CourseCode,
            CourseName = c.CourseName,
            CourseUnit = c.CourseUnit,
            NoofSeats = c.NoofSeats,
            CreationDate = c.CreationDate,
            UpdationDate = c.UpdationDate
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all courses");
        throw;
    }
}

        public async Task<DepartmentModel> CreateDepartmentAsync(string departmentName)
{
    if (string.IsNullOrWhiteSpace(departmentName))
    {
        throw new ArgumentException("Department name cannot be null or empty.", nameof(departmentName));
    }

    try
    {
        var department = new Department
        {
            DepartmentName = departmentName,
            CreationDate = DateTime.UtcNow
        };

        await _context.Departments.AddAsync(department);
        await _context.SaveChangesAsync();

        return new DepartmentModel
        {
            Id = department.Id,
            DepartmentName = department.DepartmentName,
            CreationDate = department.CreationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating department: {DepartmentName}", departmentName);
        throw;
    }
}

        public async Task<bool> DeleteDepartmentAsync(int id)
{
    try
    {
        // Check for dependent records in courseenrolls table
        var hasDependentEnrollments = await _context.Courseenrolls
            .AnyAsync(ce => ce.Department == id);

        if (hasDependentEnrollments)
        {
            _logger.LogWarning("Cannot delete department {DepartmentId} - dependent course enrollments exist", id);
            return false;
        }

        // Check for dependent records in students table (if department is stored as string ID)
        var hasDependentStudents = await _context.Students
            .AnyAsync(s => s.Department == id.ToString());

        if (hasDependentStudents)
        {
            _logger.LogWarning("Cannot delete department {DepartmentId} - dependent students exist", id);
            return false;
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return false;
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error deleting department {DepartmentId}", id);
        throw;
    }
}

        public async Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync()
{
    try
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentName)
            .ToListAsync();

        return departments.Select(d => new DepartmentModel
        {
            Id = d.Id,
            DepartmentName = d.DepartmentName,
            CreationDate = d.CreationDate
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all departments");
        throw;
    }
}

        public async Task<CourseModel> UpdateCourseAsync(int id, string courseCode, string courseName, string courseUnit, int seatLimit)
{
    if (string.IsNullOrWhiteSpace(courseCode))
    {
        throw new ArgumentException("Course code cannot be null or empty.", nameof(courseCode));
    }

    if (string.IsNullOrWhiteSpace(courseName))
    {
        throw new ArgumentException("Course name cannot be null or empty.", nameof(courseName));
    }

    if (string.IsNullOrWhiteSpace(courseUnit))
    {
        throw new ArgumentException("Course unit cannot be null or empty.", nameof(courseUnit));
    }

    if (seatLimit < 0)
    {
        throw new ArgumentException("Seat limit cannot be negative.", nameof(seatLimit));
    }

    try
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            throw new InvalidOperationException($"Course with ID {id} not found.");
        }

        course.CourseCode = courseCode;
        course.CourseName = courseName;
        course.CourseUnit = courseUnit;
        course.NoofSeats = seatLimit;
        course.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Courses.Update(course);
        await _context.SaveChangesAsync();

        return new CourseModel
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            CourseName = course.CourseName,
            CourseUnit = course.CourseUnit,
            NoofSeats = course.NoofSeats,
            CreationDate = course.CreationDate,
            UpdationDate = course.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating course {CourseId}", id);
        throw;
    }
}

        public async Task<CourseModel?> GetCourseByIdAsync(int id)
{
    try
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return null;
        }

        return new CourseModel
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            CourseName = course.CourseName,
            CourseUnit = course.CourseUnit,
            NoofSeats = course.NoofSeats,
            CreationDate = course.CreationDate,
            UpdationDate = course.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving course with ID {CourseId}", id);
        throw;
    }
}

        public async Task<bool> UpdateStudentProfileAsync(string regid, string studentname, string photo, decimal cgpa)
{
    try
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentRegno == regid);

        if (student == null)
        {
            _logger.LogWarning("Student with registration number {RegNo} not found", regid);
            return false;
        }

        student.StudentName = studentname;
        student.StudentPhoto = photo;
        student.Cgpa = cgpa;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Student profile updated for {RegNo}", regid);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating student profile for {RegNo}", regid);
        throw;
    }
}

        public async Task<StudentModel?> GetStudentByRegnoAsync(string regid)
{
    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == regid);

        if (student == null)
        {
            return null;
        }

        return new StudentModel
        {
            StudentRegno = student.StudentRegno,
            StudentPhoto = student.StudentPhoto,
            Password = student.Password,
            StudentName = student.StudentName,
            Pincode = student.Pincode,
            Session = student.Session,
            Department = student.Department,
            Semester = student.Semester,
            Cgpa = student.Cgpa,
            Creationdate = student.Creationdate,
            UpdationDate = student.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving student with registration number {RegNo}", regid);
        throw;
    }
}

        public async Task<IEnumerable<EnrollmentHistoryModel>> GetEnrollmentHistoryAsync()
{
    try
    {
        var enrollmentHistory = await _context.Courseenrolls
            .AsNoTracking()
            .Join(_context.Courses,
                ce => ce.Course,
                c => c.Id,
                (ce, c) => new { ce, c })
            .Join(_context.Sessions,
                x => x.ce.Session,
                s => s.Id,
                (x, s) => new { x.ce, x.c, s })
            .Join(_context.Departments,
                x => x.ce.Department,
                d => d.Id,
                (x, d) => new { x.ce, x.c, x.s, d })
            .Join(_context.Semesters,
                x => x.ce.Semester,
                sem => sem.Id,
                (x, sem) => new { x.ce, x.c, x.s, x.d, sem })
            .Join(_context.Students,
                x => x.ce.StudentRegno,
                st => st.StudentRegno,
                (x, st) => new EnrollmentHistoryModel
                {
                    CourseId = x.ce.Course,
                    CourseName = x.c.CourseName,
                    SessionName = x.s.SessionName,
                    DepartmentName = x.d.DepartmentName,
                    EnrollDate = x.ce.EnrollDate,
                    SemesterName = x.sem.SemesterName,
                    StudentName = st.StudentName,
                    StudentRegno = st.StudentRegno
                })
            .ToListAsync();

        return enrollmentHistory;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving enrollment history");
        throw;
    }
}

        public async Task<AdminModel?> AuthenticateAdminAsync(string username, string password)
{
    try
    {
        var admin = await _context.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

        if (admin == null)
        {
            _logger.LogWarning("Failed authentication attempt for username {Username}", username);
            return null;
        }

        return new AdminModel
        {
            Id = admin.Id,
            Username = admin.Username,
            Password = admin.Password,
            CreationDate = admin.CreationDate,
            UpdationDate = admin.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error authenticating admin with username {Username}", username);
        throw;
    }
}

        public async Task<LevelModel> CreateLevelAsync(string levelName)
{
    if (string.IsNullOrWhiteSpace(levelName))
    {
        throw new ArgumentException("Level name cannot be null or empty.", nameof(levelName));
    }

    var level = new Level
    {
        LevelName = levelName,
        CreationDate = DateTime.UtcNow
    };

    var addedLevel = await _levelRepository.AddAsync(level);

    return new LevelModel
    {
        Id = addedLevel.Id,
        LevelName = addedLevel.LevelName,
        CreationDate = addedLevel.CreationDate
    };
}

        public async Task<bool> DeleteLevelAsync(int id)
{
    // Check for dependent records in courseenrolls table
    var dependentEnrollments = await _context.Courseenrolls
        .Where(ce => ce.Level == id)
        .AnyAsync();

    if (dependentEnrollments)
    {
        _logger.LogWarning("Cannot delete level with ID {LevelId} because it has dependent course enrollments.", id);
        return false;
    }

    return await _levelRepository.DeleteAsync(id);
}

        public async Task<IEnumerable<LevelModel>> GetAllLevelsAsync()
{
    var levels = await _levelRepository.GetAllAsync();

    return levels.Select(l => new LevelModel
    {
        Id = l.Id,
        LevelName = l.LevelName,
        CreationDate = l.CreationDate
    }).ToList();
}

        public async Task<bool> AdminLogoutAsync()
{
    // In a modern API context, logout is typically handled by token invalidation
    // or session management at the authentication layer.
    // This method serves as a placeholder for any cleanup logic needed.
    _logger.LogInformation("Admin logout requested.");
    
    // Return true to indicate successful logout processing
    // Actual session/token invalidation would be handled by the authentication middleware
    return await Task.FromResult(true);
}

        public async Task<bool> DeleteStudentAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    // Check for dependent records in courseenrolls table
    var dependentEnrollments = await _context.Courseenrolls
        .Where(ce => ce.StudentRegno == studentRegno)
        .AnyAsync();

    if (dependentEnrollments)
    {
        _logger.LogWarning("Cannot delete student with registration number {StudentRegno} because they have course enrollments.", studentRegno);
        return false;
    }

    // Check for dependent records in userlog table
    var dependentLogs = await _context.Userlogs
        .Where(ul => ul.StudentRegno == studentRegno)
        .AnyAsync();

    if (dependentLogs)
    {
        _logger.LogWarning("Cannot delete student with registration number {StudentRegno} because they have user log entries.", studentRegno);
        return false;
    }

    return await _studentRepository.DeleteAsync(studentRegno);
}

        public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateStudentPasswordAsync called with null or empty studentRegno");
        return false;
    }

    if (string.IsNullOrWhiteSpace(newPassword))
    {
        _logger.LogWarning("UpdateStudentPasswordAsync called with null or empty newPassword");
        return false;
    }

    try
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
        if (student == null)
        {
            _logger.LogWarning($"Student with registration number {studentRegno} not found");
            return false;
        }

        student.Password = newPassword;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Password updated successfully for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating password for student {studentRegno}");
        return false;
    }
}

        public async Task<IEnumerable<StudentModel>> GetAllStudentsAsync()
{
    try
    {
        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.StudentRegno)
            .ToListAsync();

        var studentDtos = students.Select(s => new StudentModel
        {
            StudentRegno = s.StudentRegno,
            StudentPhoto = s.StudentPhoto,
            Password = s.Password,
            StudentName = s.StudentName,
            Pincode = s.Pincode,
            Session = s.Session,
            Department = s.Department,
            Semester = s.Semester,
            Cgpa = s.Cgpa,
            Creationdate = s.Creationdate,
            UpdationDate = s.UpdationDate
        }).ToList();

        return studentDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all students");
        throw;
    }
}

        public async Task<IEnumerable<CourseEnrollmentPrintModel>> GetPrintableCourseEnrollmentDetailsAsync(int courseId)
{
    try
    {
        var enrollmentDetails = await (from ce in _context.Courseenrolls
                                       join c in _context.Courses on ce.Course equals c.Id
                                       join sess in _context.Sessions on ce.Session equals sess.Id
                                       join dept in _context.Departments on ce.Department equals dept.Id
                                       join lvl in _context.Levels on ce.Level equals lvl.Id
                                       join s in _context.Students on ce.StudentRegno equals s.StudentRegno
                                       join sem in _context.Semesters on ce.Semester equals sem.Id
                                       where ce.Course == courseId
                                       select new CourseEnrollmentPrintModel
                                       {
                                           CourseName = c.CourseName,
                                           CourseCode = c.CourseCode,
                                           CourseUnit = c.CourseUnit,
                                           SessionName = sess.SessionName,
                                           DepartmentName = dept.DepartmentName,
                                           LevelName = lvl.LevelName,
                                           EnrollDate = ce.EnrollDate,
                                           SemesterName = sem.SemesterName,
                                           StudentName = s.StudentName,
                                           StudentPhoto = s.StudentPhoto,
                                           StudentCgpa = s.Cgpa,
                                           StudentRegno = s.StudentRegno,
                                           StudentRegistrationDate = s.Creationdate
                                       }).ToListAsync();

        return enrollmentDetails;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error retrieving printable course enrollment details for course {courseId}");
        throw;
    }
}

        public async Task<SemesterModel> CreateSemesterAsync(string semesterName)
{
    if (string.IsNullOrWhiteSpace(semesterName))
    {
        _logger.LogWarning("CreateSemesterAsync called with null or empty semesterName");
        throw new ArgumentException("Semester name cannot be null or empty", nameof(semesterName));
    }

    try
    {
        var semester = new Semester
        {
            SemesterName = semesterName,
            CreationDate = DateTime.UtcNow,
            UpdationDate = null
        };

        await _context.Semesters.AddAsync(semester);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Semester '{semesterName}' created successfully with ID {semester.Id}");

        return new SemesterModel
        {
            Id = semester.Id,
            SemesterName = semester.SemesterName,
            CreationDate = semester.CreationDate,
            UpdationDate = semester.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error creating semester '{semesterName}'");
        throw;
    }
}

        public async Task<bool> DeleteSemesterAsync(int semesterId)
{
    try
    {
        var semester = await _context.Semesters.FindAsync(semesterId);
        if (semester == null)
        {
            _logger.LogWarning($"Semester with ID {semesterId} not found");
            return false;
        }

        var hasDependentEnrollments = await _context.Courseenrolls
            .AnyAsync(ce => ce.Semester == semesterId);

        if (hasDependentEnrollments)
        {
            _logger.LogWarning($"Cannot delete semester {semesterId} because it has dependent course enrollments");
            return false;
        }

        _context.Semesters.Remove(semester);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Semester {semesterId} deleted successfully");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error deleting semester {semesterId}");
        return false;
    }
}

        public async Task<IEnumerable<SemesterModel>> GetAllSemestersAsync()
{
    _logger.LogInformation("Retrieving all semesters");
    
    var semesters = await _context.Semesters
        .AsNoTracking()
        .OrderBy(s => s.Id)
        .ToListAsync();
    
    return semesters.Select(s => new SemesterModel
    {
        Id = s.Id,
        SemesterName = s.SemesterName,
        CreationDate = s.CreationDate,
        UpdationDate = s.UpdationDate
    });
}

        public async Task<SessionModel> CreateSessionAsync(string sessionName)
{
    if (string.IsNullOrWhiteSpace(sessionName))
    {
        throw new ArgumentException("Session name cannot be null or empty.", nameof(sessionName));
    }
    
    _logger.LogInformation("Creating new session: {SessionName}", sessionName);
    
    var session = new Session
    {
        SessionName = sessionName,
        CreationDate = DateTime.UtcNow
    };
    
    await _context.Sessions.AddAsync(session);
    await _context.SaveChangesAsync();
    
    return new SessionModel
    {
        Id = session.Id,
        SessionName = session.SessionName,
        CreationDate = session.CreationDate
    };
}

        public async Task<bool> DeleteSessionAsync(int sessionId)
{
    _logger.LogInformation("Attempting to delete session with ID: {SessionId}", sessionId);
    
    var session = await _context.Sessions.FindAsync(sessionId);
    if (session == null)
    {
        _logger.LogWarning("Session with ID {SessionId} not found", sessionId);
        return false;
    }
    
    var hasDependentEnrollments = await _context.Courseenrolls
        .AnyAsync(ce => ce.Session == sessionId);
    
    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete session {SessionId} - dependent course enrollments exist", sessionId);
        return false;
    }
    
    _context.Sessions.Remove(session);
    await _context.SaveChangesAsync();
    
    _logger.LogInformation("Successfully deleted session with ID: {SessionId}", sessionId);
    return true;
}

        public async Task<IEnumerable<SessionModel>> GetAllSessionsAsync()
{
    _logger.LogInformation("Retrieving all sessions");
    
    var sessions = await _context.Sessions
        .AsNoTracking()
        .OrderBy(s => s.Id)
        .ToListAsync();
    
    return sessions.Select(s => new SessionModel
    {
        Id = s.Id,
        SessionName = s.SessionName,
        CreationDate = s.CreationDate
    });
}

        public async Task<StudentModel> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode)
{
    if (string.IsNullOrWhiteSpace(studentName))
    {
        throw new ArgumentException("Student name cannot be null or empty.", nameof(studentName));
    }
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }
    if (string.IsNullOrWhiteSpace(password))
    {
        throw new ArgumentException("Password cannot be null or empty.", nameof(password));
    }
    if (string.IsNullOrWhiteSpace(pincode))
    {
        throw new ArgumentException("Pincode cannot be null or empty.", nameof(pincode));
    }
    
    _logger.LogInformation("Creating new student with registration number: {StudentRegno}", studentRegno);
    
    var existingStudent = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
    
    if (existingStudent != null)
    {
        throw new InvalidOperationException($"Student with registration number {studentRegno} already exists.");
    }
    
    var student = new Student
    {
        StudentName = studentName,
        StudentRegno = studentRegno,
        Password = password,
        Pincode = pincode,
        Creationdate = DateTime.UtcNow,
        Cgpa = 0.0m
    };
    
    await _context.Students.AddAsync(student);
    await _context.SaveChangesAsync();
    
    return new StudentModel
    {
        StudentRegno = student.StudentRegno,
        StudentName = student.StudentName,
        Password = student.Password,
        Pincode = student.Pincode,
        StudentPhoto = student.StudentPhoto,
        Session = student.Session,
        Department = student.Department,
        Semester = student.Semester,
        Cgpa = student.Cgpa,
        Creationdate = student.Creationdate,
        UpdationDate = student.UpdationDate
    };
}

        /// <summary>
/// Retrieves all user log entries from the database.
/// </summary>
/// <returns>A collection of all user log DTOs.</returns>
public async Task<IEnumerable<UserlogModel>> GetAllUserlogsAsync()
{
    try
    {
        var userlogs = await _context.Userlogs
            .AsNoTracking()
            .OrderByDescending(u => u.LoginTime)
            .ToListAsync();

        var userlogDtos = userlogs.Select(u => new UserlogModel
        {
            Id = u.Id,
            StudentRegno = u.StudentRegno,
            Userip = u.Userip,
            LoginTime = u.LoginTime,
            Logout = u.Logout,
            Status = u.Status
        }).ToList();

        return userlogDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all user logs");
        throw;
    }
}
    }
}
