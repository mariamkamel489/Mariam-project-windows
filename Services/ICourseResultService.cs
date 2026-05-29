using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Services
{
    /// <summary>Service interface for CourseResult operations.</summary>
    public interface ICourseResultService
    {
        Task<IEnumerable<CourseResult>> GetAllAsync();
        Task<IEnumerable<CourseResult>> GetAllWithDetailsAsync();
        Task<CourseResult?> GetByIdAsync(int id);
        Task<CourseResult?> GetWithDetailsAsync(int id);
        Task CreateAsync(CourseResult courseResult);
        Task UpdateAsync(CourseResult courseResult);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ResultExistsAsync(int courseId, int traineeId, int excludeId = 0);
    }
}
