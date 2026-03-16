using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using ModernApiProjectfour.Application.Models;
using ModernApiProjectfour.Application.Services;
using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Infrastructure.Data;

namespace ModernApiProjectfour.Application.Tests.Services
{
    public class AdminServiceTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<AdminService>> _mockLogger;
        private readonly AdminService _adminService;

        public AdminServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;
            _mockContext = new Mock<ApplicationDbContext>(options);
            _mockLogger = new Mock<ILogger<AdminService>>();
            _adminService = new AdminService(_mockContext.Object, _mockLogger.Object);
        }

        #region ValidateAdminPasswordAsync Tests

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithEmptyPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithWhitespacePassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync("   ");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithValidPassword_AdminExists_ReturnsTrue()
        {
            // Arrange
            var password = "validPassword123";
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = password }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithInvalidPassword_AdminNotExists_ReturnsFalse()
        {
            // Arrange
            var password = "wrongPassword";
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "correctPassword" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(password);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateAdminPasswordAsync Tests

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(1, null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithEmptyPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(1, string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithWhitespacePassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(1, "   ");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_AdminNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Admins.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Admin)null);

            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(999, "newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_ValidInput_UpdatesPasswordAndReturnsTrue()
        {
            // Arrange
            var adminId = 1;
            var newPassword = "newSecurePassword";
            var admin = new Admin { Id = adminId, Username = "admin", Password = "oldPassword" };

            _mockContext.Setup(c => c.Admins.FindAsync(adminId))
                .ReturnsAsync(admin);
            _mockContext.Setup(c => c.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(adminId, newPassword);

            // Assert
            Assert.True(result);
            Assert.Equal(newPassword, admin.Password);
            Assert.NotNull(admin.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region CheckStudentRegnoExistsAsync Tests

        [Fact]
        public async Task CheckStudentRegnoExistsAsync_WithNullRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.CheckStudentRegnoExistsAsync(null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CheckStudentRegnoExistsAsync_WithEmptyRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.CheckStudentRegnoExistsAsync(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CheckStudentRegnoExistsAsync_StudentExists_ReturnsTrue()
        {
            // Arrange
            var regno = "STU001";
            var students = new List<Student>
            {
                new Student { StudentRegno = regno, StudentName = "John Doe" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.CheckStudentRegnoExistsAsync(regno);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CheckStudentRegnoExistsAsync_StudentNotExists_ReturnsFalse()
        {
            // Arrange
            var regno = "STU999";
            var students = new List<Student>
            {
                new Student { StudentRegno = "STU001", StudentName = "John Doe" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.CheckStudentRegnoExistsAsync(regno);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region CreateCourseAsync Tests

        [Fact]
        public async Task CreateCourseAsync_WithNullCourseCode_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync(null, "Course Name", "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_WithEmptyCourseCode_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync(string.Empty, "Course Name", "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_WithNullCourseName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync("CS101", null, "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_WithEmptyCourseName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync("CS101", string.Empty, "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_ValidInput_CreatesCourseAndReturnsModel()
        {
            // Arrange
            var courseCode = "CS101";
            var courseName = "Introduction to Programming";
            var courseUnit = "3";
            var seatLimit = 30;

            var mockSet = new Mock<DbSet<Course>>();
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateCourseAsync(courseCode, courseName, courseUnit, seatLimit);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(courseCode, result.CourseCode);
            Assert.Equal(courseName, result.CourseName);
            Assert.Equal(courseUnit, result.CourseUnit);
            Assert.Equal(seatLimit, result.NoofSeats);
            Assert.NotEqual(default(DateTime), result.CreationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteCourseWithDependencyCheckAsync Tests

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_CourseNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Courses.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Course)null);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_HasDependentEnrollments_ReturnsFalse()
        {
            // Arrange
            var courseId = 1;
            var course = new Course { Id = courseId, CourseCode = "CS101", CourseName = "Test Course" };
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Course = courseId, StudentRegno = "STU001" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courses.FindAsync(courseId))
                .ReturnsAsync(course);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(courseId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_NoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var courseId = 1;
            var course = new Course { Id = courseId, CourseCode = "CS101", CourseName = "Test Course" };
            var enrollments = new List<Courseenroll>().AsQueryable();

            _mockContext.Setup(c => c.Courses.FindAsync(courseId))
                .ReturnsAsync(course);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(courseId);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllCoursesAsync Tests

        [Fact]
        public async Task GetAllCoursesAsync_ReturnsAllCourses()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseCode = "CS101", CourseName = "Programming", CourseUnit = "3", NoofSeats = 30 },
                new Course { Id = 2, CourseCode = "CS102", CourseName = "Data Structures", CourseUnit = "4", NoofSeats = 25 }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllCoursesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllCoursesAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            // Arrange
            var courses = new List<Course>().AsQueryable();
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllCoursesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region CreateDepartmentAsync Tests

        [Fact]
        public async Task CreateDepartmentAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateDepartmentAsync(null));
        }

        [Fact]
        public async Task CreateDepartmentAsync_WithEmptyName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateDepartmentAsync(string.Empty));
        }

        [Fact]
        public async Task CreateDepartmentAsync_WithWhitespaceName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateDepartmentAsync("   "));
        }

        [Fact]
        public async Task CreateDepartmentAsync_ValidInput_CreatesDepartmentAndReturnsModel()
        {
            // Arrange
            var departmentName = "Computer Science";
            var mockSet = new Mock<DbSet<Department>>();
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateDepartmentAsync(departmentName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(departmentName, result.DepartmentName);
            Assert.NotEqual(default(DateTime), result.CreationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteDepartmentAsync Tests

        [Fact]
        public async Task DeleteDepartmentAsync_DepartmentNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Departments.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Department)null);
            var enrollments = new List<Courseenroll>().AsQueryable();
            var students = new List<Student>().AsQueryable();
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_HasDependentEnrollments_ReturnsFalse()
        {
            // Arrange
            var departmentId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Department = departmentId }
            }.AsQueryable();
            var students = new List<Student>().AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(departmentId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_HasDependentStudents_ReturnsFalse()
        {
            // Arrange
            var departmentId = 1;
            var enrollments = new List<Courseenroll>().AsQueryable();
            var students = new List<Student>
            {
                new Student { StudentRegno = "STU001", Department = "1" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(departmentId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_NoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var departmentId = 1;
            var department = new Department { Id = departmentId, DepartmentName = "CS" };
            var enrollments = new List<Courseenroll>().AsQueryable();
            var students = new List<Student>().AsQueryable();

            _mockContext.Setup(c => c.Departments.FindAsync(departmentId))
                .ReturnsAsync(department);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(departmentId);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllDepartmentsAsync Tests

        [Fact]
        public async Task GetAllDepartmentsAsync_ReturnsAllDepartments()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Computer Science" },
                new Department { Id = 2, DepartmentName = "Mathematics" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(departments);
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllDepartmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region UpdateCourseAsync Tests

        [Fact]
        public async Task UpdateCourseAsync_WithNullCourseCode_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.UpdateCourseAsync(1, null, "Course Name", "3", 30));
        }

        [Fact]
        public async Task UpdateCourseAsync_WithNullCourseName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.UpdateCourseAsync(1, "CS101", null, "3", 30));
        }

        [Fact]
        public async Task UpdateCourseAsync_WithNullCourseUnit_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.UpdateCourseAsync(1, "CS101", "Course Name", null, 30));
        }

        [Fact]
        public async Task UpdateCourseAsync_WithNegativeSeatLimit_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.UpdateCourseAsync(1, "CS101", "Course Name", "3", -1));
        }

        [Fact]
        public async Task UpdateCourseAsync_CourseNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            _mockContext.Setup(c => c.Courses.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Course)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _adminService.UpdateCourseAsync(999, "CS101", "Course Name", "3", 30));
        }

        [Fact]
        public async Task UpdateCourseAsync_ValidInput_UpdatesCourseAndReturnsModel()
        {
            // Arrange
            var courseId = 1;
            var course = new Course { Id = courseId, CourseCode = "OLD", CourseName = "Old Name" };
            var newCode = "CS101";
            var newName = "New Course Name";
            var newUnit = "4";
            var newSeats = 40;

            _mockContext.Setup(c => c.Courses.FindAsync(courseId))
                .ReturnsAsync(course);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateCourseAsync(courseId, newCode, newName, newUnit, newSeats);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(newCode, result.CourseCode);
            Assert.Equal(newName, result.CourseName);
            Assert.Equal(newUnit, result.CourseUnit);
            Assert.Equal(newSeats, result.NoofSeats);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetCourseByIdAsync Tests

        [Fact]
        public async Task GetCourseByIdAsync_CourseNotFound_ReturnsNull()
        {
            // Arrange
            var courses = new List<Course>().AsQueryable();
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetCourseByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetCourseByIdAsync_CourseExists_ReturnsModel()
        {
            // Arrange
            var courseId = 1;
            var courses = new List<Course>
            {
                new Course { Id = courseId, CourseCode = "CS101", CourseName = "Programming" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetCourseByIdAsync(courseId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(courseId, result.Id);
            Assert.Equal("CS101", result.CourseCode);
        }

        #endregion

        #region UpdateStudentProfileAsync Tests

        [Fact]
        public async Task UpdateStudentProfileAsync_StudentNotFound_ReturnsFalse()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.UpdateStudentProfileAsync("STU999", "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_ValidInput_UpdatesStudentAndReturnsTrue()
        {
            // Arrange
            var regno = "STU001";
            var student = new Student { StudentRegno = regno, StudentName = "Old Name" };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateStudentProfileAsync(regno, "New Name", "new.jpg", 3.8m);

            // Assert
            Assert.True(result);
            Assert.Equal("New Name", student.StudentName);
            Assert.Equal("new.jpg", student.StudentPhoto);
            Assert.Equal(3.8m, student.Cgpa);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetStudentByRegnoAsync Tests

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentNotFound_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetStudentByRegnoAsync("STU999");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentExists_ReturnsModel()
        {
            // Arrange
            var regno = "STU001";
            var students = new List<Student>
            {
                new Student { StudentRegno = regno, StudentName = "John Doe" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetStudentByRegnoAsync(regno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(regno, result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        #endregion

        #region GetEnrollmentHistoryAsync Tests

        [Fact]
        public async Task GetEnrollmentHistoryAsync_ReturnsEnrollmentHistory()
        {
            // Arrange
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Course = 1, Session = 1, Department = 1, Semester = 1, StudentRegno = "STU001" }
            }.AsQueryable();
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Programming" }
            }.AsQueryable();
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "CS" }
            }.AsQueryable();
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First" }
            }.AsQueryable();
            var students = new List<Student>
            {
                new Student { StudentRegno = "STU001", StudentName = "John Doe" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);

            // Act
            var result = await _adminService.GetEnrollmentHistoryAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            var enrollment = result.First();
            Assert.Equal("Programming", enrollment.CourseName);
            Assert.Equal("John Doe", enrollment.StudentName);
        }

        #endregion

        #region AuthenticateAdminAsync Tests

        [Fact]
        public async Task AuthenticateAdminAsync_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "password" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.AuthenticateAdminAsync("admin", "wrongpassword");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAdminAsync_ValidCredentials_ReturnsAdminModel()
        {
            // Arrange
            var username = "admin";
            var password = "password";
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = username, Password = password }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.AuthenticateAdminAsync(username, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(username, result.Username);
        }

        #endregion

        #region AdminLogoutAsync Tests

        [Fact]
        public async Task AdminLogoutAsync_ReturnsTrue()
        {
            // Act
            var result = await _adminService.AdminLogoutAsync();

            // Assert
            Assert.True(result);
        }

        #endregion

        #region UpdateStudentPasswordAsync Tests

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNullRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateStudentPasswordAsync(null, "newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateStudentPasswordAsync("STU001", null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_StudentNotFound_ReturnsFalse()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.UpdateStudentPasswordAsync("STU999", "newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_ValidInput_UpdatesPasswordAndReturnsTrue()
        {
            // Arrange
            var regno = "STU001";
            var student = new Student { StudentRegno = regno, Password = "oldPassword" };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateStudentPasswordAsync(regno, "newPassword");

            // Assert
            Assert.True(result);
            Assert.Equal("newPassword", student.Password);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllStudentsAsync Tests

        [Fact]
        public async Task GetAllStudentsAsync_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { StudentRegno = "STU001", StudentName = "John Doe" },
                new Student { StudentRegno = "STU002", StudentName = "Jane Smith" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllStudentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateSemesterAsync Tests

        [Fact]
        public async Task CreateSemesterAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSemesterAsync(null));
        }

        [Fact]
        public async Task CreateSemesterAsync_WithEmptyName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSemesterAsync(string.Empty));
        }

        [Fact]
        public async Task CreateSemesterAsync_ValidInput_CreatesSemesterAndReturnsModel()
        {
            // Arrange
            var semesterName = "First Semester";
            var mockSet = new Mock<DbSet<Semester>>();
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateSemesterAsync(semesterName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(semesterName, result.SemesterName);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteSemesterAsync Tests

        [Fact]
        public async Task DeleteSemesterAsync_SemesterNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Semesters.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Semester)null);

            // Act
            var result = await _adminService.DeleteSemesterAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSemesterAsync_HasDependentEnrollments_ReturnsFalse()
        {
            // Arrange
            var semesterId = 1;
            var semester = new Semester { Id = semesterId, SemesterName = "First" };
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Semester = semesterId }
            }.AsQueryable();

            _mockContext.Setup(c => c.Semesters.FindAsync(semesterId))
                .ReturnsAsync(semester);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);

            // Act
            var result = await _adminService.DeleteSemesterAsync(semesterId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSemesterAsync_NoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var semesterId = 1;
            var semester = new Semester { Id = semesterId, SemesterName = "First" };
            var enrollments = new List<Courseenroll>().AsQueryable();

            _mockContext.Setup(c => c.Semesters.FindAsync(semesterId))
                .ReturnsAsync(semester);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteSemesterAsync(semesterId);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllSemestersAsync Tests

        [Fact]
        public async Task GetAllSemestersAsync_ReturnsAllSemesters()
        {
            // Arrange
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First" },
                new Semester { Id = 2, SemesterName = "Second" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(semesters);
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllSemestersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateSessionAsync Tests

        [Fact]
        public async Task CreateSessionAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSessionAsync(null));
        }

        [Fact]
        public async Task CreateSessionAsync_WithEmptyName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSessionAsync(string.Empty));
        }

        [Fact]
        public async Task CreateSessionAsync_ValidInput_CreatesSessionAndReturnsModel()
        {
            // Arrange
            var sessionName = "2023/2024";
            var mockSet = new Mock<DbSet<Session>>();
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateSessionAsync(sessionName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(sessionName, result.SessionName);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteSessionAsync Tests

        [Fact]
        public async Task DeleteSessionAsync_SessionNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Sessions.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Session)null);

            // Act
            var result = await _adminService.DeleteSessionAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSessionAsync_HasDependentEnrollments_ReturnsFalse()
        {
            // Arrange
            var sessionId = 1;
            var session = new Session { Id = sessionId, SessionName = "2023/2024" };
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Session = sessionId }
            }.AsQueryable();

            _mockContext.Setup(c => c.Sessions.FindAsync(sessionId))
                .ReturnsAsync(session);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);

            // Act
            var result = await _adminService.DeleteSessionAsync(sessionId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSessionAsync_NoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var sessionId = 1;
            var session = new Session { Id = sessionId, SessionName = "2023/2024" };
            var enrollments = new List<Courseenroll>().AsQueryable();

            _mockContext.Setup(c => c.Sessions.FindAsync(sessionId))
                .ReturnsAsync(session);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteSessionAsync(sessionId);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllSessionsAsync Tests

        [Fact]
        public async Task GetAllSessionsAsync_ReturnsAllSessions()
        {
            // Arrange
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" },
                new Session { Id = 2, SessionName = "2024/2025" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(sessions);
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllSessionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateStudentAsync Tests

        [Fact]
        public async Task CreateStudentAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync(null, "STU001", "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync("John Doe", null, "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WithNullPassword_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync("John Doe", "STU001", null, "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WithNullPincode_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync("John Doe", "STU001", "password", null));
        }

        [Fact]
        public async Task CreateStudentAsync_StudentAlreadyExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var regno = "STU001";
            var students = new List<Student>
            {
                new Student { StudentRegno = regno, StudentName = "Existing Student" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _adminService.CreateStudentAsync("John Doe", regno, "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_ValidInput_CreatesStudentAndReturnsModel()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateStudentAsync("John Doe", "STU001", "password", "1234");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John Doe", result.StudentName);
            Assert.Equal("STU001", result.StudentRegno);
            Assert.Equal("password", result.Password);
            Assert.Equal("1234", result.Pincode);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllUserlogsAsync Tests

        [Fact]
        public async Task GetAllUserlogsAsync_ReturnsAllUserlogs()
        {
            // Arrange
            var userlogs = new List<Userlog>
            {
                new Userlog { Id = 1, StudentRegno = "STU001", LoginTime = DateTime.UtcNow },
                new Userlog { Id = 2, StudentRegno = "STU002", LoginTime = DateTime.UtcNow.AddHours(-1) }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllUserlogsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region GetPrintableCourseEnrollmentDetailsAsync Tests

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_ReturnsEnrollmentDetails()
        {
            // Arrange
            var courseId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Course = courseId, Session = 1, Department = 1, Level = 1, Semester = 1, StudentRegno = "STU001" }
            }.AsQueryable();
            var courses = new List<Course>
            {
                new Course { Id = courseId, CourseName = "Programming", CourseCode = "CS101", CourseUnit = "3" }
            }.AsQueryable();
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "CS" }
            }.AsQueryable();
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100" }
            }.AsQueryable();
            var students = new List<Student>
            {
                new Student { StudentRegno = "STU001", StudentName = "John Doe", Cgpa = 3.5m }
            }.AsQueryable();
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(levels).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);

            // Act
            var result = await _adminService.GetPrintableCourseEnrollmentDetailsAsync(courseId);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            var detail = result.First();
            Assert.Equal("Programming", detail.CourseName);
            Assert.Equal("John Doe", detail.StudentName);
        }

        #endregion

        #region Helper Methods

        private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IAsyncEnumerable<T>>()
                .Setup(m => m.GetAsyncEnumerator(default))
                .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
            mockSet.As<IQueryable<T>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<T>(data.Provider));
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            return mockSet;
        }

        #endregion
    }

    #region Test Helpers for Async Enumeration

    internal class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        internal TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(System.Linq.Expressions.Expression expression)
        {
            return new TestAsyncEnumerable<TEntity>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(System.Linq.Expressions.Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object Execute(System.Linq.Expressions.Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(System.Linq.Expressions.Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(System.Linq.Expressions.Expression expression, System.Threading.CancellationToken cancellationToken = default)
        {
            var resultType = typeof(TResult).GetGenericArguments()[0];
            var executionResult = typeof(IQueryProvider)
                .GetMethod(
                    name: nameof(IQueryProvider.Execute),
                    genericParameterCount: 1,
                    types: new[] { typeof(System.Linq.Expressions.Expression) })
                .MakeGenericMethod(resultType)
                .Invoke(this, new[] { expression });

            return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
                .MakeGenericMethod(resultType)
                .Invoke(null, new[] { executionResult });
        }
    }

    internal class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(System.Linq.Expressions.Expression expression)
            : base(expression)
        { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current => _inner.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_inner.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return new ValueTask();
        }
    }

    #endregion
}
