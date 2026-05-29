using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TrainingCenterMVC.ViewModels
{
    /// <summary>
    /// View model for creating/editing an Instructor with image upload support.
    /// </summary>
    public class InstructorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Current Image")]
        public string? ExistingImagePath { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(0, 1_000_000)]
        [Display(Name = "Salary ($)")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200)]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Display(Name = "Course")]
        public int? CourseId { get; set; }
    }
}
