using System.ComponentModel.DataAnnotations;

namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Represents a training course offered by a department.
    /// </summary>
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Degree is required.")]
        [Range(0, 100, ErrorMessage = "Degree must be between 0 and 100.")]
        [Display(Name = "Total Degree")]
        public int Degree { get; set; }

        [Required(ErrorMessage = "Minimum degree is required.")]
        [Range(0, 100, ErrorMessage = "Minimum degree must be between 0 and 100.")]
        [Display(Name = "Minimum Pass Degree")]
        public int MinDegree { get; set; }

        [Required(ErrorMessage = "Hours are required.")]
        [Range(1, 1000, ErrorMessage = "Hours must be between 1 and 1000.")]
        [Display(Name = "Credit Hours")]
        public int Hours { get; set; }

        // Foreign key
        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<CourseResult> CourseResults { get; set; } = new List<CourseResult>();
    }
}
