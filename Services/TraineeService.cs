using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>
    /// Trainee service implementation with eager loading of Department.
    /// </summary>
    public class TraineeService : ITraineeService
    {
        private readonly ApplicationDbContext _context;

        public TraineeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trainee>> GetAllAsync()
            => await _context.Trainees.OrderBy(t => t.Name).ToListAsync();

        public async Task<IEnumerable<Trainee>> GetAllWithDetailsAsync()
            => await _context.Trainees
                .Include(t => t.Department)
                .OrderBy(t => t.Name)
                .ToListAsync();

        public async Task<Trainee?> GetByIdAsync(int id)
            => await _context.Trainees.FindAsync(id);

        public async Task<Trainee?> GetWithDetailsAsync(int id)
            => await _context.Trainees
                .Include(t => t.Department)
                .Include(t => t.CourseResults)
                    .ThenInclude(cr => cr.Course)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task CreateAsync(Trainee trainee)
        {
            _context.Trainees.Add(trainee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Trainee trainee)
        {
            _context.Trainees.Update(trainee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee != null)
            {
                _context.Trainees.Remove(trainee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Trainees.AnyAsync(t => t.Id == id);

        public async Task<int> GetTotalCountAsync()
            => await _context.Trainees.CountAsync();
    }
}
