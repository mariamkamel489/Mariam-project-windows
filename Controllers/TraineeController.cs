using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingCenterMVC.Helpers;
using TrainingCenterMVC.Models;
using TrainingCenterMVC.Services;
using TrainingCenterMVC.ViewModels;

namespace TrainingCenterMVC.Controllers
{
    /// <summary>
    /// Full CRUD controller for Trainee management with image upload.
    /// </summary>
    public class TraineeController : Controller
    {
        private readonly ITraineeService _traineeService;
        private readonly IDepartmentService _departmentService;
        private readonly ImageUploadHelper _imageUploadHelper;
        private readonly ILogger<TraineeController> _logger;

        public TraineeController(
            ITraineeService traineeService,
            IDepartmentService departmentService,
            ImageUploadHelper imageUploadHelper,
            ILogger<TraineeController> logger)
        {
            _traineeService = traineeService;
            _departmentService = departmentService;
            _imageUploadHelper = imageUploadHelper;
            _logger = logger;
        }

        // GET: Trainee
        public async Task<IActionResult> Index()
        {
            var trainees = await _traineeService.GetAllWithDetailsAsync();
            return View(trainees);
        }

        // GET: Trainee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var trainee = await _traineeService.GetWithDetailsAsync(id);
            if (trainee == null)
            {
                TempData["Error"] = "Trainee not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainee);
        }

        // GET: Trainee/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new TraineeViewModel());
        }

        // POST: Trainee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TraineeViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(vm);
            }

            try
            {
                var imagePath = await _imageUploadHelper.SaveImageAsync(vm.ImageFile, "trainees");

                var trainee = new Trainee
                {
                    Name = vm.Name,
                    Address = vm.Address,
                    Grade = vm.Grade,
                    DepartmentId = vm.DepartmentId,
                    ImagePath = imagePath
                };

                await _traineeService.CreateAsync(trainee);
                TempData["Success"] = $"Trainee '{trainee.Name}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating trainee.");
                ModelState.AddModelError("", "An error occurred while saving.");
            }

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // GET: Trainee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var trainee = await _traineeService.GetByIdAsync(id);
            if (trainee == null)
            {
                TempData["Error"] = "Trainee not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new TraineeViewModel
            {
                Id = trainee.Id,
                Name = trainee.Name,
                Address = trainee.Address,
                Grade = trainee.Grade,
                DepartmentId = trainee.DepartmentId,
                ExistingImagePath = trainee.ImagePath
            };

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // POST: Trainee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TraineeViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(vm);
            }

            try
            {
                var trainee = await _traineeService.GetByIdAsync(id);
                if (trainee == null) return NotFound();

                if (vm.ImageFile != null)
                {
                    _imageUploadHelper.DeleteImage(trainee.ImagePath);
                    trainee.ImagePath = await _imageUploadHelper.SaveImageAsync(vm.ImageFile, "trainees");
                }

                trainee.Name = vm.Name;
                trainee.Address = vm.Address;
                trainee.Grade = vm.Grade;
                trainee.DepartmentId = vm.DepartmentId;

                await _traineeService.UpdateAsync(trainee);
                TempData["Success"] = $"Trainee '{trainee.Name}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating trainee {Id}.", id);
                ModelState.AddModelError("", "An error occurred while updating.");
            }

            await PopulateDropdownsAsync();
            return View(vm);
        }

        // GET: Trainee/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var trainee = await _traineeService.GetWithDetailsAsync(id);
            if (trainee == null)
            {
                TempData["Error"] = "Trainee not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainee);
        }

        // POST: Trainee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var trainee = await _traineeService.GetByIdAsync(id);
                if (trainee != null)
                {
                    _imageUploadHelper.DeleteImage(trainee.ImagePath);
                    await _traineeService.DeleteAsync(id);
                    TempData["Success"] = "Trainee deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting trainee {Id}.", id);
                TempData["Error"] = "An error occurred while deleting.";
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
