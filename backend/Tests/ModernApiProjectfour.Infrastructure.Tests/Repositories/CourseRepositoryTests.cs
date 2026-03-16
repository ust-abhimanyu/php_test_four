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
    public class CourseRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsCourse()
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

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.Add(course);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(course.Id);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal(course.Id, result.Id);
                    Assert.Equal("CS101", result.CourseCode);
                    Assert.Equal("Introduction to Computer Science", result.CourseName);
                    Assert.Equal("3", result.CourseUnit);
                    Assert.Equal(50, result.NoofSeats);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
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

                    var repository = new CourseRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(999);

                    // Assert
                    Assert.Null(result);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task GetAllAsync_WithNoCourses_ReturnsEmptyCollection()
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

                    var repository = new CourseRepository(context);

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
                connection.Dispose();
            }
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleCourses_ReturnsAllCourses()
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

                    var course1 = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    var course2 = new Course
                    {
                        CourseCode = "CS102",
                        CourseName = "Data Structures",
                        CourseUnit = "4",
                        NoofSeats = 40,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    var course3 = new Course
                    {
                        CourseCode = "CS103",
                        CourseName = "Algorithms",
                        CourseUnit = "3",
                        NoofSeats = 35,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.AddRange(course1, course2, course3);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Act
                    var result = await repository.GetAllAsync();

                    // Assert
                    Assert.NotNull(result);
                    var courseList = result.ToList();
                    Assert.Equal(3, courseList.Count);
                    Assert.Contains(courseList, c => c.CourseCode == "CS101");
                    Assert.Contains(courseList, c => c.CourseCode == "CS102");
                    Assert.Contains(courseList, c => c.CourseCode == "CS103");
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task AddAsync_WithValidCourse_AddsCourseAndReturnsWithId()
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

                    var repository = new CourseRepository(context);

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    // Act
                    var result = await repository.AddAsync(course);

                    // Assert
                    Assert.NotNull(result);
                    Assert.True(result.Id > 0);
                    Assert.Equal("CS101", result.CourseCode);
                    Assert.Equal("Introduction to Computer Science", result.CourseName);
                    Assert.Equal("3", result.CourseUnit);
                    Assert.Equal(50, result.NoofSeats);

                    // Verify it was actually saved
                    var savedCourse = await context.Courses.FindAsync(result.Id);
                    Assert.NotNull(savedCourse);
                    Assert.Equal("CS101", savedCourse.CourseCode);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task AddAsync_WithNullCourse_ThrowsArgumentNullException()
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

                    var repository = new CourseRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task UpdateAsync_WithValidCourse_UpdatesCourseAndReturns()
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

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.Add(course);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Modify the course
                    course.CourseName = "Advanced Computer Science";
                    course.CourseUnit = "4";
                    course.NoofSeats = 60;
                    course.UpdationDate = DateTime.UtcNow.ToString();

                    // Act
                    var result = await repository.UpdateAsync(course);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal("Advanced Computer Science", result.CourseName);
                    Assert.Equal("4", result.CourseUnit);
                    Assert.Equal(60, result.NoofSeats);
                    Assert.NotNull(result.UpdationDate);

                    // Verify it was actually updated in the database
                    var updatedCourse = await context.Courses.FindAsync(course.Id);
                    Assert.NotNull(updatedCourse);
                    Assert.Equal("Advanced Computer Science", updatedCourse.CourseName);
                    Assert.Equal("4", updatedCourse.CourseUnit);
                    Assert.Equal(60, updatedCourse.NoofSeats);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task UpdateAsync_WithNullCourse_ThrowsArgumentNullException()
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

                    var repository = new CourseRepository(context);

                    // Act & Assert
                    await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesCourseAndReturnsTrue()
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

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.Add(course);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Act
                    var result = await repository.DeleteAsync(course.Id);

                    // Assert
                    Assert.True(result);

                    // Verify it was actually deleted
                    var deletedCourse = await context.Courses.FindAsync(course.Id);
                    Assert.Null(deletedCourse);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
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

                    var repository = new CourseRepository(context);

                    // Act
                    var result = await repository.DeleteAsync(999);

                    // Assert
                    Assert.False(result);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CourseRepository(null));
        }

        [Fact]
        public async Task AddAsync_MultipleCourses_AddsAllSuccessfully()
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

                    var repository = new CourseRepository(context);

                    var course1 = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    var course2 = new Course
                    {
                        CourseCode = "CS102",
                        CourseName = "Data Structures",
                        CourseUnit = "4",
                        NoofSeats = 40,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    // Act
                    var result1 = await repository.AddAsync(course1);
                    var result2 = await repository.AddAsync(course2);

                    // Assert
                    Assert.NotNull(result1);
                    Assert.NotNull(result2);
                    Assert.True(result1.Id > 0);
                    Assert.True(result2.Id > 0);
                    Assert.NotEqual(result1.Id, result2.Id);

                    var allCourses = await repository.GetAllAsync();
                    Assert.Equal(2, allCourses.Count());
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task GetByIdAsync_AfterUpdate_ReturnsUpdatedCourse()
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

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.Add(course);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Update the course
                    course.CourseName = "Updated Course Name";
                    course.NoofSeats = 75;
                    await repository.UpdateAsync(course);

                    // Act
                    var result = await repository.GetByIdAsync(course.Id);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal("Updated Course Name", result.CourseName);
                    Assert.Equal(75, result.NoofSeats);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task DeleteAsync_MultipleTimes_OnlyFirstSucceeds()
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

                    var course = new Course
                    {
                        CourseCode = "CS101",
                        CourseName = "Introduction to Computer Science",
                        CourseUnit = "3",
                        NoofSeats = 50,
                        CreationDate = DateTime.UtcNow,
                        UpdationDate = null
                    };

                    context.Courses.Add(course);
                    await context.SaveChangesAsync();

                    var repository = new CourseRepository(context);

                    // Act
                    var firstDelete = await repository.DeleteAsync(course.Id);
                    var secondDelete = await repository.DeleteAsync(course.Id);

                    // Assert
                    Assert.True(firstDelete);
                    Assert.False(secondDelete);
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }
    }
}
