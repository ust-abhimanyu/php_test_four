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
    public class LevelRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsLevel()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "100 Level",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetByIdAsync(level.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(level.Id, result.Id);
            Assert.Equal(level.LevelName, result.LevelName);
            Assert.Equal(level.CreationDate, result.CreationDate, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_WithNoLevels_ReturnsEmptyCollection()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleLevels_ReturnsAllLevelsOrderedById()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level1 = new Level
            {
                LevelName = "100 Level",
                CreationDate = DateTime.UtcNow
            };

            var level2 = new Level
            {
                LevelName = "200 Level",
                CreationDate = DateTime.UtcNow.AddDays(-1)
            };

            var level3 = new Level
            {
                LevelName = "300 Level",
                CreationDate = DateTime.UtcNow.AddDays(-2)
            };

            context.Levels.AddRange(level1, level2, level3);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var levelsList = result.ToList();
            Assert.Equal(3, levelsList.Count);
            Assert.Equal(level1.Id, levelsList[0].Id);
            Assert.Equal(level2.Id, levelsList[1].Id);
            Assert.Equal(level3.Id, levelsList[2].Id);
        }

        [Fact]
        public async Task AddAsync_WithValidLevel_AddsLevelAndReturnsWithId()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level = new Level
            {
                LevelName = "400 Level",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(level);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("400 Level", result.LevelName);

            var savedLevel = await context.Levels.FindAsync(result.Id);
            Assert.NotNull(savedLevel);
            Assert.Equal("400 Level", savedLevel.LevelName);
        }

        [Fact]
        public async Task AddAsync_WithDefaultCreationDate_SetsCreationDateToUtcNow()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level = new Level
            {
                LevelName = "500 Level"
                // CreationDate not set (default value)
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await repository.AddAsync(level);

            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.CreationDate >= beforeAdd);
            Assert.True(result.CreationDate <= afterAdd);
        }

        [Fact]
        public async Task AddAsync_WithExistingCreationDate_PreservesCreationDate()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var specificDate = new DateTime(2023, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var level = new Level
            {
                LevelName = "600 Level",
                CreationDate = specificDate
            };

            // Act
            var result = await repository.AddAsync(level);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(specificDate, result.CreationDate);
        }

        [Fact]
        public async Task AddAsync_WithNullLevel_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithValidLevel_UpdatesLevelAndReturns()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = DateTime.UtcNow.AddDays(-5);
            var level = new Level
            {
                LevelName = "Original Level",
                CreationDate = originalDate
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            var updatedLevel = new Level
            {
                Id = level.Id,
                LevelName = "Updated Level",
                CreationDate = DateTime.UtcNow // This should not be updated
            };

            // Act
            var result = await repository.UpdateAsync(updatedLevel);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(level.Id, result.Id);
            Assert.Equal("Updated Level", result.LevelName);
            Assert.Equal(originalDate, result.CreationDate, TimeSpan.FromSeconds(1));

            var savedLevel = await context.Levels.FindAsync(level.Id);
            Assert.NotNull(savedLevel);
            Assert.Equal("Updated Level", savedLevel.LevelName);
            Assert.Equal(originalDate, savedLevel.CreationDate, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task UpdateAsync_WithNullLevel_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentLevel_ThrowsInvalidOperationException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var nonExistentLevel = new Level
            {
                Id = 999,
                LevelName = "Non-existent Level",
                CreationDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => repository.UpdateAsync(nonExistentLevel));
            Assert.Contains("Level with ID 999 not found", exception.Message);
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesLevelAndReturnsTrue()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "To Be Deleted",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.DeleteAsync(level.Id);

            // Assert
            Assert.True(result);

            var deletedLevel = await context.Levels.FindAsync(level.Id);
            Assert.Null(deletedLevel);
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new LevelRepository(null));
        }

        [Fact]
        public async Task GetByIdAsync_UsesAsNoTracking_DoesNotTrackEntity()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "Test Level",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetByIdAsync(level.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntities = context.ChangeTracker.Entries<Level>().ToList();
            Assert.DoesNotContain(trackedEntities, e => e.Entity.Id == result.Id && e.State != EntityState.Detached);
        }

        [Fact]
        public async Task GetAllAsync_UsesAsNoTracking_DoesNotTrackEntities()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level1 = new Level { LevelName = "Level 1", CreationDate = DateTime.UtcNow };
            var level2 = new Level { LevelName = "Level 2", CreationDate = DateTime.UtcNow };

            context.Levels.AddRange(level1, level2);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Level>()
                .Where(e => e.State != EntityState.Detached)
                .ToList();
            Assert.Empty(trackedEntities);
        }

        [Fact]
        public async Task AddAsync_MultipleLevels_AssignsUniqueIds()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level1 = new Level { LevelName = "Level A", CreationDate = DateTime.UtcNow };
            var level2 = new Level { LevelName = "Level B", CreationDate = DateTime.UtcNow };
            var level3 = new Level { LevelName = "Level C", CreationDate = DateTime.UtcNow };

            // Act
            var result1 = await repository.AddAsync(level1);
            var result2 = await repository.AddAsync(level2);
            var result3 = await repository.AddAsync(level3);

            // Assert
            Assert.True(result1.Id > 0);
            Assert.True(result2.Id > 0);
            Assert.True(result3.Id > 0);
            Assert.NotEqual(result1.Id, result2.Id);
            Assert.NotEqual(result2.Id, result3.Id);
            Assert.NotEqual(result1.Id, result3.Id);
        }

        [Fact]
        public async Task UpdateAsync_OnlyUpdatesLevelName_PreservesOtherProperties()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = new DateTime(2022, 6, 15, 8, 30, 0, DateTimeKind.Utc);
            var level = new Level
            {
                LevelName = "Original Name",
                CreationDate = originalDate
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var originalId = level.Id;

            var repository = new LevelRepository(context);

            var updateModel = new Level
            {
                Id = originalId,
                LevelName = "New Name",
                CreationDate = DateTime.UtcNow.AddYears(1) // Attempt to change creation date
            };

            // Act
            var result = await repository.UpdateAsync(updateModel);

            // Assert
            Assert.Equal(originalId, result.Id);
            Assert.Equal("New Name", result.LevelName);
            Assert.Equal(originalDate, result.CreationDate);
        }

        [Fact]
        public async Task DeleteAsync_WithMultipleLevels_DeletesOnlySpecifiedLevel()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level1 = new Level { LevelName = "Level 1", CreationDate = DateTime.UtcNow };
            var level2 = new Level { LevelName = "Level 2", CreationDate = DateTime.UtcNow };
            var level3 = new Level { LevelName = "Level 3", CreationDate = DateTime.UtcNow };

            context.Levels.AddRange(level1, level2, level3);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.DeleteAsync(level2.Id);

            // Assert
            Assert.True(result);

            var remainingLevels = await context.Levels.ToListAsync();
            Assert.Equal(2, remainingLevels.Count);
            Assert.Contains(remainingLevels, l => l.Id == level1.Id);
            Assert.Contains(remainingLevels, l => l.Id == level3.Id);
            Assert.DoesNotContain(remainingLevels, l => l.Id == level2.Id);
        }
    }
}
