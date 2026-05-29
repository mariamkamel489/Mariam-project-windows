using TrainingCenterMVC.Models;
using TrainingCenterMVC.ViewModels;

namespace TrainingCenterMVC.Services
{
    /// <summary>Service interface for Instructor operations.</summary>
    public interface IInstructorService
    {
        Task<IEnumerable<Instructor>> GetAllAsync();
        Task<IEnumerable<Instructor>> GetAllWithDetailsAsync();
        Task<Instructor?> GetByIdAsync(int id);
        Task<Instructor?> GetWithDetailsAsync(int id);
        Task CreateAsync(Instructor instructor);
        Task UpdateAsync(Instructor instructor);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}
