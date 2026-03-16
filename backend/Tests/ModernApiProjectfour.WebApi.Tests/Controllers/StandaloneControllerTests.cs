using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ModernApiProjectfour.Application.Interfaces;
using ModernApiProjectfour.Application.Models;
using ModernApiProjectfour.WebApi.Controllers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ModernApiProjectfour.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockStandaloneService;
        private readonly Mock<ILogger<StandaloneController>> _mockLogger;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockStandaloneService = new Mock<IStandaloneService>();
            _mockLogger = new Mock<ILogger<StandaloneController>>();
            _controller = new StandaloneController(_mockStandaloneService.Object, _mockLogger.Object);
        }

        #region ValidateStudentPassword Tests

        [Fact]
        public async Task ValidateStudentPassword_WithValidCredentials_ReturnsOkWithTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(studentRegno, password))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.ValidateStudentPassword(studentRegno, password);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var isValidProperty = value.GetType().GetProperty("isValid");
            Assert.NotNull(isValidProperty);
            Assert.True((bool)isValidProperty.GetValue(value));
        }

        [Fact]
        public async Task ValidateStudentPassword_WithInvalidCredentials_ReturnsOkWithFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "wrongpassword";
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(studentRegno, password))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.ValidateStudentPassword(studentRegno, password);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var isValidProperty = value.GetType().GetProperty("isValid");
            Assert.NotNull(isValidProperty);
            Assert.False((bool)isValidProperty.GetValue(value));
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task ValidateStudentPassword_WithInvalidInput_ReturnsBadRequest(string studentRegno, string password)
        {
            // Act
            var result = await _controller.ValidateStudentPassword(studentRegno, password);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task ValidateStudentPassword_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(studentRegno, password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.ValidateStudentPassword(studentRegno, password);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while validating the password.", statusCodeResult.Value);
        }

        #endregion

        #region UpdateStudentPassword Tests

        [Fact]
        public async Task UpdateStudentPassword_WithValidData_ReturnsOk()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                Password = "newpassword123"
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateStudentPassword(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(messageProperty);
            Assert.Equal("Password updated successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task UpdateStudentPassword_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG999",
                Password = "newpassword123"
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.UpdateStudentPassword(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found or password update failed.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task UpdateStudentPassword_WithInvalidInput_ReturnsBadRequest(string studentRegno, string password)
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = studentRegno,
                Password = password
            };

            // Act
            var result = await _controller.UpdateStudentPassword(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and new password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task UpdateStudentPassword_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                Password = "newpassword123"
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.UpdateStudentPassword(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while updating the password.", statusCodeResult.Value);
        }

        #endregion

        #region CheckStudentEnrollment Tests

        [Fact]
        public async Task CheckStudentEnrollment_WhenEnrolled_ReturnsOkWithTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(studentRegno, courseId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CheckStudentEnrollment(studentRegno, courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var isEnrolledProperty = value.GetType().GetProperty("isEnrolled");
            Assert.NotNull(isEnrolledProperty);
            Assert.True((bool)isEnrolledProperty.GetValue(value));
        }

        [Fact]
        public async Task CheckStudentEnrollment_WhenNotEnrolled_ReturnsOkWithFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(studentRegno, courseId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.CheckStudentEnrollment(studentRegno, courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var isEnrolledProperty = value.GetType().GetProperty("isEnrolled");
            Assert.NotNull(isEnrolledProperty);
            Assert.False((bool)isEnrolledProperty.GetValue(value));
        }

        [Theory]
        [InlineData(null, 1)]
        [InlineData("", 1)]
        [InlineData("   ", 1)]
        [InlineData("REG001", 0)]
        [InlineData("REG001", -1)]
        public async Task CheckStudentEnrollment_WithInvalidInput_ReturnsBadRequest(string studentRegno, int courseId)
        {
            // Act
            var result = await _controller.CheckStudentEnrollment(studentRegno, courseId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Valid student registration number and course ID are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CheckStudentEnrollment_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var studentRegno = "REG001";
            var courseId = 1;
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(studentRegno, courseId))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CheckStudentEnrollment(studentRegno, courseId);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while checking enrollment.", statusCodeResult.Value);
        }

        #endregion

        #region GetCourseEnrollmentCount Tests

        [Fact]
        public async Task GetCourseEnrollmentCount_WithValidCourseId_ReturnsOkWithCount()
        {
            // Arrange
            var courseId = 1;
            var expectedCount = 25;
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentCountAsync(courseId))
                .ReturnsAsync(expectedCount);

            // Act
            var result = await _controller.GetCourseEnrollmentCount(courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var courseIdProperty = value.GetType().GetProperty("courseId");
            var enrollmentCountProperty = value.GetType().GetProperty("enrollmentCount");
            Assert.NotNull(courseIdProperty);
            Assert.NotNull(enrollmentCountProperty);
            Assert.Equal(courseId, courseIdProperty.GetValue(value));
            Assert.Equal(expectedCount, enrollmentCountProperty.GetValue(value));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetCourseEnrollmentCount_WithInvalidCourseId_ReturnsBadRequest(int courseId)
        {
            // Act
            var result = await _controller.GetCourseEnrollmentCount(courseId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Valid course ID is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetCourseEnrollmentCount_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var courseId = 1;
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentCountAsync(courseId))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetCourseEnrollmentCount(courseId);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving enrollment count.", statusCodeResult.Value);
        }

        #endregion

        #region GetCourseAvailableSeats Tests

        [Fact]
        public async Task GetCourseAvailableSeats_WithValidCourseId_ReturnsOkWithSeats()
        {
            // Arrange
            var courseId = 1;
            var expectedSeats = 15;
            _mockStandaloneService.Setup(s => s.GetCourseAvailableSeatsAsync(courseId))
                .ReturnsAsync(expectedSeats);

            // Act
            var result = await _controller.GetCourseAvailableSeats(courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var courseIdProperty = value.GetType().GetProperty("courseId");
            var availableSeatsProperty = value.GetType().GetProperty("availableSeats");
            Assert.NotNull(courseIdProperty);
            Assert.NotNull(availableSeatsProperty);
            Assert.Equal(courseId, courseIdProperty.GetValue(value));
            Assert.Equal(expectedSeats, availableSeatsProperty.GetValue(value));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetCourseAvailableSeats_WithInvalidCourseId_ReturnsBadRequest(int courseId)
        {
            // Act
            var result = await _controller.GetCourseAvailableSeats(courseId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Valid course ID is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetCourseAvailableSeats_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var courseId = 1;
            _mockStandaloneService.Setup(s => s.GetCourseAvailableSeatsAsync(courseId))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetCourseAvailableSeats(courseId);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving available seats.", statusCodeResult.Value);
        }

        #endregion

        #region GetCourseEnrollmentDetails Tests

        [Fact]
        public async Task GetCourseEnrollmentDetails_WithValidRegno_ReturnsOkWithDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var expectedDetails = new List<CourseenrollModel>
            {
                new CourseenrollModel { StudentRegno = studentRegno, Course = 1 },
                new CourseenrollModel { StudentRegno = studentRegno, Course = 2 }
            };
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentDetailsAsync(studentRegno))
                .ReturnsAsync(expectedDetails);

            // Act
            var result = await _controller.GetCourseEnrollmentDetails(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<CourseenrollModel>>(okResult.Value);
            Assert.Equal(expectedDetails, value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetCourseEnrollmentDetails_WithInvalidRegno_ReturnsBadRequest(string studentRegno)
        {
            // Act
            var result = await _controller.GetCourseEnrollmentDetails(studentRegno);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetCourseEnrollmentDetails_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentDetailsAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetCourseEnrollmentDetails(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving enrollment details.", statusCodeResult.Value);
        }

        #endregion

        #region CreateCourseEnrollment Tests

        [Fact]
        public async Task CreateCourseEnrollment_WithValidData_ReturnsOk()
        {
            // Arrange
            var model = new CourseenrollModel
            {
                StudentRegno = "REG001",
                Pincode = "1234",
                Session = 1,
                Department = 1,
                Level = 1,
                Course = 1,
                Semester = 1
            };
            _mockStandaloneService.Setup(s => s.CreateCourseEnrollmentAsync(
                model.StudentRegno, model.Pincode, model.Session, model.Department, model.Level, model.Course, model.Semester))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(messageProperty);
            Assert.Equal("Course enrollment created successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task CreateCourseEnrollment_WhenEnrollmentFails_ReturnsBadRequest()
        {
            // Arrange
            var model = new CourseenrollModel
            {
                StudentRegno = "REG001",
                Pincode = "1234",
                Session = 1,
                Department = 1,
                Level = 1,
                Course = 1,
                Semester = 1
            };
            _mockStandaloneService.Setup(s => s.CreateCourseEnrollmentAsync(
                model.StudentRegno, model.Pincode, model.Session, model.Department, model.Level, model.Course, model.Semester))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Failed to create course enrollment. Please check enrollment constraints.", badRequestResult.Value);
        }

        [Theory]
        [InlineData(null, "1234", 1, 1, 1, 1, 1)]
        [InlineData("", "1234", 1, 1, 1, 1, 1)]
        [InlineData("   ", "1234", 1, 1, 1, 1, 1)]
        [InlineData("REG001", null, 1, 1, 1, 1, 1)]
        [InlineData("REG001", "", 1, 1, 1, 1, 1)]
        [InlineData("REG001", "   ", 1, 1, 1, 1, 1)]
        public async Task CreateCourseEnrollment_WithInvalidRegnoOrPincode_ReturnsBadRequest(
            string studentRegno, string pincode, int session, int department, int level, int course, int semester)
        {
            // Arrange
            var model = new CourseenrollModel
            {
                StudentRegno = studentRegno,
                Pincode = pincode,
                Session = session,
                Department = department,
                Level = level,
                Course = course,
                Semester = semester
            };

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and pincode are required.", badRequestResult.Value);
        }

        [Theory]
        [InlineData("REG001", "1234", 0, 1, 1, 1, 1)]
        [InlineData("REG001", "1234", -1, 1, 1, 1, 1)]
        [InlineData("REG001", "1234", 1, 0, 1, 1, 1)]
        [InlineData("REG001", "1234", 1, -1, 1, 1, 1)]
        [InlineData("REG001", "1234", 1, 1, 0, 1, 1)]
        [InlineData("REG001", "1234", 1, 1, -1, 1, 1)]
        [InlineData("REG001", "1234", 1, 1, 1, 0, 1)]
        [InlineData("REG001", "1234", 1, 1, 1, -1, 1)]
        [InlineData("REG001", "1234", 1, 1, 1, 1, 0)]
        [InlineData("REG001", "1234", 1, 1, 1, 1, -1)]
        public async Task CreateCourseEnrollment_WithInvalidIds_ReturnsBadRequest(
            string studentRegno, string pincode, int session, int department, int level, int course, int semester)
        {
            // Arrange
            var model = new CourseenrollModel
            {
                StudentRegno = studentRegno,
                Pincode = pincode,
                Session = session,
                Department = department,
                Level = level,
                Course = course,
                Semester = semester
            };

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Valid session, department, level, course, and semester are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateCourseEnrollment_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new CourseenrollModel
            {
                StudentRegno = "REG001",
                Pincode = "1234",
                Session = 1,
                Department = 1,
                Level = 1,
                Course = 1,
                Semester = 1
            };
            _mockStandaloneService.Setup(s => s.CreateCourseEnrollmentAsync(
                model.StudentRegno, model.Pincode, model.Session, model.Department, model.Level, model.Course, model.Semester))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while creating the enrollment.", statusCodeResult.Value);
        }

        #endregion

        #region GetStudentByRegno Tests

        [Fact]
        public async Task GetStudentByRegno_WithValidRegno_ReturnsOkWithStudent()
        {
            // Arrange
            var studentRegno = "REG001";
            var expectedStudent = new StudentModel
            {
                StudentRegno = studentRegno,
                StudentName = "John Doe"
            };
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(expectedStudent, value);
        }

        [Fact]
        public async Task GetStudentByRegno_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            var studentRegno = "REG999";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByRegno_WithInvalidRegno_ReturnsBadRequest(string studentRegno)
        {
            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetStudentByRegno_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving student information.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllSessions Tests

        [Fact]
        public async Task GetAllSessions_ReturnsOkWithSessions()
        {
            // Arrange
            var expectedSessions = new List<SessionModel>
            {
                new SessionModel { Id = 1, SessionName = "2023/2024" },
                new SessionModel { Id = 2, SessionName = "2024/2025" }
            };
            _mockStandaloneService.Setup(s => s.GetAllSessionsAsync())
                .ReturnsAsync(expectedSessions);

            // Act
            var result = await _controller.GetAllSessions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<SessionModel>>(okResult.Value);
            Assert.Equal(expectedSessions, value);
        }

        [Fact]
        public async Task GetAllSessions_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllSessionsAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllSessions();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving sessions.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllDepartments Tests

        [Fact]
        public async Task GetAllDepartments_ReturnsOkWithDepartments()
        {
            // Arrange
            var expectedDepartments = new List<DepartmentModel>
            {
                new DepartmentModel { Id = 1, DepartmentName = "Computer Science" },
                new DepartmentModel { Id = 2, DepartmentName = "Mathematics" }
            };
            _mockStandaloneService.Setup(s => s.GetAllDepartmentsAsync())
                .ReturnsAsync(expectedDepartments);

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<DepartmentModel>>(okResult.Value);
            Assert.Equal(expectedDepartments, value);
        }

        [Fact]
        public async Task GetAllDepartments_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllDepartmentsAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving departments.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllLevels Tests

        [Fact]
        public async Task GetAllLevels_ReturnsOkWithLevels()
        {
            // Arrange
            var expectedLevels = new List<LevelModel>
            {
                new LevelModel { Id = 1, LevelName = "100 Level" },
                new LevelModel { Id = 2, LevelName = "200 Level" }
            };
            _mockStandaloneService.Setup(s => s.GetAllLevelsForEnrollmentAsync())
                .ReturnsAsync(expectedLevels);

            // Act
            var result = await _controller.GetAllLevels();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<LevelModel>>(okResult.Value);
            Assert.Equal(expectedLevels, value);
        }

        [Fact]
        public async Task GetAllLevels_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllLevelsForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllLevels();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving levels.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllSemesters Tests

        [Fact]
        public async Task GetAllSemesters_ReturnsOkWithSemesters()
        {
            // Arrange
            var expectedSemesters = new List<SemesterModel>
            {
                new SemesterModel { Id = 1, SemesterName = "First Semester" },
                new SemesterModel { Id = 2, SemesterName = "Second Semester" }
            };
            _mockStandaloneService.Setup(s => s.GetAllSemestersForEnrollmentAsync())
                .ReturnsAsync(expectedSemesters);

            // Act
            var result = await _controller.GetAllSemesters();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<SemesterModel>>(okResult.Value);
            Assert.Equal(expectedSemesters, value);
        }

        [Fact]
        public async Task GetAllSemesters_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllSemestersForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllSemesters();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving semesters.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllCourses Tests

        [Fact]
        public async Task GetAllCourses_ReturnsOkWithCourses()
        {
            // Arrange
            var expectedCourses = new List<CourseModel>
            {
                new CourseModel { Id = 1, CourseName = "Introduction to Programming" },
                new CourseModel { Id = 2, CourseName = "Data Structures" }
            };
            _mockStandaloneService.Setup(s => s.GetAllCoursesForEnrollmentAsync())
                .ReturnsAsync(expectedCourses);

            // Act
            var result = await _controller.GetAllCourses();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<CourseModel>>(okResult.Value);
            Assert.Equal(expectedCourses, value);
        }

        [Fact]
        public async Task GetAllCourses_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllCoursesForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllCourses();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving courses.", statusCodeResult.Value);
        }

        #endregion

        #region AuthenticateStudent Tests

        [Fact]
        public async Task AuthenticateStudent_WithValidCredentials_ReturnsOkWithStudent()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                Password = "password123"
            };
            var expectedStudent = new StudentModel
            {
                StudentRegno = model.StudentRegno,
                StudentName = "John Doe"
            };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.AuthenticateStudent(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(expectedStudent, value);
        }

        [Fact]
        public async Task AuthenticateStudent_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                Password = "wrongpassword"
            };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.AuthenticateStudent(model);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid credentials.", unauthorizedResult.Value);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task AuthenticateStudent_WithInvalidInput_ReturnsBadRequest(string studentRegno, string password)
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = studentRegno,
                Password = password
            };

            // Act
            var result = await _controller.AuthenticateStudent(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task AuthenticateStudent_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                Password = "password123"
            };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.AuthenticateStudent(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred during authentication.", statusCodeResult.Value);
        }

        #endregion

        #region CreateUserLoginLog Tests

        [Fact]
        public async Task CreateUserLoginLog_WithValidData_ReturnsOkWithUserlog()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Userip = "192.168.1.1",
                Status = 1
            };
            var expectedUserlog = new UserlogModel
            {
                Id = 1,
                StudentRegno = model.StudentRegno,
                Userip = model.Userip,
                Status = model.Status
            };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status))
                .ReturnsAsync(expectedUserlog);

            // Act
            var result = await _controller.CreateUserLoginLog(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<UserlogModel>(okResult.Value);
            Assert.Equal(expectedUserlog, value);
        }

        [Theory]
        [InlineData(null, "192.168.1.1")]
        [InlineData("", "192.168.1.1")]
        [InlineData("   ", "192.168.1.1")]
        public async Task CreateUserLoginLog_WithInvalidRegno_ReturnsBadRequest(string studentRegno, string userip)
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = studentRegno,
                Userip = userip,
                Status = 1
            };

            // Act
            var result = await _controller.CreateUserLoginLog(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and user IP are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateUserLoginLog_WithNullUserip_ReturnsBadRequest()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Userip = null,
                Status = 1
            };

            // Act
            var result = await _controller.CreateUserLoginLog(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and user IP are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateUserLoginLog_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Userip = "192.168.1.1",
                Status = 1
            };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateUserLoginLog(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while creating login log.", statusCodeResult.Value);
        }

        #endregion

        #region UpdateUserlogLogout Tests

        [Fact]
        public async Task UpdateUserlogLogout_WithValidData_ReturnsOk()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Logout = DateTime.UtcNow
            };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateUserlogLogout(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(messageProperty);
            Assert.Equal("Logout recorded successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task UpdateUserlogLogout_WithNullLogoutDate_UsesUtcNow()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Logout = null
            };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateUserlogLogout(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockStandaloneService.Verify(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserlogLogout_WhenUpdateFails_ReturnsNotFound()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG999",
                Logout = DateTime.UtcNow
            };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.UpdateUserlogLogout(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("User log not found or logout update failed.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateUserlogLogout_WithInvalidRegno_ReturnsBadRequest(string studentRegno)
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = studentRegno,
                Logout = DateTime.UtcNow
            };

            // Act
            var result = await _controller.UpdateUserlogLogout(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task UpdateUserlogLogout_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new UserlogModel
            {
                StudentRegno = "REG001",
                Logout = DateTime.UtcNow
            };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.UpdateUserlogLogout(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while recording logout.", statusCodeResult.Value);
        }

        #endregion

        #region UpdateStudentProfile Tests

        [Fact]
        public async Task UpdateStudentProfile_WithValidData_ReturnsOk()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                StudentName = "John Doe Updated",
                StudentPhoto = "photo.jpg",
                Cgpa = 3.5
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(
                model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(messageProperty);
            Assert.Equal("Profile updated successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task UpdateStudentProfile_WhenUpdateFails_ReturnsNotFound()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG999",
                StudentName = "John Doe",
                StudentPhoto = "photo.jpg",
                Cgpa = 3.5
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(
                model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found or profile update failed.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null, "John Doe")]
        [InlineData("", "John Doe")]
        [InlineData("   ", "John Doe")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task UpdateStudentProfile_WithInvalidInput_ReturnsBadRequest(string studentRegno, string studentName)
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = studentRegno,
                StudentName = studentName,
                StudentPhoto = "photo.jpg",
                Cgpa = 3.5
            };

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and name are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task UpdateStudentProfile_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentRegno = "REG001",
                StudentName = "John Doe",
                StudentPhoto = "photo.jpg",
                Cgpa = 3.5
            };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(
                model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while updating the profile.", statusCodeResult.Value);
        }

        #endregion

        #region GetStudentByPincode Tests

        [Fact]
        public async Task GetStudentByPincode_WithValidPincode_ReturnsOkWithStudent()
        {
            // Arrange
            var pincode = "1234";
            var expectedStudent = new StudentModel
            {
                StudentRegno = "REG001",
                StudentName = "John Doe",
                Pincode = pincode
            };
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.GetStudentByPincode(pincode);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(expectedStudent, value);
        }

        [Fact]
        public async Task GetStudentByPincode_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            var pincode = "9999";
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.GetStudentByPincode(pincode);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found with the provided pincode.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByPincode_WithInvalidPincode_ReturnsBadRequest(string pincode)
        {
            // Act
            var result = await _controller.GetStudentByPincode(pincode);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Pincode is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetStudentByPincode_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var pincode = "1234";
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetStudentByPincode(pincode);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while verifying the pincode.", statusCodeResult.Value);
        }

        #endregion

        #region GetPrintableCourseEnrollmentDetails Tests

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetails_WithValidRegno_ReturnsOkWithDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var expectedDetails = new object(); // Replace with actual return type
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ReturnsAsync(expectedDetails);

            // Act
            var result = await _controller.GetPrintableCourseEnrollmentDetails(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedDetails, okResult.Value);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetails_WhenNoDetailsFound_ReturnsNotFound()
        {
            // Arrange
            var studentRegno = "REG999";
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ReturnsAsync((object)null);

            // Act
            var result = await _controller.GetPrintableCourseEnrollmentDetails(studentRegno);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("No enrollment details found for the student.", notFoundResult.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetPrintableCourseEnrollmentDetails_WithInvalidRegno_ReturnsBadRequest(string studentRegno)
        {
            // Act
            var result = await _controller.GetPrintableCourseEnrollmentDetails(studentRegno);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetails_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetPrintableCourseEnrollmentDetails(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving printable enrollment details.", statusCodeResult.Value);
        }

        #endregion
    }
}