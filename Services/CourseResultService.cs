using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>
    /// CourseResult service implementation.
    /// </summary>
    public class CourseResultService : ICourseResultService
    {
        private readonly ApplicationDbContext _context;

        public CourseResultService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseResult>> GetAllAsync()
            => await _context.CourseResults.ToListAsync();

        public async Task<IEnumerable<CourseResult>> GetAllWithDetailsAsync()
            => await _context.CourseResults
                .Include(cr => cr.Course)
                    .ThenInclude(c => c!.Department)
                .Include(cr => cr.Trainee)
                .OrderBy(cr => cr.Course!.Name)
                .ThenBy(cr => cr.Trainee!.Name)
                .ToListAsync();

        public async Task<CourseResult?> GetByIdAsync(int id)
            => await _context.CourseResults.FindAsync(id);

        public async Task<CourseResult?> GetWithDetailsAsync(int id)
            => await _context.CourseResults
                .Include(cr => cr.Course)
                    .ThenInclude(c => c!.Department)
                .Include(cr => cr.Trainee)
                .FirstOrDefaultAsync(cr => cr.Id == id);

        public async Task CreateAsync(CourseResult courseResult)
        {
            _context.CourseResults.Add(courseResult);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CourseResult courseResult)
        {
            _context.CourseResults.Update(courseResult);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var result = await _context.CourseResults.FindAsync(id);
            if (result != null)
            {
                _context.CourseResults.Remove(result);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.CourseResults.AnyAsync(cr => cr.Id == id);

        public async Task<bool> ResultExistsAsync(int courseId, int traineeId, int excludeId = 0)
            => await _context.CourseResults.AnyAsync(cr =>
                cr.CourseId == courseId &&
                cr.TraineeId == traineeId &&
                cr.Id != excludeId);
    }
}
