using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>
    /// Department service implementation using EF Core directly.
    /// </summary>
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
            => await _context.Departments.OrderBy(d => d.Name).ToListAsync();

        public async Task<Department?> GetByIdAsync(int id)
            => await _context.Departments.FindAsync(id);

        public async Task<Department?> GetWithDetailsAsync(int id)
            => await _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Trainees)
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task CreateAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Departments.AnyAsync(d => d.Id == id);

        public async Task<int> GetTotalCountAsync()
            => await _context.Departments.CountAsync();
    }
}
