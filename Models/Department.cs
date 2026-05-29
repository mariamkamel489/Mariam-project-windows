using System.ComponentModel.DataAnnotations;

namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Represents a department within the training center.
    /// </summary>
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Manager name is required.")]
        [StringLength(100, ErrorMessage = "Manager name cannot exceed 100 characters.")]
        [Display(Name = "Manager")]
        public string Manager { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
