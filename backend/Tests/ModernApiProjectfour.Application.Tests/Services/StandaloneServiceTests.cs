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
    public class StandaloneServiceTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<StandaloneService>> _mockLogger;
        private readonly StandaloneService _service;

        public StandaloneServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;
            _mockContext = new Mock<ApplicationDbContext>(options);
            _mockLogger = new Mock<ILogger<StandaloneService>>();
            _service = new StandaloneService(_mockContext.Object, _mockLogger.Object);
        }

        #region ValidateStudentPasswordAsync Tests

        [Fact]
        public async Task ValidateStudentPasswordAsync_WithValidCredentials_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            var students = new List<Student>
            {
                new Student { StudentRegno = studentRegno, Password = password }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateStudentPasswordAsync_WithInvalidPassword_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var correctPassword = "password123";
            var wrongPassword = "wrongpassword";
            var students = new List<Student>
            {
                new Student { StudentRegno = studentRegno, Password = correctPassword }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, wrongPassword);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task ValidateStudentPasswordAsync_WithNullOrEmptyInput_ReturnsFalse(string regno, string password)
        {
            // Act
            var result = await _service.ValidateStudentPasswordAsync(regno, password);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateStudentPasswordAsync_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, password);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateStudentPasswordAsync Tests

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var newPassword = "newpassword123";
            var student = new Student { StudentRegno = studentRegno, Password = "oldpassword" };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.True(result);
            Assert.Equal(newPassword, student.Password);
            Assert.NotNull(student.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNonExistentStudent_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "NONEXISTENT";
            var newPassword = "newpassword123";
            var students = new List<Student>().AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task UpdateStudentPasswordAsync_WithNullOrEmptyInput_ReturnsFalse(string regno, string password)
        {
            // Act
            var result = await _service.UpdateStudentPasswordAsync(regno, password);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var newPassword = "newpassword123";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsStudentEnrolledInCourseAsync Tests

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenEnrolled_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { StudentRegno = studentRegno, Course = courseId }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(studentRegno, courseId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenNotEnrolled_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(studentRegno, courseId);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task IsStudentEnrolledInCourseAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(regno, 1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(studentRegno, courseId);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetCourseEnrollmentCountAsync Tests

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_ReturnsCorrectCount()
        {
            // Arrange
            var courseId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = 2 }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(courseId);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_WithNoEnrollments_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_WhenExceptionOccurs_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region GetCourseAvailableSeatsAsync Tests

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_ReturnsCorrectAvailableSeats()
        {
            // Arrange
            var courseId = 1;
            var course = new Course { Id = courseId, NoofSeats = 10 };
            var courses = new List<Course> { course }.AsQueryable();
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId }
            }.AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(7, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenFullyBooked_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            var course = new Course { Id = courseId, NoofSeats = 3 };
            var courses = new List<Course> { course }.AsQueryable();
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId }
            }.AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenCourseNotFound_ReturnsMinusOne()
        {
            // Arrange
            var courseId = 999;
            var courses = new List<Course>().AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenExceptionOccurs_ReturnsMinusOne()
        {
            // Arrange
            var courseId = 1;
            _mockContext.Setup(c => c.Courses).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region GetCourseEnrollmentDetailsAsync Tests

        [Fact]
        public async Task GetCourseEnrollmentDetailsAsync_ReturnsEnrollmentDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { StudentRegno = studentRegno, Course = 1, Session = 1, Department = 1, Level = 1, Semester = 1 }
            }.AsQueryable();
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Mathematics" }
            }.AsQueryable();
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Computer Science" }
            }.AsQueryable();
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100 Level" }
            }.AsQueryable();
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First Semester" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(levels).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);

            // Act
            var result = await _service.GetCourseEnrollmentDetailsAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Single(resultList);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetCourseEnrollmentDetailsAsync_WithNullOrEmptyRegno_ThrowsArgumentException(string regno)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GetCourseEnrollmentDetailsAsync(regno));
        }

        #endregion

        #region CreateCourseEnrollmentAsync Tests

        [Fact]
        public async Task CreateCourseEnrollmentAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var pincode = "1234";
            var courseId = 1;
            var course = new Course { Id = courseId, NoofSeats = 10 };
            var courses = new List<Course> { course }.AsQueryable();
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.Courses.FindAsync(courseId)).ReturnsAsync(course);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _service.CreateCourseEnrollmentAsync(studentRegno, pincode, 1, 1, 1, courseId, 1);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task CreateCourseEnrollmentAsync_WhenAlreadyEnrolled_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var pincode = "1234";
            var courseId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { StudentRegno = studentRegno, Course = courseId }
            }.AsQueryable();

            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.CreateCourseEnrollmentAsync(studentRegno, pincode, 1, 1, 1, courseId, 1);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Fact]
        public async Task CreateCourseEnrollmentAsync_WhenCourseNotFound_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var pincode = "1234";
            var courseId = 999;
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.Courses.FindAsync(courseId)).ReturnsAsync((Course)null);

            // Act
            var result = await _service.CreateCourseEnrollmentAsync(studentRegno, pincode, 1, 1, 1, courseId, 1);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Fact]
        public async Task CreateCourseEnrollmentAsync_WhenCourseIsFull_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var pincode = "1234";
            var courseId = 1;
            var course = new Course { Id = courseId, NoofSeats = 2 };
            var courses = new List<Course> { course }.AsQueryable();
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId }
            }.AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.Courses.FindAsync(courseId)).ReturnsAsync(course);

            // Act
            var result = await _service.CreateCourseEnrollmentAsync(studentRegno, pincode, 1, 1, 1, courseId, 1);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Theory]
        [InlineData(null, "1234")]
        [InlineData("", "1234")]
        [InlineData("   ", "1234")]
        public async Task CreateCourseEnrollmentAsync_WithNullOrEmptyRegno_ThrowsArgumentException(string regno, string pincode)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _service.CreateCourseEnrollmentAsync(regno, pincode, 1, 1, 1, 1, 1));
        }

        [Theory]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task CreateCourseEnrollmentAsync_WithNullOrEmptyPincode_ThrowsArgumentException(string regno, string pincode)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _service.CreateCourseEnrollmentAsync(regno, pincode, 1, 1, 1, 1, 1));
        }

        #endregion

        #region GetStudentByRegnoAsync (StudentModel) Tests

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentDto_ReturnsStudent()
        {
            // Arrange
            var studentRegno = "REG001";
            var student = new Student
            {
                StudentRegno = studentRegno,
                StudentName = "John Doe",
                Password = "password",
                Cgpa = 3.5m
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByRegnoAsync_StudentDto_WithNullOrEmptyRegno_ReturnsNull(string regno)
        {
            // Act
            var result = await _service.GetStudentByRegnoAsync(regno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentDto_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var studentRegno = "NONEXISTENT";
            var students = new List<Student>().AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAllSessionsAsync Tests

        [Fact]
        public async Task GetAllSessionsAsync_ReturnsSessions()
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
            var result = await _service.GetAllSessionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllSessionsAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Arrange
            var sessions = new List<Session>().AsQueryable();

            var mockSet = CreateMockDbSet(sessions);
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllSessionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllDepartmentsAsync Tests

        [Fact]
        public async Task GetAllDepartmentsAsync_ReturnsDepartments()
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
            var result = await _service.GetAllDepartmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllDepartmentsAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Arrange
            var departments = new List<Department>().AsQueryable();

            var mockSet = CreateMockDbSet(departments);
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllDepartmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllLevelsForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllLevelsForEnrollmentAsync_ReturnsLevels()
        {
            // Arrange
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100 Level" },
                new Level { Id = 2, LevelName = "200 Level" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(levels);
            _mockContext.Setup(c => c.Levels).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllLevelsForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllLevelsForEnrollmentAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Arrange
            var levels = new List<Level>().AsQueryable();

            var mockSet = CreateMockDbSet(levels);
            _mockContext.Setup(c => c.Levels).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllLevelsForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllSemestersForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllSemestersForEnrollmentAsync_ReturnsSemesters()
        {
            // Arrange
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First Semester" },
                new Semester { Id = 2, SemesterName = "Second Semester" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(semesters);
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllSemestersForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllSemestersForEnrollmentAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Arrange
            var semesters = new List<Semester>().AsQueryable();

            var mockSet = CreateMockDbSet(semesters);
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllSemestersForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllCoursesForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllCoursesForEnrollmentAsync_ReturnsCourses()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseCode = "CS101", CourseName = "Introduction to CS" },
                new Course { Id = 2, CourseCode = "MATH101", CourseName = "Calculus I" }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllCoursesForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllCoursesForEnrollmentAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Arrange
            var courses = new List<Course>().AsQueryable();

            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllCoursesForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region AuthenticateStudentAsync Tests

        [Fact]
        public async Task AuthenticateStudentAsync_WithValidCredentials_ReturnsStudentModel()
        {
            // Arrange
            var regno = "REG001";
            var password = "password123";
            var student = new Student
            {
                StudentRegno = regno,
                Password = password,
                StudentName = "John Doe"
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.AuthenticateStudentAsync(regno, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(regno, result.StudentRegno);
        }

        [Fact]
        public async Task AuthenticateStudentAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var regno = "REG001";
            var password = "wrongpassword";
            var student = new Student
            {
                StudentRegno = regno,
                Password = "correctpassword"
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.AuthenticateStudentAsync(regno, password);

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task AuthenticateStudentAsync_WithNullOrEmptyInput_ReturnsNull(string regno, string password)
        {
            // Act
            var result = await _service.AuthenticateStudentAsync(regno, password);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region CreateUserLoginLogAsync Tests

        [Fact]
        public async Task CreateUserLoginLogAsync_WithValidData_ReturnsUserlogModel()
        {
            // Arrange
            var studentRegno = "REG001";
            var userIp = new byte[] { 192, 168, 1, 1 };
            var status = 1;
            var userlogs = new List<Userlog>().AsQueryable();

            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _service.CreateUserLoginLogAsync(studentRegno, userIp, status);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal(status, result.Status);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateUserLoginLogAsync_WithNullOrEmptyRegno_ThrowsArgumentException(string regno)
        {
            // Arrange
            var userIp = new byte[] { 192, 168, 1, 1 };
            var status = 1;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _service.CreateUserLoginLogAsync(regno, userIp, status));
        }

        #endregion

        #region UpdateUserlogLogoutAsync Tests

        [Fact]
        public async Task UpdateUserlogLogoutAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var logoutDate = DateTime.UtcNow;
            var userlog = new Userlog
            {
                StudentRegno = studentRegno,
                LoginTime = DateTime.UtcNow.AddHours(-1),
                Logout = null
            };
            var userlogs = new List<Userlog> { userlog }.AsQueryable();

            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _service.UpdateUserlogLogoutAsync(studentRegno, logoutDate);

            // Assert
            Assert.True(result);
            Assert.NotNull(userlog.Logout);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task UpdateUserlogLogoutAsync_WhenNoActiveLog_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var logoutDate = DateTime.UtcNow;
            var userlogs = new List<Userlog>().AsQueryable();

            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);

            // Act
            var result = await _service.UpdateUserlogLogoutAsync(studentRegno, logoutDate);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateUserlogLogoutAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.UpdateUserlogLogoutAsync(regno, DateTime.UtcNow);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateUserlogLogoutAsync_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var logoutDate = DateTime.UtcNow;
            _mockContext.Setup(c => c.Userlogs).Throws(new Exception("Database error"));

            // Act
            var result = await _service.UpdateUserlogLogoutAsync(studentRegno, logoutDate);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateStudentProfileAsync Tests

        [Fact]
        public async Task UpdateStudentProfileAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var studentName = "John Updated";
            var studentPhoto = "photo.jpg";
            var cgpa = 3.8m;
            var student = new Student
            {
                StudentRegno = studentRegno,
                StudentName = "John Doe",
                StudentPhoto = "old.jpg",
                Cgpa = 3.5m
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _service.UpdateStudentProfileAsync(studentRegno, studentName, studentPhoto, cgpa);

            // Assert
            Assert.True(result);
            Assert.Equal(studentName, student.StudentName);
            Assert.Equal(studentPhoto, student.StudentPhoto);
            Assert.Equal(cgpa, student.Cgpa);
            Assert.NotNull(student.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "NONEXISTENT";
            var students = new List<Student>().AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.UpdateStudentProfileAsync(studentRegno, "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateStudentProfileAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.UpdateStudentProfileAsync(regno, "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.UpdateStudentProfileAsync(studentRegno, "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetStudentByRegnoAsync (StudentModel) Tests

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentModel_ReturnsStudent()
        {
            // Arrange
            var studentRegno = "REG001";
            var student = new Student
            {
                StudentRegno = studentRegno,
                StudentName = "John Doe",
                Password = "password",
                Cgpa = 3.5m
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await ((IStandaloneService)_service).GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByRegnoAsync_StudentModel_WithNullOrEmptyRegno_ReturnsNull(string regno)
        {
            // Act
            var result = await ((IStandaloneService)_service).GetStudentByRegnoAsync(regno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentModel_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var studentRegno = "NONEXISTENT";
            var students = new List<Student>().AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await ((IStandaloneService)_service).GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentModel_WhenExceptionOccurs_ReturnsNull()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await ((IStandaloneService)_service).GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetStudentByPincodeAsync Tests

        [Fact]
        public async Task GetStudentByPincodeAsync_ReturnsStudent()
        {
            // Arrange
            var pincode = "1234";
            var student = new Student
            {
                StudentRegno = "REG001",
                Pincode = pincode,
                StudentName = "John Doe"
            };
            var students = new List<Student> { student }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pincode, result.Pincode);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByPincodeAsync_WithNullOrEmptyPincode_ReturnsNull(string pincode)
        {
            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByPincodeAsync_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var pincode = "9999";
            var students = new List<Student>().AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByPincodeAsync_WhenExceptionOccurs_ReturnsNull()
        {
            // Arrange
            var pincode = "1234";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetPrintableCourseEnrollmentDetailsAsync Tests

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_ReturnsEnrollmentDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { StudentRegno = studentRegno, Course = 1, Session = 1, Department = 1, Level = 1, Semester = 1 }
            }.AsQueryable();
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Mathematics", CourseCode = "MATH101", CourseUnit = 3 }
            }.AsQueryable();
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Computer Science" }
            }.AsQueryable();
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100 Level" }
            }.AsQueryable();
            var students = new List<Student>
            {
                new Student { StudentRegno = studentRegno, StudentName = "John Doe", StudentPhoto = "photo.jpg", Cgpa = 3.5m }
            }.AsQueryable();
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First Semester" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(levels).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WithNullOrEmptyRegno_ReturnsNull(string regno)
        {
            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(regno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WhenNoEnrollments_ReturnsNull()
        {
            // Arrange
            var studentRegno = "REG001";
            var enrollments = new List<Courseenroll>().AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(new List<Course>().AsQueryable()).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(new List<Session>().AsQueryable()).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(new List<Department>().AsQueryable()).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(new List<Level>().AsQueryable()).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(new List<Student>().AsQueryable()).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(new List<Semester>().AsQueryable()).Object);

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WhenExceptionOccurs_ReturnsNull()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);

            // Assert
            Assert.Null(result);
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

    #region Test Helpers for Async Enumerable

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

        public TResult ExecuteAsync<TResult>(System.Linq.Expressions.Expression expression, CancellationToken cancellationToken = default)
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
        public TestAsyncEnumerable(IEnumerable<T> enumerable)
            : base(enumerable)
        { }

        public TestAsyncEnumerable(System.Linq.Expressions.Expression expression)
            : base(expression)
        { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider
        {
            get { return new TestAsyncQueryProvider<T>(this); }
        }
    }

    internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current
        {
            get { return _inner.Current; }
        }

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
