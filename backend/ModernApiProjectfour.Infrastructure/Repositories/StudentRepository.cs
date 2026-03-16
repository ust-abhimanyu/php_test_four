using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Domain.Repositories;
using ModernApiProjectfour.Infrastructure.Data;

namespace ModernApiProjectfour.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Student entity operations.
    /// Provides asynchronous CRUD operations using Entity Framework Core.
    /// </summary>
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the StudentRepository class.
        /// </summary>
        /// <param name="context">The database context for student operations.</param>
        public StudentRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a student by their registration number.
        /// </summary>
        /// <param name="studentRegno">The unique student registration number.</param>
        /// <returns>The student entity if found; otherwise, null.</returns>
        public async Task<Student?> GetByIdAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return null;
            }

            return await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
        }

        /// <summary>
        /// Retrieves all students from the database.
        /// </summary>
        /// <returns>A collection of all student entities.</returns>
        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.StudentRegno)
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new student to the database.
        /// </summary>
        /// <param name="student">The student entity to add.</param>
        /// <returns>The added student entity with any generated values.</returns>
        public async Task<Student> AddAsync(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            // Set creation date if not already set
            if (student.Creationdate == default)
            {
                student.Creationdate = DateTime.UtcNow;
            }

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        /// <summary>
        /// Updates an existing student in the database.
        /// </summary>
        /// <param name="student">The student entity with updated values.</param>
        /// <returns>The updated student entity.</returns>
        public async Task<Student> UpdateAsync(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == student.StudentRegno);

            if (existingStudent == null)
            {
                throw new InvalidOperationException($"Student with registration number {student.StudentRegno} not found.");
            }

            // Update properties
            existingStudent.StudentPhoto = student.StudentPhoto;
            existingStudent.Password = student.Password;
            existingStudent.StudentName = student.StudentName;
            existingStudent.Pincode = student.Pincode;
            existingStudent.Session = student.Session;
            existingStudent.Department = student.Department;
            existingStudent.Semester = student.Semester;
            existingStudent.Cgpa = student.Cgpa;
            existingStudent.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Students.Update(existingStudent);
            await _context.SaveChangesAsync();

            return existingStudent;
        }

        /// <summary>
        /// Deletes a student from the database by their registration number.
        /// </summary>
        /// <param name="studentRegno">The unique student registration number.</param>
        /// <returns>True if the student was deleted; otherwise, false.</returns>
        public async Task<bool> DeleteAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return false;
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}