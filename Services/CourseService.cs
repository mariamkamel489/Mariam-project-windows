using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>
    /// Course service implementation with eager loading.
    /// </summary>
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
            => await _context.Courses.OrderBy(c => c.Name).ToListAsync();

        public async Task<IEnumerable<Course>> GetAllWithDetailsAsync()
            => await _context.Courses
                .Include(c => c.Department)
                .OrderBy(c => c.Name)
                .ToListAsync();

        public async Task<Course?> GetByIdAsync(int id)
            => await _context.Courses.FindAsync(id);

        public async Task<Course?> GetWithDetailsAsync(int id)
            => await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .Include(c => c.CourseResults)
                    .ThenInclude(cr => cr.Trainee)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task CreateAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Courses.AnyAsync(c => c.Id == id);

        public async Task<int> GetTotalCountAsync()
            => await _context.Courses.CountAsync();
    }
}
