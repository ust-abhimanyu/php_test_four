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
    public class SemesterRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WhenSemesterExists_ReturnsSemester()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(semester.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(semester.Id, result.Id);
            Assert.Equal("Fall 2024", result.SemesterName);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WhenSemesterDoesNotExist_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WhenSemestersExist_ReturnsAllSemesters()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            var semester3 = new Semester
            {
                SemesterName = "Summer 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.AddRange(semester1, semester2, semester3);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var semesterList = result.ToList();
            Assert.Equal(3, semesterList.Count);
            Assert.Contains(semesterList, s => s.SemesterName == "Fall 2024");
            Assert.Contains(semesterList, s => s.SemesterName == "Spring 2025");
            Assert.Contains(semesterList, s => s.SemesterName == "Summer 2025");

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WhenNoSemesters_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsSemestersOrderedById()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.AddRange(semester1, semester2);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var semesterList = result.ToList();
            Assert.Equal(2, semesterList.Count);
            Assert.True(semesterList[0].Id < semesterList[1].Id);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidSemester_AddsSemesterToDatabase()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            // Act
            var result = await repository.AddAsync(semester);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Fall 2024", result.SemesterName);

            var savedSemester = await context.Semesters.FindAsync(result.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal("Fall 2024", savedSemester.SemesterName);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_SetsCreationDateIfNotSet()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                UpdationDate = null
            };

            // Act
            var result = await repository.AddAsync(semester);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(default(DateTime), result.CreationDate);
            Assert.True(result.CreationDate <= DateTime.UtcNow);
            Assert.True(result.CreationDate >= DateTime.UtcNow.AddMinutes(-1));

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_PreservesCreationDateIfAlreadySet()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var specificDate = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = specificDate,
                UpdationDate = null
            };

            // Act
            var result = await repository.AddAsync(semester);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(specificDate, result.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullSemester_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidSemester_UpdatesSemesterInDatabase()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            var updatedSemester = new Semester
            {
                Id = semester.Id,
                SemesterName = "Spring 2025",
                CreationDate = semester.CreationDate,
                UpdationDate = null
            };

            // Act
            var result = await repository.UpdateAsync(updatedSemester);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(semester.Id, result.Id);
            Assert.Equal("Spring 2025", result.SemesterName);
            Assert.NotNull(result.UpdationDate);

            var savedSemester = await context.Semesters.FindAsync(semester.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal("Spring 2025", savedSemester.SemesterName);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_SetsUpdationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            var updatedSemester = new Semester
            {
                Id = semester.Id,
                SemesterName = "Spring 2025",
                CreationDate = semester.CreationDate,
                UpdationDate = null
            };

            // Act
            var result = await repository.UpdateAsync(updatedSemester);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.UpdationDate);
            Assert.NotEmpty(result.UpdationDate);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullSemester_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentSemester_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var nonExistentSemester = new Semester
            {
                Id = 999,
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentSemester));
            Assert.Contains("Semester with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithExistingSemester_DeletesSemesterAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.DeleteAsync(semester.Id);

            // Assert
            Assert.True(result);

            var deletedSemester = await context.Semesters.FindAsync(semester.Id);
            Assert.Null(deletedSemester);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentSemester_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new SemesterRepository(null));
        }

        [Fact]
        public async Task GetByIdAsync_UsesAsNoTracking()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(semester.Id);

            // Assert
            Assert.NotNull(result);
            var entry = context.Entry(result);
            Assert.Equal(EntityState.Detached, entry.State);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_UsesAsNoTracking()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var semesterList = result.ToList();
            Assert.NotEmpty(semesterList);
            foreach (var s in semesterList)
            {
                var entry = context.Entry(s);
                Assert.Equal(EntityState.Detached, entry.State);
            }

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_MultipleSemesters_AllAddedSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            // Act
            var result1 = await repository.AddAsync(semester1);
            var result2 = await repository.AddAsync(semester2);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.NotEqual(result1.Id, result2.Id);

            var allSemesters = await context.Semesters.ToListAsync();
            Assert.Equal(2, allSemesters.Count);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_PreservesCreationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = originalCreationDate,
                UpdationDate = null
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            var updatedSemester = new Semester
            {
                Id = semester.Id,
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = null
            };

            // Act
            var result = await repository.UpdateAsync(updatedSemester);

            // Assert
            var savedSemester = await context.Semesters.FindAsync(semester.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal(originalCreationDate, savedSemester.CreationDate);

            connection.Close();
        }
    }
}