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
    public class SessionRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsSession()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var session = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.Add(session);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetByIdAsync(session.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(session.Id, result.Id);
            Assert.Equal(session.SessionName, result.SessionName);
            Assert.Equal(session.CreationDate, result.CreationDate, TimeSpan.FromSeconds(1));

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

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoSessions_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleSessions_ReturnsAllSessionsOrderedById()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var session1 = new Session
            {
                SessionName = "2021/2022",
                CreationDate = DateTime.UtcNow.AddYears(-2)
            };

            var session2 = new Session
            {
                SessionName = "2022/2023",
                CreationDate = DateTime.UtcNow.AddYears(-1)
            };

            var session3 = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.AddRange(session1, session2, session3);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var sessionList = result.ToList();
            Assert.Equal(3, sessionList.Count);
            Assert.Equal(session1.Id, sessionList[0].Id);
            Assert.Equal(session2.Id, sessionList[1].Id);
            Assert.Equal(session3.Id, sessionList[2].Id);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidSession_AddsSessionAndReturnsWithId()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            var session = new Session
            {
                SessionName = "2024/2025",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(session);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("2024/2025", result.SessionName);

            var savedSession = await context.Sessions.FindAsync(result.Id);
            Assert.NotNull(savedSession);
            Assert.Equal("2024/2025", savedSession.SessionName);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullSession_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithDefaultCreationDate_SetsCreationDateToUtcNow()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            var session = new Session
            {
                SessionName = "2024/2025"
                // CreationDate not set (default value)
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await repository.AddAsync(session);
            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.CreationDate >= beforeAdd);
            Assert.True(result.CreationDate <= afterAdd);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithExplicitCreationDate_PreservesCreationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            var explicitDate = new DateTime(2023, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var session = new Session
            {
                SessionName = "2024/2025",
                CreationDate = explicitDate
            };

            // Act
            var result = await repository.AddAsync(session);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(explicitDate, result.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidSession_UpdatesSessionAndReturns()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = DateTime.UtcNow.AddDays(-10);
            var session = new Session
            {
                SessionName = "2023/2024",
                CreationDate = originalCreationDate
            };

            context.Sessions.Add(session);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            var updatedSession = new Session
            {
                Id = session.Id,
                SessionName = "2024/2025 Updated",
                CreationDate = DateTime.UtcNow // This should not be updated
            };

            // Act
            var result = await repository.UpdateAsync(updatedSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(session.Id, result.Id);
            Assert.Equal("2024/2025 Updated", result.SessionName);
            Assert.Equal(originalCreationDate, result.CreationDate, TimeSpan.FromSeconds(1));

            var savedSession = await context.Sessions.FindAsync(session.Id);
            Assert.NotNull(savedSession);
            Assert.Equal("2024/2025 Updated", savedSession.SessionName);
            Assert.Equal(originalCreationDate, savedSession.CreationDate, TimeSpan.FromSeconds(1));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullSession_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentSession_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            var nonExistentSession = new Session
            {
                Id = 999,
                SessionName = "Non-existent",
                CreationDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => repository.UpdateAsync(nonExistentSession));
            Assert.Contains("Session with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesSessionAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var session = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.Add(session);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.DeleteAsync(session.Id);

            // Assert
            Assert.True(result);

            var deletedSession = await context.Sessions.FindAsync(session.Id);
            Assert.Null(deletedSession);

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

            var repository = new SessionRepository(context);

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
            Assert.Throws<ArgumentNullException>(() => new SessionRepository(null));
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

            var session = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.Add(session);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetByIdAsync(session.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntity = context.ChangeTracker.Entries<Session>()
                .FirstOrDefault(e => e.Entity.Id == session.Id);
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

            var session1 = new Session
            {
                SessionName = "2022/2023",
                CreationDate = DateTime.UtcNow
            };

            var session2 = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.AddRange(session1, session2);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Session>().ToList();
            Assert.Empty(trackedEntities);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_MultipleSessions_AllSessionsArePersisted()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SessionRepository(context);

            var session1 = new Session
            {
                SessionName = "2022/2023",
                CreationDate = DateTime.UtcNow
            };

            var session2 = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result1 = await repository.AddAsync(session1);
            var result2 = await repository.AddAsync(session2);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.True(result1.Id > 0);
            Assert.True(result2.Id > 0);
            Assert.NotEqual(result1.Id, result2.Id);

            var allSessions = await context.Sessions.ToListAsync();
            Assert.Equal(2, allSessions.Count);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_OnlyUpdatesSessionName_PreservesOtherProperties()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var session = new Session
            {
                SessionName = "Original Session",
                CreationDate = originalCreationDate
            };

            context.Sessions.Add(session);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            var updatedSession = new Session
            {
                Id = session.Id,
                SessionName = "Updated Session",
                CreationDate = DateTime.UtcNow.AddYears(1) // Attempt to change creation date
            };

            // Act
            var result = await repository.UpdateAsync(updatedSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Session", result.SessionName);
            Assert.Equal(originalCreationDate, result.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithMultipleSessions_OnlyDeletesSpecifiedSession()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var session1 = new Session
            {
                SessionName = "2022/2023",
                CreationDate = DateTime.UtcNow
            };

            var session2 = new Session
            {
                SessionName = "2023/2024",
                CreationDate = DateTime.UtcNow
            };

            var session3 = new Session
            {
                SessionName = "2024/2025",
                CreationDate = DateTime.UtcNow
            };

            context.Sessions.AddRange(session1, session2, session3);
            await context.SaveChangesAsync();

            var repository = new SessionRepository(context);

            // Act
            var result = await repository.DeleteAsync(session2.Id);

            // Assert
            Assert.True(result);

            var remainingSessions = await context.Sessions.ToListAsync();
            Assert.Equal(2, remainingSessions.Count);
            Assert.Contains(remainingSessions, s => s.Id == session1.Id);
            Assert.Contains(remainingSessions, s => s.Id == session3.Id);
            Assert.DoesNotContain(remainingSessions, s => s.Id == session2.Id);

            connection.Close();
        }
    }
}
