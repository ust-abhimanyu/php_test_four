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
    /// Repository implementation for Course entity operations
    /// </summary>
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the CourseRepository class
        /// </summary>
        /// <param name="context">The database context</param>
        public CourseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a course by its unique identifier
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <returns>The course entity if found, null otherwise</returns>
        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all courses from the system
        /// </summary>
        /// <returns>A collection of all courses</returns>
        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        /// <summary>
        /// Adds a new course to the system
        /// </summary>
        /// <param name="course">The course entity to add</param>
        /// <returns>The added course entity with generated identifier</returns>
        public async Task<Course> AddAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;
        }

        /// <summary>
        /// Updates an existing course in the system
        /// </summary>
        /// <param name="course">The course entity with updated information</param>
        /// <returns>The updated course entity</returns>
        public async Task<Course> UpdateAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }

        /// <summary>
        /// Deletes a course from the system
        /// </summary>
        /// <param name="id">The identifier of the course to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
