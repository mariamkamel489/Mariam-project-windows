using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingCenterMVC.Helpers;
using TrainingCenterMVC.Models;
using TrainingCenterMVC.Services;
using TrainingCenterMVC.ViewModels;

namespace TrainingCenterMVC.Controllers
{
    /// <summary>
    /// Full CRUD controller for Instructor management with image upload.
    /// </summary>
    public class InstructorController : Controller
    {
        private readonly IInstructorService _instructorService;
        private readonly IDepartmentService _departmentService;
        private readonly ICourseService _courseService;
        private readonly ImageUploadHelper _imageUploadHelper;
        private readonly ILogger<InstructorController> _logger;

        public InstructorController(
            IInstructorService instructorService,
            IDepartmentService departmentService,
            ICourseService courseService,
            ImageUploadHelper imageUploadHelper,
            ILogger<InstructorController> logger)
        {
            _instructorService = instructorService;
            _departmentService = departmentService;
            _courseService = courseService;
            _imageUploadHelper = imageUploadHelper;
            _logger = logger;
        }

        // GET: Instructor
        public async Task<IActionResult> Index()
        {
            var instructors = await _instructorService.GetAllWithDetailsAsync();
            return View(instructors);
        }

        // GET: Instructor/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var instructor = await _instructorService.GetWithDetailsAsync(id);
            if (instructor == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(instructor);
        }

        // GET: Instructor/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new InstructorViewModel());
        }

        // POST: Instructor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InstructorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(vm);
            }

            try
            {
                var imagePath = await _imageUploadHelper.SaveImageAsync(vm.ImageFile, "instructors");

                var instructor = new Instructor
                {
                    Name = vm.Name,
                    Salary = vm.Salary,
                    Address = vm.Address,
                    DepartmentId = vm.DepartmentId,
                    CourseId = vm.CourseId,
                    ImagePath = imagePath
                };

                await _instructorService.CreateAsync(instructor);
                TempData["Success"] = $"Instructor '{instructor.Name}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating instructor.");
                ModelState.AddModelError("", "An error occurred while saving.");
            }

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // GET: Instructor/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var instructor = await _instructorService.GetByIdAsync(id);
            if (instructor == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new InstructorViewModel
            {
                Id = instructor.Id,
                Name = instructor.Name,
                Salary = instructor.Salary,
                Address = instructor.Address,
                DepartmentId = instructor.DepartmentId,
                CourseId = instructor.CourseId,
                ExistingImagePath = instructor.ImagePath
            };

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // POST: Instructor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InstructorViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(vm);
            }

            try
            {
                var instructor = await _instructorService.GetByIdAsync(id);
                if (instructor == null) return NotFound();

                // Handle image replacement
                if (vm.ImageFile != null)
                {
                    _imageUploadHelper.DeleteImage(instructor.ImagePath);
                    instructor.ImagePath = await _imageUploadHelper.SaveImageAsync(vm.ImageFile, "instructors");
                }

                instructor.Name = vm.Name;
                instructor.Salary = vm.Salary;
                instructor.Address = vm.Address;
                instructor.DepartmentId = vm.DepartmentId;
                instructor.CourseId = vm.CourseId;

                await _instructorService.UpdateAsync(instructor);
                TempData["Success"] = $"Instructor '{instructor.Name}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating instructor {Id}.", id);
                ModelState.AddModelError("", "An error occurred while updating.");
            }

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // GET: Instructor/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await _instructorService.GetWithDetailsAsync(id);
            if (instructor == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(instructor);
        }

        // POST: Instructor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var instructor = await _instructorService.GetByIdAsync(id);
                if (instructor != null)
                {
                    _imageUploadHelper.DeleteImage(instructor.ImagePath);
                    await _instructorService.DeleteAsync(id);
                    TempData["Success"] = "Instructor deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting instructor {Id}.", id);
                TempData["Error"] = "An error occurred while deleting.";
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Populates ViewBag dropdowns for Department and Course selects.</summary>
        private async Task PopulateDropdownsAsync(int? selectedDeptId = null, int? selectedCourseId = null)
        {
            var departments = await _departmentService.GetAllAsync();
            var courses = await _courseService.GetAllAsync();

            ViewBag.Departments = new SelectList(departments, "Id", "Name", selectedDeptId);
            ViewBag.Courses = new SelectList(courses, "Id", "Name", selectedCourseId);
        }
    }
}
