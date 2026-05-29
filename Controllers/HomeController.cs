using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Data;
using TrainingCenterMVC.Services;
using TrainingCenterMVC.ViewModels;
using System.Diagnostics;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Controllers
{
    /// <summary>
    /// Handles the dashboard homepage and error page.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly IInstructorService _instructorService;
        private readonly ITraineeService _traineeService;
        private readonly ICourseService _courseService;
        private readonly ICourseResultService _courseResultService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IDepartmentService departmentService,
            IInstructorService instructorService,
            ITraineeService traineeService,
            ICourseService courseService,
            ICourseResultService courseResultService,
            ApplicationDbContext context,
            ILogger<HomeController> logger)
        {
            _departmentService = departmentService;
            _instructorService = instructorService;
            _traineeService = traineeService;
            _courseService = courseService;
            _courseResultService = courseResultService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Renders the dashboard with aggregate statistics.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var deptStats = await _context.Departments
                .Select(d => new DepartmentStatViewModel
                {
                    DepartmentName = d.Name,
                    InstructorCount = d.Instructors.Count,
                    TraineeCount = d.Trainees.Count,
                    CourseCount = d.Courses.Count
                })
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalDepartments = await _departmentService.GetTotalCountAsync(),
                TotalInstructors = await _instructorService.GetTotalCountAsync(),
                TotalTrainees = await _traineeService.GetTotalCountAsync(),
                TotalCourses = await _courseService.GetTotalCountAsync(),
                TotalCourseResults = await _context.CourseResults.CountAsync(),
                DepartmentStats = deptStats
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
