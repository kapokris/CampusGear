using CampusGear.Web.Models;
using CampusGear.Web.Services;
using CampusGear.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusGear.Web.Controllers
{
    // Only Staff and Admin can open these pages.
    // The controller depends on IMaintenanceApiService, not on HttpClient.
    [Authorize(Roles = "Staff,Admin")]
    public class MaintenanceController : Controller
    {
        private readonly IMaintenanceApiService _maintenanceService;

        public MaintenanceController(IMaintenanceApiService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        // GET: /Maintenance
        public async Task<IActionResult> Index()
        {
            List<MaintenanceRecordDto> records;

            try
            {
                records = await _maintenanceService.GetAllAsync();
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Unable to load maintenance records. Please try again later.";
                records = new List<MaintenanceRecordDto>();
            }

            return View(records);
        }

        // GET: /Maintenance/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new MaintenanceFormViewModel();
            await FillEquipmentList(vm);
            return View(vm);
        }

        // POST: /Maintenance/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await FillEquipmentList(vm);
                return View(vm);
            }

            var result = await _maintenanceService.CreateAsync(vm.EquipmentId, vm.Description);

            if (result.Success)
            {
                TempData["Message"] = "Maintenance record created.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "The record could not be created.");
            await FillEquipmentList(vm);
            return View(vm);
        }

        // GET: /Maintenance/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _maintenanceService.GetByIdAsync(id);

            if (record == null)
                return NotFound();

            var vm = new MaintenanceFormViewModel
            {
                MaintenanceRecordId = record.MaintenanceRecordId,
                EquipmentId = record.EquipmentId,
                EquipmentName = record.EquipmentName,
                Description = record.Description
            };

            return View(vm);
        }

        // POST: /Maintenance/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaintenanceFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var result = await _maintenanceService.UpdateAsync(id, vm.Description);

            if (result.IsNotFound)
                return NotFound();

            if (result.Success)
            {
                TempData["Message"] = "Maintenance record updated.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "The record could not be updated.");
            return View(vm);
        }

        // POST: /Maintenance/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var result = await _maintenanceService.CompleteAsync(id);

            if (result.IsNotFound)
                return NotFound();

            if (result.Success)
                TempData["Message"] = "Maintenance #" + id + " completed. The item is available again.";
            else
                TempData["Error"] = result.ErrorMessage ?? "The record could not be completed.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Maintenance/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _maintenanceService.DeleteAsync(id);

            if (result.IsNotFound)
                return NotFound();

            if (result.Success)
                TempData["Message"] = "Maintenance record deleted.";
            else
                TempData["Error"] = result.ErrorMessage ?? "The record could not be deleted.";

            return RedirectToAction(nameof(Index));
        }

        // Fills the equipment dropdown on the Create page
        private async Task FillEquipmentList(MaintenanceFormViewModel vm)
        {
            List<EquipmentDto> equipment;

            try
            {
                equipment = await _maintenanceService.GetEquipmentAsync() ?? new List<EquipmentDto>();
            }
            catch (HttpRequestException)
            {
                equipment = new List<EquipmentDto>();
                ModelState.AddModelError(string.Empty, "Unable to load the equipment list.");
            }

            vm.Equipment = equipment
                .Select(e => new SelectListItem
                {
                    Value = e.EquipmentId.ToString(),
                    Text = e.EquipmentName
                })
                .ToList();
        }
    }
}
