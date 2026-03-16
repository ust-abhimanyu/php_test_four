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
    public class StandaloneService : IStandaloneService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StandaloneService> _logger;

        public StandaloneService(ApplicationDbContext context, ILogger<StandaloneService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
/// Validates if the provided password matches the student's current password.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="password">The password to validate.</param>
/// <returns>True if password matches; otherwise, false.</returns>
public async Task<bool> ValidateStudentPasswordAsync(string studentRegno, string password)
{
    if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(password))
    {
        return false;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno && s.Password == password);

        return student != null;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error validating student password for registration number {StudentRegno}", studentRegno);
        return false;
    }
}

        /// <summary>
/// Updates the student's password.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="newPassword">The new password to set.</param>
/// <returns>True if password was updated successfully; otherwise, false.</returns>
public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(newPassword))
    {
        return false;
    }

    try
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

        if (student == null)
        {
            _logger.LogWarning("Student with registration number {StudentRegno} not found for password update", studentRegno);
            return false;
        }

        student.Password = newPassword;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Password updated successfully for student {StudentRegno}", studentRegno);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating password for student {StudentRegno}", studentRegno);
        return false;
    }
}

        /// <summary>
/// Checks if a student is already enrolled in a specific course.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="courseId">The course identifier.</param>
/// <returns>True if the student is enrolled in the course; otherwise, false.</returns>
public async Task<bool> IsStudentEnrolledInCourseAsync(string studentRegno, int courseId)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return false;
    }

    try
    {
        return await _context.Courseenrolls
            .AsNoTracking()
            .AnyAsync(ce => ce.StudentRegno == studentRegno && ce.Course == courseId);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error checking enrollment for student {StudentRegno} in course {CourseId}", studentRegno, courseId);
        return false;
    }
}

        /// <summary>
/// Gets the total number of students enrolled in a specific course.
/// </summary>
/// <param name="courseId">The course identifier.</param>
/// <returns>The count of enrolled students.</returns>
public async Task<int> GetCourseEnrollmentCountAsync(int courseId)
{
    try
    {
        return await _context.Courseenrolls
            .AsNoTracking()
            .CountAsync(ce => ce.Course == courseId);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting enrollment count for course {CourseId}", courseId);
        return 0;
    }
}

        /// <summary>
/// Gets the number of available seats for a specific course.
/// </summary>
/// <param name="courseId">The course identifier.</param>
/// <returns>The number of available seats, or -1 if course not found or error occurred.</returns>
public async Task<int> GetCourseAvailableSeatsAsync(int courseId)
{
    try
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
        {
            _logger.LogWarning("Course with ID {CourseId} not found", courseId);
            return -1;
        }

        var enrollmentCount = await GetCourseEnrollmentCountAsync(courseId);
        var availableSeats = course.NoofSeats - enrollmentCount;

        return availableSeats > 0 ? availableSeats : 0;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error calculating available seats for course {CourseId}", courseId);
        return -1;
    }
}

        public async Task<IEnumerable<object>> GetCourseEnrollmentDetailsAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    var enrollmentDetails = await _context.Courseenrolls
        .Where(ce => ce.StudentRegno == studentRegno)
        .Join(_context.Courses,
            ce => ce.Course,
            c => c.Id,
            (ce, c) => new { ce, c })
        .Join(_context.Sessions,
            combined => combined.ce.Session,
            s => s.Id,
            (combined, s) => new { combined.ce, combined.c, s })
        .Join(_context.Departments,
            combined => combined.ce.Department,
            d => d.Id,
            (combined, d) => new { combined.ce, combined.c, combined.s, d })
        .Join(_context.Levels,
            combined => combined.ce.Level,
            l => l.Id,
            (combined, l) => new { combined.ce, combined.c, combined.s, combined.d, l })
        .Join(_context.Semesters,
            combined => combined.ce.Semester,
            sem => sem.Id,
            (combined, sem) => new
            {
                cid = combined.ce.Course,
                courname = combined.c.CourseName,
                session = combined.s.SessionName,
                dept = combined.d.DepartmentName,
                level = combined.l.LevelName,
                edate = combined.ce.EnrollDate,
                sem = sem.SemesterName
            })
        .ToListAsync();

    return enrollmentDetails;
}

        public async Task<bool> CreateCourseEnrollmentAsync(string studentRegno, string pincode, int session, int department, int level, int course, int semester)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    if (string.IsNullOrWhiteSpace(pincode))
    {
        throw new ArgumentException("Pincode cannot be null or empty.", nameof(pincode));
    }

    // Check if student is already enrolled in this course
    var existingEnrollment = await _context.Courseenrolls
        .AnyAsync(ce => ce.StudentRegno == studentRegno && ce.Course == course);

    if (existingEnrollment)
    {
        _logger.LogWarning("Student {StudentRegno} is already enrolled in course {CourseId}", studentRegno, course);
        return false;
    }

    // Check course seat availability
    var courseEntity = await _context.Courses.FindAsync(course);
    if (courseEntity == null)
    {
        _logger.LogWarning("Course {CourseId} not found", course);
        return false;
    }

    var enrollmentCount = await _context.Courseenrolls.CountAsync(ce => ce.Course == course);
    if (enrollmentCount >= courseEntity.NoofSeats)
    {
        _logger.LogWarning("Course {CourseId} has reached maximum capacity", course);
        return false;
    }

    var enrollment = new Courseenroll
    {
        StudentRegno = studentRegno,
        Pincode = pincode,
        Session = session,
        Department = department,
        Level = level,
        Course = course,
        Semester = semester,
        EnrollDate = DateTime.UtcNow
    };

    await _context.Courseenrolls.AddAsync(enrollment);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Student {StudentRegno} successfully enrolled in course {CourseId}", studentRegno, course);
    return true;
}

        public async Task<StudentModel?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return null;
    }

    var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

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

        public async Task<IEnumerable<SessionModel>> GetAllSessionsAsync()
{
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

        public async Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync()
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

        public async Task<IEnumerable<LevelModel>> GetAllLevelsForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all levels for enrollment");
    
    var levels = await _context.Levels
        .AsNoTracking()
        .OrderBy(l => l.Id)
        .ToListAsync();
    
    return levels.Select(l => new LevelModel
    {
        Id = l.Id,
        LevelName = l.LevelName,
        CreationDate = l.CreationDate
    });
}

        public async Task<IEnumerable<SemesterModel>> GetAllSemestersForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all semesters for enrollment");
    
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

        public async Task<IEnumerable<CourseModel>> GetAllCoursesForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all courses for enrollment");
    
    var courses = await _context.Courses
        .AsNoTracking()
        .OrderBy(c => c.CourseCode)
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

        public async Task<StudentModel?> AuthenticateStudentAsync(string regno, string password)
{
    if (string.IsNullOrWhiteSpace(regno) || string.IsNullOrWhiteSpace(password))
    {
        _logger.LogWarning("Authentication attempt with empty credentials");
        return null;
    }
    
    _logger.LogInformation("Authenticating student with regno: {Regno}", regno);
    
    var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == regno && s.Password == password);
    
    if (student == null)
    {
        _logger.LogWarning("Authentication failed for regno: {Regno}", regno);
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

        public async Task<UserlogModel> CreateUserLoginLogAsync(string studentRegno, byte[] userIp, int status)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty", nameof(studentRegno));
    }
    
    _logger.LogInformation("Creating user login log for student: {StudentRegno}", studentRegno);
    
    var userlog = new Userlog
    {
        StudentRegno = studentRegno,
        Userip = userIp,
        LoginTime = DateTime.UtcNow,
        Status = status,
        Logout = null
    };
    
    await _context.Userlogs.AddAsync(userlog);
    await _context.SaveChangesAsync();
    
    return new UserlogModel
    {
        Id = userlog.Id,
        StudentRegno = userlog.StudentRegno,
        Userip = userlog.Userip,
        LoginTime = userlog.LoginTime,
        Logout = userlog.Logout,
        Status = userlog.Status
    };
}

        public async Task<bool> UpdateUserlogLogoutAsync(string studentRegno, DateTime logoutDate)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateUserlogLogoutAsync called with null or empty studentRegno");
        return false;
    }

    try
    {
        var userlog = await _context.Userlogs
            .Where(u => u.StudentRegno == studentRegno && string.IsNullOrEmpty(u.Logout))
            .OrderByDescending(u => u.LoginTime)
            .FirstOrDefaultAsync();

        if (userlog == null)
        {
            _logger.LogWarning($"No active userlog found for student {studentRegno}");
            return false;
        }

        userlog.Logout = logoutDate.ToString("yyyy-MM-dd HH:mm:ss");
        _context.Userlogs.Update(userlog);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Updated logout time for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating userlog logout for student {studentRegno}");
        return false;
    }
}

        public async Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string studentPhoto, decimal cgpa)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateStudentProfileAsync called with null or empty studentRegno");
        return false;
    }

    try
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

        if (student == null)
        {
            _logger.LogWarning($"Student with regno {studentRegno} not found");
            return false;
        }

        student.StudentName = studentName;
        student.StudentPhoto = studentPhoto;
        student.Cgpa = cgpa;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Updated profile for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating student profile for {studentRegno}");
        return false;
    }
}

        public async Task<StudentModel?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetStudentByRegnoAsync called with null or empty studentRegno");
        return null;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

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
        _logger.LogError(ex, $"Error retrieving student by regno {studentRegno}");
        return null;
    }
}

        public async Task<StudentModel?> GetStudentByPincodeAsync(string pincode)
{
    if (string.IsNullOrWhiteSpace(pincode))
    {
        _logger.LogWarning("GetStudentByPincodeAsync called with null or empty pincode");
        return null;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Pincode == pincode);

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
        _logger.LogError(ex, $"Error retrieving student by pincode {pincode}");
        return null;
    }
}

        public async Task<object?> GetPrintableCourseEnrollmentDetailsAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetPrintableCourseEnrollmentDetailsAsync called with null or empty studentRegno");
        return null;
    }

    try
    {
        var enrollmentDetails = await (from ce in _context.Courseenrolls
                                       join c in _context.Courses on ce.Course equals c.Id
                                       join sess in _context.Sessions on ce.Session equals sess.Id
                                       join dept in _context.Departments on ce.Department equals dept.Id
                                       join lvl in _context.Levels on ce.Level equals lvl.Id
                                       join s in _context.Students on ce.StudentRegno equals s.StudentRegno
                                       join sem in _context.Semesters on ce.Semester equals sem.Id
                                       where ce.StudentRegno == studentRegno
                                       select new
                                       {
                                           CourseName = c.CourseName,
                                           CourseCode = c.CourseCode,
                                           CourseUnit = c.CourseUnit,
                                           Session = sess.SessionName,
                                           Department = dept.DepartmentName,
                                           Level = lvl.LevelName,
                                           EnrollDate = ce.EnrollDate,
                                           Semester = sem.SemesterName,
                                           StudentName = s.StudentName,
                                           StudentPhoto = s.StudentPhoto,
                                           Cgpa = s.Cgpa,
                                           StudentRegDate = s.Creationdate
                                       }).ToListAsync();

        if (enrollmentDetails == null || !enrollmentDetails.Any())
        {
            _logger.LogWarning($"No enrollment details found for student {studentRegno}");
            return null;
        }

        return enrollmentDetails;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error retrieving printable enrollment details for student {studentRegno}");
        return null;
    }
}
    }
}
