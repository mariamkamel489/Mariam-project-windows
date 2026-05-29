using System.ComponentModel.DataAnnotations;

namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Represents a trainee enrolled in the training center.
    /// </summary>
    public class Trainee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Trainee name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Profile Image")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Grade is required.")]
        [StringLength(10, ErrorMessage = "Grade cannot exceed 10 characters.")]
        [Display(Name = "Grade")]
        public string Grade { get; set; } = string.Empty;

        // Foreign key
        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual ICollection<CourseResult> CourseResults { get; set; } = new List<CourseResult>();
    }
}
