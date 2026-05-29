using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>Service interface for Trainee operations.</summary>
    public interface ITraineeService
    {
        Task<IEnumerable<Trainee>> GetAllAsync();
        Task<IEnumerable<Trainee>> GetAllWithDetailsAsync();
        Task<Trainee?> GetByIdAsync(int id);
        Task<Trainee?> GetWithDetailsAsync(int id);
        Task CreateAsync(Trainee trainee);
        Task UpdateAsync(Trainee trainee);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}
