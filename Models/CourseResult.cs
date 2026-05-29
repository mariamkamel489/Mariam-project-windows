using System.ComponentModel.DataAnnotations;

namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Represents the result of a trainee in a specific course.
    /// </summary>
    public class CourseResult
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Degree is required.")]
        [Range(0, 100, ErrorMessage = "Degree must be between 0 and 100.")]
        [Display(Name = "Achieved Degree")]
        public int Degree { get; set; }

        // Foreign keys
        [Required(ErrorMessage = "Course is required.")]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Trainee is required.")]
        [Display(Name = "Trainee")]
        public int TraineeId { get; set; }

        // Navigation properties
        public virtual Course? Course { get; set; }
        public virtual Trainee? Trainee { get; set; }
    }
}
