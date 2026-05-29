using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>
    /// Instructor service implementation with eager loading of Department and Course.
    /// </summary>
    public class InstructorService : IInstructorService
    {
        private readonly ApplicationDbContext _context;

        public InstructorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Instructor>> GetAllAsync()
            => await _context.Instructors.OrderBy(i => i.Name).ToListAsync();

        public async Task<IEnumerable<Instructor>> GetAllWithDetailsAsync()
            => await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
                .OrderBy(i => i.Name)
                .ToListAsync();

        public async Task<Instructor?> GetByIdAsync(int id)
            => await _context.Instructors.FindAsync(id);

        public async Task<Instructor?> GetWithDetailsAsync(int id)
            => await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
                .FirstOrDefaultAsync(i => i.Id == id);

        public async Task CreateAsync(Instructor instructor)
        {
            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Instructors.AnyAsync(i => i.Id == id);

        public async Task<int> GetTotalCountAsync()
            => await _context.Instructors.CountAsync();
    }
}
