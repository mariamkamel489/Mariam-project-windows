using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingCenterMVC.Models;
using TrainingCenterMVC.Services;

namespace TrainingCenterMVC.Controllers
{
    /// <summary>
    /// Full CRUD controller for Course management.
    /// </summary>
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(
            ICourseService courseService,
            IDepartmentService departmentService,
            ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _departmentService = departmentService;
            _logger = logger;
        }

        // GET: Course
        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllWithDetailsAsync();
            return View(courses);
        }

        // GET: Course/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetWithDetailsAsync(id);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Course/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new Course());
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(course);
            }

            try
            {
                await _courseService.CreateAsync(course);
                TempData["Success"] = $"Course '{course.Name}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course.");
                ModelState.AddModelError("", "An error occurred while saving.");
                await PopulateDropdownsAsync();
                return View(course);
            }
        }

        // GET: Course/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdownsAsync(course.DepartmentId);
            return View(course);
        }

        // POST: Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(course.DepartmentId);
                return View(course);
            }

            try
            {
                await _courseService.UpdateAsync(course);
                TempData["Success"] = $"Course '{course.Name}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course {Id}.", id);
                ModelState.AddModelError("", "An error occurred while updating.");
                await PopulateDropdownsAsync(course.DepartmentId);
                return View(course);
            }
        }

        // GET: Course/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseService.GetWithDetailsAsync(id);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _courseService.DeleteAsync(id);
                TempData["Success"] = "Course deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course {Id}.", id);
                TempData["Error"] = "Cannot delete this course because it has related records.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedDeptId = null)
        {
            var departments = await _departmentService.GetAllAsync();
            ViewBag.Departments = new SelectList(departments, "Id", "Name", selectedDeptId);
        }
    }
}
