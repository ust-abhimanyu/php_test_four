using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Infrastructure.Data;
using ModernApiProjectfour.Infrastructure.Repositories;
using Xunit;

namespace ModernApiProjectfour.Infrastructure.Tests.Repositories
{
    public class CourseenrollRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsCorrectCourseenroll()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(courseenroll.Id);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal(courseenroll.Id, result.Id);
                    Assert.Equal("REG001", result.StudentRegno);
                    Assert.Equal("1234", result.Pincode);
                    Assert.Equal(1, result.Session);
                    Assert.Equal(1, result.Department);
                    Assert.Equal(1, result.Level);
                    Assert.Equal(1, result.Semester);
                    Assert.Equal(1, result.Course);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(999);

                    // Assert
                    Assert.Null(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleCourseenrolls_ReturnsAllCourseenrolls()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll1 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll2 = new Courseenroll
                    {
                        StudentRegno = "REG002",
                        Pincode = "5678",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 2,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll3 = new Courseenroll
                    {
                        StudentRegno = "REG003",
                        Pincode = "9012",
                        Session = 2,
                        Department = 2,
                        Level = 2,
                        Semester = 2,
                        Course = 3,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.AddRange(courseenroll1, courseenroll2, courseenroll3);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetAllAsync();

                    // Assert
                    Assert.NotNull(result);
                    var courseenrollList = result.ToList();
                    Assert.Equal(3, courseenrollList.Count);
                    Assert.Contains(courseenrollList, c => c.StudentRegno == "REG001");
                    Assert.Contains(courseenrollList, c => c.StudentRegno == "REG002");
                    Assert.Contains(courseenrollList, c => c.StudentRegno == "REG003");
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetAllAsync_WithNoCourseenrolls_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetAllAsync();

                    // Assert
                    Assert.NotNull(result);
                    Assert.Empty(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task AddAsync_WithValidCourseenroll_AddsCourseenrollSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    // Act
                    var result = await repository.AddAsync(courseenroll);

                    // Assert
                    Assert.NotNull(result);
                    Assert.True(result.Id > 0);
                    Assert.Equal("REG001", result.StudentRegno);
                    Assert.Equal("1234", result.Pincode);

                    var savedCourseenroll = await context.Courseenrolls.FindAsync(result.Id);
                    Assert.NotNull(savedCourseenroll);
                    Assert.Equal("REG001", savedCourseenroll.StudentRegno);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task AddAsync_WithNullCourseenroll_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task UpdateAsync_WithValidCourseenroll_UpdatesCourseenrollSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    courseenroll.Pincode = "9999";
                    courseenroll.Course = 2;
                    var result = await repository.UpdateAsync(courseenroll);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal("9999", result.Pincode);
                    Assert.Equal(2, result.Course);

                    var updatedCourseenroll = await context.Courseenrolls.FindAsync(courseenroll.Id);
                    Assert.NotNull(updatedCourseenroll);
                    Assert.Equal("9999", updatedCourseenroll.Pincode);
                    Assert.Equal(2, updatedCourseenroll.Course);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task UpdateAsync_WithNullCourseenroll_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesCourseenrollAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.DeleteAsync(courseenroll.Id);

                    // Assert
                    Assert.True(result);

                    var deletedCourseenroll = await context.Courseenrolls.FindAsync(courseenroll.Id);
                    Assert.Null(deletedCourseenroll);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.DeleteAsync(999);

                    // Assert
                    Assert.False(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByStudentRegnoAsync_WithValidRegno_ReturnsStudentEnrollments()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll1 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll2 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 2,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll3 = new Courseenroll
                    {
                        StudentRegno = "REG002",
                        Pincode = "5678",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.AddRange(courseenroll1, courseenroll2, courseenroll3);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByStudentRegnoAsync("REG001");

                    // Assert
                    Assert.NotNull(result);
                    var enrollmentList = result.ToList();
                    Assert.Equal(2, enrollmentList.Count);
                    Assert.All(enrollmentList, e => Assert.Equal("REG001", e.StudentRegno));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByStudentRegnoAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentException>(() => repository.GetByStudentRegnoAsync(null));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByStudentRegnoAsync_WithEmptyRegno_ThrowsArgumentException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentException>(() => repository.GetByStudentRegnoAsync(""));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByStudentRegnoAsync_WithWhitespaceRegno_ThrowsArgumentException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentException>(() => repository.GetByStudentRegnoAsync("   "));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByCourseIdAsync_WithValidCourseId_ReturnsCourseEnrollments()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll1 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll2 = new Courseenroll
                    {
                        StudentRegno = "REG002",
                        Pincode = "5678",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll3 = new Courseenroll
                    {
                        StudentRegno = "REG003",
                        Pincode = "9012",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 2,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.AddRange(courseenroll1, courseenroll2, courseenroll3);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByCourseIdAsync(1);

                    // Assert
                    Assert.NotNull(result);
                    var enrollmentList = result.ToList();
                    Assert.Equal(2, enrollmentList.Count);
                    Assert.All(enrollmentList, e => Assert.Equal(1, e.Course));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByCourseIdAsync_WithNonExistentCourseId_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByCourseIdAsync(999);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Empty(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task IsStudentEnrolledAsync_WhenStudentIsEnrolled_ReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.IsStudentEnrolledAsync("REG001", 1);

                    // Assert
                    Assert.True(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task IsStudentEnrolledAsync_WhenStudentIsNotEnrolled_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.IsStudentEnrolledAsync("REG002", 1);

                    // Assert
                    Assert.False(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task IsStudentEnrolledAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentException>(() => repository.IsStudentEnrolledAsync(null, 1));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task IsStudentEnrolledAsync_WithEmptyRegno_ThrowsArgumentException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentException>(() => repository.IsStudentEnrolledAsync("", 1));
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetEnrollmentCountByCourseAsync_WithEnrollments_ReturnsCorrectCount()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll1 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll2 = new Courseenroll
                    {
                        StudentRegno = "REG002",
                        Pincode = "5678",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll3 = new Courseenroll
                    {
                        StudentRegno = "REG003",
                        Pincode = "9012",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 2,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.AddRange(courseenroll1, courseenroll2, courseenroll3);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetEnrollmentCountByCourseAsync(1);

                    // Assert
                    Assert.Equal(2, result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetEnrollmentCountByCourseAsync_WithNoEnrollments_ReturnsZero()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetEnrollmentCountByCourseAsync(999);

                    // Assert
                    Assert.Equal(0, result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByAcademicContextAsync_WithMatchingContext_ReturnsFilteredEnrollments()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll1 = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll2 = new Courseenroll
                    {
                        StudentRegno = "REG002",
                        Pincode = "5678",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 2,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll3 = new Courseenroll
                    {
                        StudentRegno = "REG003",
                        Pincode = "9012",
                        Session = 2,
                        Department = 2,
                        Level = 2,
                        Semester = 2,
                        Course = 3,
                        EnrollDate = DateTime.UtcNow
                    };

                    var courseenroll4 = new Courseenroll
                    {
                        StudentRegno = "REG004",
                        Pincode = "3456",
                        Session = 1,
                        Department = 1,
                        Level = 2,
                        Semester = 1,
                        Course = 4,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.AddRange(courseenroll1, courseenroll2, courseenroll3, courseenroll4);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByAcademicContextAsync(1, 1, 1, 1);

                    // Assert
                    Assert.NotNull(result);
                    var enrollmentList = result.ToList();
                    Assert.Equal(2, enrollmentList.Count);
                    Assert.All(enrollmentList, e =>
                    {
                        Assert.Equal(1, e.Session);
                        Assert.Equal(1, e.Department);
                        Assert.Equal(1, e.Level);
                        Assert.Equal(1, e.Semester);
                    });
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public async Task GetByAcademicContextAsync_WithNoMatchingContext_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            try
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();

                    var courseenroll = new Courseenroll
                    {
                        StudentRegno = "REG001",
                        Pincode = "1234",
                        Session = 1,
                        Department = 1,
                        Level = 1,
                        Semester = 1,
                        Course = 1,
                        EnrollDate = DateTime.UtcNow
                    };

                    context.Courseenrolls.Add(courseenroll);
                    await context.SaveChangesAsync();

                    var repository = new CourseenrollRepository(context);

                    // Act
                    var result = await repository.GetByAcademicContextAsync(999, 999, 999, 999);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Empty(result);
                }
            }
            finally
            {
                connection.Close();
            }
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CourseenrollRepository(null));
        }
    }
}
