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
    public class UserlogRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsUserlog()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog = new Userlog
            {
                StudentRegno = "REG001",
                Userip = new byte[] { 192, 168, 1, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.Add(userlog);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetByIdAsync(userlog.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userlog.Id, result.Id);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal(userlog.Userip, result.Userip);
            Assert.Equal(userlog.LoginTime, result.LoginTime);
            Assert.Equal("N", result.Logout);
            Assert.Equal(1, result.Status);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleUserlogs_ReturnsAllOrderedByLoginTimeDescending()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog1 = new Userlog
            {
                StudentRegno = "REG001",
                Userip = new byte[] { 192, 168, 1, 1 },
                LoginTime = DateTime.UtcNow.AddHours(-2),
                Logout = "Y",
                Status = 0
            };

            var userlog2 = new Userlog
            {
                StudentRegno = "REG002",
                Userip = new byte[] { 192, 168, 1, 2 },
                LoginTime = DateTime.UtcNow.AddHours(-1),
                Logout = "N",
                Status = 1
            };

            var userlog3 = new Userlog
            {
                StudentRegno = "REG003",
                Userip = new byte[] { 192, 168, 1, 3 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.AddRange(userlog1, userlog2, userlog3);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetAllAsync();
            var resultList = result.ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, resultList.Count);
            Assert.Equal("REG003", resultList[0].StudentRegno);
            Assert.Equal("REG002", resultList[1].StudentRegno);
            Assert.Equal("REG001", resultList[2].StudentRegno);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoUserlogs_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidUserlog_AddsAndReturnsUserlog()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            var userlog = new Userlog
            {
                StudentRegno = "REG004",
                Userip = new byte[] { 10, 0, 0, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            // Act
            var result = await repository.AddAsync(userlog);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("REG004", result.StudentRegno);
            Assert.Equal(userlog.Userip, result.Userip);
            Assert.Equal(userlog.LoginTime, result.LoginTime);
            Assert.Equal("N", result.Logout);
            Assert.Equal(1, result.Status);

            var savedUserlog = await context.Userlogs.FindAsync(result.Id);
            Assert.NotNull(savedUserlog);
            Assert.Equal("REG004", savedUserlog.StudentRegno);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullUserlog_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidUserlog_UpdatesAndReturnsUserlog()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog = new Userlog
            {
                StudentRegno = "REG005",
                Userip = new byte[] { 172, 16, 0, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.Add(userlog);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            var updatedUserlog = new Userlog
            {
                Id = userlog.Id,
                StudentRegno = "REG005_UPDATED",
                Userip = new byte[] { 172, 16, 0, 2 },
                LoginTime = userlog.LoginTime,
                Logout = "Y",
                Status = 0
            };

            // Act
            var result = await repository.UpdateAsync(updatedUserlog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userlog.Id, result.Id);
            Assert.Equal("REG005_UPDATED", result.StudentRegno);
            Assert.Equal(updatedUserlog.Userip, result.Userip);
            Assert.Equal("Y", result.Logout);
            Assert.Equal(0, result.Status);

            var savedUserlog = await context.Userlogs.FindAsync(userlog.Id);
            Assert.NotNull(savedUserlog);
            Assert.Equal("REG005_UPDATED", savedUserlog.StudentRegno);
            Assert.Equal("Y", savedUserlog.Logout);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullUserlog_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentUserlog_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            var nonExistentUserlog = new Userlog
            {
                Id = 999,
                StudentRegno = "REG999",
                Userip = new byte[] { 192, 168, 1, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentUserlog));
            Assert.Contains("Userlog with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog = new Userlog
            {
                StudentRegno = "REG006",
                Userip = new byte[] { 10, 10, 10, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.Add(userlog);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.DeleteAsync(userlog.Id);

            // Assert
            Assert.True(result);

            var deletedUserlog = await context.Userlogs.FindAsync(userlog.Id);
            Assert.Null(deletedUserlog);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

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
            Assert.Throws<ArgumentNullException>(() => new UserlogRepository(null));
        }

        [Fact]
        public async Task GetByIdAsync_UsesAsNoTracking_DoesNotTrackEntity()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog = new Userlog
            {
                StudentRegno = "REG007",
                Userip = new byte[] { 192, 168, 2, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.Add(userlog);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetByIdAsync(userlog.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntity = context.ChangeTracker.Entries<Userlog>()
                .FirstOrDefault(e => e.Entity.Id == result.Id);
            Assert.Null(trackedEntity);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_UsesAsNoTracking_DoesNotTrackEntities()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var userlog1 = new Userlog
            {
                StudentRegno = "REG008",
                Userip = new byte[] { 192, 168, 3, 1 },
                LoginTime = DateTime.UtcNow,
                Logout = "N",
                Status = 1
            };

            var userlog2 = new Userlog
            {
                StudentRegno = "REG009",
                Userip = new byte[] { 192, 168, 3, 2 },
                LoginTime = DateTime.UtcNow.AddMinutes(5),
                Logout = "N",
                Status = 1
            };

            context.Userlogs.AddRange(userlog1, userlog2);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Userlog>().ToList();
            Assert.Empty(trackedEntities);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithCompleteUserlogData_PersistsAllProperties()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new UserlogRepository(context);

            var loginTime = new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var userlog = new Userlog
            {
                StudentRegno = "REG2024001",
                Userip = new byte[] { 203, 0, 113, 45 },
                LoginTime = loginTime,
                Logout = "N",
                Status = 1
            };

            // Act
            var result = await repository.AddAsync(userlog);

            // Assert
            var savedUserlog = await context.Userlogs.AsNoTracking().FirstOrDefaultAsync(u => u.Id == result.Id);
            Assert.NotNull(savedUserlog);
            Assert.Equal("REG2024001", savedUserlog.StudentRegno);
            Assert.Equal(new byte[] { 203, 0, 113, 45 }, savedUserlog.Userip);
            Assert.Equal(loginTime, savedUserlog.LoginTime);
            Assert.Equal("N", savedUserlog.Logout);
            Assert.Equal(1, savedUserlog.Status);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_ModifiesOnlySpecifiedProperties()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalLoginTime = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
            var userlog = new Userlog
            {
                StudentRegno = "REG010",
                Userip = new byte[] { 192, 168, 4, 1 },
                LoginTime = originalLoginTime,
                Logout = "N",
                Status = 1
            };

            context.Userlogs.Add(userlog);
            await context.SaveChangesAsync();

            var repository = new UserlogRepository(context);

            var updatedUserlog = new Userlog
            {
                Id = userlog.Id,
                StudentRegno = "REG010",
                Userip = new byte[] { 192, 168, 4, 1 },
                LoginTime = originalLoginTime,
                Logout = "Y",
                Status = 0
            };

            // Act
            var result = await repository.UpdateAsync(updatedUserlog);

            // Assert
            Assert.Equal("Y", result.Logout);
            Assert.Equal(0, result.Status);
            Assert.Equal(originalLoginTime, result.LoginTime);
            Assert.Equal("REG010", result.StudentRegno);

            connection.Close();
        }
    }
}