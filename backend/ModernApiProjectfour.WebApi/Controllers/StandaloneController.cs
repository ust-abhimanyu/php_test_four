using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ModernApiProjectfour.Application.Interfaces;
using ModernApiProjectfour.Application.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProjectfour.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;
        private readonly ILogger<StandaloneController> _logger;

        public StandaloneController(IStandaloneService standaloneService, ILogger<StandaloneController> logger)
        {
            _standaloneService = standaloneService;
            _logger = logger;
        }

        [HttpGet("validate-password")]
        public async Task<IActionResult> ValidateStudentPassword([FromQuery] string studentRegno, [FromQuery] string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(password))
                {
                    return BadRequest("Student registration number and password are required.");
                }

                var isValid = await _standaloneService.ValidateStudentPasswordAsync(studentRegno, password);
                return Ok(new { isValid });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating student password for {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while validating the password.");
            }
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> UpdateStudentPassword([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Student registration number and new password are required.");
                }

                var result = await _standaloneService.UpdateStudentPasswordAsync(model.StudentRegno, model.Password);
                if (result)
                {
                    return Ok(new { message = "Password updated successfully." });
                }
                return NotFound("Student not found or password update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating password for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while updating the password.");
            }
        }

        [HttpGet("check-enrollment")]
        public async Task<IActionResult> CheckStudentEnrollment([FromQuery] string studentRegno, [FromQuery] int courseId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentRegno) || courseId <= 0)
                {
                    return BadRequest("Valid student registration number and course ID are required.");
                }

                var isEnrolled = await _standaloneService.IsStudentEnrolledInCourseAsync(studentRegno, courseId);
                return Ok(new { isEnrolled });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking enrollment for student {StudentRegno} in course {CourseId}", studentRegno, courseId);
                return StatusCode(500, "An error occurred while checking enrollment.");
            }
        }

        [HttpGet("course-enrollment-count")]
        public async Task<IActionResult> GetCourseEnrollmentCount([FromQuery] int courseId)
        {
            try
            {
                if (courseId <= 0)
                {
                    return BadRequest("Valid course ID is required.");
                }

                var count = await _standaloneService.GetCourseEnrollmentCountAsync(courseId);
                return Ok(new { courseId, enrollmentCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting enrollment count for course {CourseId}", courseId);
                return StatusCode(500, "An error occurred while retrieving enrollment count.");
            }
        }

        [HttpGet("course-available-seats")]
        public async Task<IActionResult> GetCourseAvailableSeats([FromQuery] int courseId)
        {
            try
            {
                if (courseId <= 0)
                {
                    return BadRequest("Valid course ID is required.");
                }

                var availableSeats = await _standaloneService.GetCourseAvailableSeatsAsync(courseId);
                return Ok(new { courseId, availableSeats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available seats for course {CourseId}", courseId);
                return StatusCode(500, "An error occurred while retrieving available seats.");
            }
        }

        [HttpGet("enroll-history")]
        public async Task<IActionResult> GetCourseEnrollmentDetails([FromQuery] string studentRegno)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var enrollmentDetails = await _standaloneService.GetCourseEnrollmentDetailsAsync(studentRegno);
                return Ok(enrollmentDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting enrollment details for student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving enrollment details.");
            }
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> CreateCourseEnrollment([FromBody] CourseenrollModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Pincode))
                {
                    return BadRequest("Student registration number and pincode are required.");
                }

                if (model.Session <= 0 || model.Department <= 0 || model.Level <= 0 || model.Course <= 0 || model.Semester <= 0)
                {
                    return BadRequest("Valid session, department, level, course, and semester are required.");
                }

                var result = await _standaloneService.CreateCourseEnrollmentAsync(
                    model.StudentRegno,
                    model.Pincode,
                    model.Session,
                    model.Department,
                    model.Level,
                    model.Course,
                    model.Semester);

                if (result)
                {
                    return Ok(new { message = "Course enrollment created successfully." });
                }
                return BadRequest("Failed to create course enrollment. Please check enrollment constraints.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course enrollment for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while creating the enrollment.");
            }
        }

        [HttpGet("student-by-regno")]
        public async Task<IActionResult> GetStudentByRegno([FromQuery] string studentRegno)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var student = await _standaloneService.GetStudentByRegnoAsync(studentRegno);
                if (student == null)
                {
                    return NotFound("Student not found.");
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting student by regno {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving student information.");
            }
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetAllSessions()
        {
            try
            {
                var sessions = await _standaloneService.GetAllSessionsAsync();
                return Ok(sessions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all sessions");
                return StatusCode(500, "An error occurred while retrieving sessions.");
            }
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            try
            {
                var departments = await _standaloneService.GetAllDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all departments");
                return StatusCode(500, "An error occurred while retrieving departments.");
            }
        }

        [HttpGet("levels")]
        public async Task<IActionResult> GetAllLevels()
        {
            try
            {
                var levels = await _standaloneService.GetAllLevelsForEnrollmentAsync();
                return Ok(levels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all levels");
                return StatusCode(500, "An error occurred while retrieving levels.");
            }
        }

        [HttpGet("semesters")]
        public async Task<IActionResult> GetAllSemesters()
        {
            try
            {
                var semesters = await _standaloneService.GetAllSemestersForEnrollmentAsync();
                return Ok(semesters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all semesters");
                return StatusCode(500, "An error occurred while retrieving semesters.");
            }
        }

        [HttpGet("courses")]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var courses = await _standaloneService.GetAllCoursesForEnrollmentAsync();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all courses");
                return StatusCode(500, "An error occurred while retrieving courses.");
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> AuthenticateStudent([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Registration number and password are required.");
                }

                var student = await _standaloneService.AuthenticateStudentAsync(model.StudentRegno, model.Password);
                if (student == null)
                {
                    return Unauthorized("Invalid credentials.");
                }

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred during authentication.");
            }
        }

        [HttpPost("login-log")]
        public async Task<IActionResult> CreateUserLoginLog([FromBody] UserlogModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || model.Userip == null)
                {
                    return BadRequest("Student registration number and user IP are required.");
                }

                var userlog = await _standaloneService.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status);
                return Ok(userlog);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating login log for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while creating login log.");
            }
        }

        [HttpPut("logout")]
        public async Task<IActionResult> UpdateUserlogLogout([FromBody] UserlogModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var logoutDate = model.Logout ?? DateTime.UtcNow;
                var result = await _standaloneService.UpdateUserlogLogoutAsync(model.StudentRegno, logoutDate);
                if (result)
                {
                    return Ok(new { message = "Logout recorded successfully." });
                }
                return NotFound("User log not found or logout update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating logout for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while recording logout.");
            }
        }

        [HttpPut("my-profile")]
        public async Task<IActionResult> UpdateStudentProfile([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.StudentName))
                {
                    return BadRequest("Student registration number and name are required.");
                }

                var result = await _standaloneService.UpdateStudentProfileAsync(
                    model.StudentRegno,
                    model.StudentName,
                    model.StudentPhoto,
                    model.Cgpa);

                if (result)
                {
                    return Ok(new { message = "Profile updated successfully." });
                }
                return NotFound("Student not found or profile update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while updating the profile.");
            }
        }

        [HttpGet("verify-pincode")]
        public async Task<IActionResult> GetStudentByPincode([FromQuery] string pincode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pincode))
                {
                    return BadRequest("Pincode is required.");
                }

                var student = await _standaloneService.GetStudentByPincodeAsync(pincode);
                if (student == null)
                {
                    return NotFound("Student not found with the provided pincode.");
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying pincode {Pincode}", pincode);
                return StatusCode(500, "An error occurred while verifying the pincode.");
            }
        }

        [HttpGet("print-enrollment")]
        public async Task<IActionResult> GetPrintableCourseEnrollmentDetails([FromQuery] string studentRegno)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(studentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var enrollmentDetails = await _standaloneService.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);
                if (enrollmentDetails == null)
                {
                    return NotFound("No enrollment details found for the student.");
                }
                return Ok(enrollmentDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting printable enrollment details for student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving printable enrollment details.");
            }
        }
    }
}
