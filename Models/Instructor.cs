using System.ComponentModel.DataAnnotations;

namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Represents an instructor who teaches a course in a department.
    /// </summary>
    public class Instructor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Instructor name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Profile Image")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(0, 1_000_000, ErrorMessage = "Salary must be between 0 and 1,000,000.")]
        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        // Foreign keys
        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Display(Name = "Course")]
        public int? CourseId { get; set; }

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual Course? Course { get; set; }
    }
}
