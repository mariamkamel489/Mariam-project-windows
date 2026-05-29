using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingCenterMVC.Models;
using TrainingCenterMVC.Services;

namespace TrainingCenterMVC.Controllers
{
    /// <summary>
    /// Full CRUD controller for CourseResult management.
    /// </summary>
    public class CourseResultController : Controller
    {
        private readonly ICourseResultService _courseResultService;
        private readonly ICourseService _courseService;
        private readonly ITraineeService _traineeService;
        private readonly ILogger<CourseResultController> _logger;

        public CourseResultController(
            ICourseResultService courseResultService,
            ICourseService courseService,
            ITraineeService traineeService,
            ILogger<CourseResultController> logger)
        {
            _courseResultService = courseResultService;
            _courseService = courseService;
            _traineeService = traineeService;
            _logger = logger;
        }

        // GET: CourseResult
        public async Task<IActionResult> Index()
        {
            var results = await _courseResultService.GetAllWithDetailsAsync();
            return View(results);
        }

        // GET: CourseResult/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var result = await _courseResultService.GetWithDetailsAsync(id);
            if (result == null)
            {
                TempData["Error"] = "Course result not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        // GET: CourseResult/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new CourseResult());
        }

        // POST: CourseResult/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseResult courseResult)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(courseResult);
            }

            // Check for duplicate result
            if (await _courseResultService.ResultExistsAsync(courseResult.CourseId, courseResult.TraineeId))
            {
                ModelState.AddModelError("", "A result for this trainee in this course already exists.");
                await PopulateDropdownsAsync();
                return View(courseResult);
            }

            try
            {
                await _courseResultService.CreateAsync(courseResult);
                TempData["Success"] = "Course result added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course result.");
                ModelState.AddModelError("", "An error occurred while saving.");
                await PopulateDropdownsAsync();
                return View(courseResult);
            }
        }

        // GET: CourseResult/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _courseResultService.GetByIdAsync(id);
            if (result == null)
            {
                TempData["Error"] = "Course result not found.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdownsAsync(result.CourseId, result.TraineeId);
            return View(result);
        }

        // POST: CourseResult/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseResult courseResult)
        {
            if (id != courseResult.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(courseResult.CourseId, courseResult.TraineeId);
                return View(courseResult);
            }

            // Duplicate check (exclude current record)
            if (await _courseResultService.ResultExistsAsync(courseResult.CourseId, courseResult.TraineeId, id))
            {
                ModelState.AddModelError("", "A result for this trainee in this course already exists.");
                await PopulateDropdownsAsync(courseResult.CourseId, courseResult.TraineeId);
                return View(courseResult);
            }

            try
            {
                await _courseResultService.UpdateAsync(courseResult);
                TempData["Success"] = "Course result updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course result {Id}.", id);
                ModelState.AddModelError("", "An error occurred while updating.");
                await PopulateDropdownsAsync(courseResult.CourseId, courseResult.TraineeId);
                return View(courseResult);
            }
        }

        // GET: CourseResult/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _courseResultService.GetWithDetailsAsync(id);
            if (result == null)
            {
                TempData["Error"] = "Course result not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        // POST: CourseResult/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _courseResultService.DeleteAsync(id);
                TempData["Success"] = "Course result deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course result {Id}.", id);
                TempData["Error"] = "An error occurred while deleting.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedCourseId = null, int? selectedTraineeId = null)
        {
            var courses = await _courseService.GetAllWithDetailsAsync();
            var trainees = await _traineeService.GetAllAsync();

            // Display course with department for clarity
            ViewBag.Courses = new SelectList(
                courses.Select(c => new { c.Id, Name = $"{c.Name} ({c.Department?.Name})" }),
                "Id", "Name", selectedCourseId);

            ViewBag.Trainees = new SelectList(trainees, "Id", "Name", selectedTraineeId);
        }
    }
}
