using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>Service interface for Course operations.</summary>
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<IEnumerable<Course>> GetAllWithDetailsAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course?> GetWithDetailsAsync(int id);
        Task CreateAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}
