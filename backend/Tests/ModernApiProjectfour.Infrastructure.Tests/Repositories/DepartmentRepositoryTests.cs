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
    public class DepartmentRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsDepartment()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var department = new Department
            {
                DepartmentName = "Computer Science",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(department.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(department.Id, result.Id);
            Assert.Equal("Computer Science", result.DepartmentName);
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

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_WithNoDepartments_ReturnsEmptyCollection()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleDepartments_ReturnsAllDepartmentsOrderedByName()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var departments = new List<Department>
            {
                new Department { DepartmentName = "Mathematics", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Computer Science", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Physics", CreationDate = DateTime.UtcNow }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var departmentList = result.ToList();
            Assert.Equal(3, departmentList.Count);
            Assert.Equal("Computer Science", departmentList[0].DepartmentName);
            Assert.Equal("Mathematics", departmentList[1].DepartmentName);
            Assert.Equal("Physics", departmentList[2].DepartmentName);
        }

        [Fact]
        public async Task AddAsync_WithValidDepartment_AddsDepartmentAndReturnsWithId()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            var department = new Department
            {
                DepartmentName = "Engineering",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(department);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Engineering", result.DepartmentName);

            var savedDepartment = await context.Departments.FindAsync(result.Id);
            Assert.NotNull(savedDepartment);
            Assert.Equal("Engineering", savedDepartment.DepartmentName);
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

            var repository = new DepartmentRepository(context);

            var department = new Department
            {
                DepartmentName = "Biology"
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await repository.AddAsync(department);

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

            var repository = new DepartmentRepository(context);

            var specificDate = new DateTime(2023, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var department = new Department
            {
                DepartmentName = "Chemistry",
                CreationDate = specificDate
            };

            // Act
            var result = await repository.AddAsync(department);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(specificDate, result.CreationDate);
        }

        [Fact]
        public async Task AddAsync_WithNullDepartment_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithValidDepartment_UpdatesDepartmentName()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var department = new Department
            {
                DepartmentName = "Old Name",
                CreationDate = originalDate
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            department.DepartmentName = "Updated Name";

            // Act
            var result = await repository.UpdateAsync(department);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Name", result.DepartmentName);
            Assert.Equal(originalDate, result.CreationDate);

            var updatedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.NotNull(updatedDepartment);
            Assert.Equal("Updated Name", updatedDepartment.DepartmentName);
            Assert.Equal(originalDate, updatedDepartment.CreationDate);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentDepartment_ThrowsInvalidOperationException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            var department = new Department
            {
                Id = 999,
                DepartmentName = "Non-existent",
                CreationDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(department));
            Assert.Contains("Department with ID 999 not found", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithNullDepartment_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesDepartmentAndReturnsTrue()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var department = new Department
            {
                DepartmentName = "To Be Deleted",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.DeleteAsync(department.Id);

            // Assert
            Assert.True(result);

            var deletedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.Null(deletedDepartment);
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

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new DepartmentRepository(null));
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

            var department = new Department
            {
                DepartmentName = "Test Department",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(department.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntities = context.ChangeTracker.Entries<Department>().ToList();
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

            var departments = new List<Department>
            {
                new Department { DepartmentName = "Department 1", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Department 2", CreationDate = DateTime.UtcNow }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Department>().Where(e => e.State != EntityState.Detached).ToList();
            Assert.Empty(trackedEntities);
        }

        [Fact]
        public async Task UpdateAsync_DoesNotUpdateCreationDate()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var department = new Department
            {
                DepartmentName = "Original",
                CreationDate = originalDate
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            var updatedDepartment = new Department
            {
                Id = department.Id,
                DepartmentName = "Updated",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.UpdateAsync(updatedDepartment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(originalDate, result.CreationDate);
            Assert.NotEqual(updatedDepartment.CreationDate, result.CreationDate);
        }
    }
}