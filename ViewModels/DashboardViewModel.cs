namespace TrainingCenterMVC.ViewModels
{
    /// <summary>
    /// View model for the dashboard homepage with aggregated statistics.
    /// </summary>
    public class DashboardViewModel
    {
        public int TotalDepartments { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalTrainees { get; set; }
        public int TotalCourses { get; set; }
        public int TotalCourseResults { get; set; }

        // Recent items for dashboard cards
        public IEnumerable<DepartmentStatViewModel> DepartmentStats { get; set; } = new List<DepartmentStatViewModel>();
    }

    public class DepartmentStatViewModel
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int InstructorCount { get; set; }
        public int TraineeCount { get; set; }
        public int CourseCount { get; set; }
    }
}
