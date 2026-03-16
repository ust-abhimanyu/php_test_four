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
    public class StudentRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidRegno_ReturnsStudent()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow,
                UpdationDate = null
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync("REG001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
            Assert.Equal("Computer Science", result.Department);
            Assert.Equal(3.5m, result.Cgpa);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidRegno_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync("NONEXISTENT");

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithNullRegno_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(null);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithEmptyRegno_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(string.Empty);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithWhitespaceRegno_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync("   ");

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoStudents_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleStudents_ReturnsAllStudentsOrderedByRegno()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = "REG003",
                    StudentPhoto = "photo3.jpg",
                    Password = "password3",
                    StudentName = "Charlie Brown",
                    Pincode = "54321",
                    Session = "2023-2024",
                    Department = "Mathematics",
                    Semester = "Spring",
                    Cgpa = 3.2m,
                    Creationdate = DateTime.UtcNow
                },
                new Student
                {
                    StudentRegno = "REG001",
                    StudentPhoto = "photo1.jpg",
                    Password = "password1",
                    StudentName = "Alice Smith",
                    Pincode = "12345",
                    Session = "2023-2024",
                    Department = "Computer Science",
                    Semester = "Fall",
                    Cgpa = 3.8m,
                    Creationdate = DateTime.UtcNow
                },
                new Student
                {
                    StudentRegno = "REG002",
                    StudentPhoto = "photo2.jpg",
                    Password = "password2",
                    StudentName = "Bob Johnson",
                    Pincode = "67890",
                    Session = "2023-2024",
                    Department = "Physics",
                    Semester = "Fall",
                    Cgpa = 3.5m,
                    Creationdate = DateTime.UtcNow
                }
            };

            context.Students.AddRange(students);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var studentList = result.ToList();
            Assert.Equal(3, studentList.Count);
            Assert.Equal("REG001", studentList[0].StudentRegno);
            Assert.Equal("REG002", studentList[1].StudentRegno);
            Assert.Equal("REG003", studentList[2].StudentRegno);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidStudent_AddsStudentSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(student);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);

            var savedStudent = await context.Students.FindAsync("REG001");
            Assert.NotNull(savedStudent);
            Assert.Equal("John Doe", savedStudent.StudentName);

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

            var repository = new StudentRepository(context);

            var beforeAdd = DateTime.UtcNow;

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m
            };

            // Act
            var result = await repository.AddAsync(student);
            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Creationdate >= beforeAdd);
            Assert.True(result.Creationdate <= afterAdd);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullStudent_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidStudent_UpdatesStudentSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            var updatedStudent = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo2.jpg",
                Password = "newpassword",
                StudentName = "John Updated",
                Pincode = "54321",
                Session = "2024-2025",
                Department = "Software Engineering",
                Semester = "Spring",
                Cgpa = 3.8m
            };

            // Act
            var result = await repository.UpdateAsync(updatedStudent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal("John Updated", result.StudentName);
            Assert.Equal("photo2.jpg", result.StudentPhoto);
            Assert.Equal("newpassword", result.Password);
            Assert.Equal("54321", result.Pincode);
            Assert.Equal("2024-2025", result.Session);
            Assert.Equal("Software Engineering", result.Department);
            Assert.Equal("Spring", result.Semester);
            Assert.Equal(3.8m, result.Cgpa);
            Assert.NotNull(result.UpdationDate);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentStudent_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            var student = new Student
            {
                StudentRegno = "NONEXISTENT",
                StudentPhoto = "photo.jpg",
                Password = "password",
                StudentName = "Test Student",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(student));
            Assert.Contains("NONEXISTENT", exception.Message);
            Assert.Contains("not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullStudent_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_SetsUpdationDateToCurrentDateTime()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            var updatedStudent = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo2.jpg",
                Password = "newpassword",
                StudentName = "John Updated",
                Pincode = "54321",
                Session = "2024-2025",
                Department = "Software Engineering",
                Semester = "Spring",
                Cgpa = 3.8m
            };

            // Act
            var result = await repository.UpdateAsync(updatedStudent);

            // Assert
            Assert.NotNull(result.UpdationDate);
            Assert.NotEmpty(result.UpdationDate);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidRegno_DeletesStudentAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.DeleteAsync("REG001");

            // Assert
            Assert.True(result);

            var deletedStudent = await context.Students.FindAsync("REG001");
            Assert.Null(deletedStudent);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentRegno_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.DeleteAsync("NONEXISTENT");

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithNullRegno_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.DeleteAsync(null);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithEmptyRegno_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.DeleteAsync(string.Empty);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithWhitespaceRegno_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.DeleteAsync("   ");

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new StudentRepository(null));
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

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync("REG001");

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

            var student = new Student
            {
                StudentRegno = "REG001",
                StudentPhoto = "photo1.jpg",
                Password = "password123",
                StudentName = "John Doe",
                Pincode = "12345",
                Session = "2023-2024",
                Department = "Computer Science",
                Semester = "Fall",
                Cgpa = 3.5m,
                Creationdate = DateTime.UtcNow
            };

            context.Students.Add(student);
            await context.SaveChangesAsync();

            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var studentList = result.ToList();
            Assert.Single(studentList);
            var entry = context.Entry(studentList[0]);
            Assert.Equal(EntityState.Detached, entry.State);

            connection.Close();
        }
    }
}