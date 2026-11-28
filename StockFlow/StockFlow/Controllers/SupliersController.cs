using Microsoft.AspNetCore.Mvc;
using StockFlow.Models;
using StockFlow.Services;
using Microsoft.AspNetCore.Authorization;
namespace StockFlow.Controllers
{
        [Authorize]
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public async Task<IActionResult> Index()
        {
            var suppliers = await _supplierService.GetAllAsync();
            return View(suppliers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CompanyName,ContactPerson,Email,PhoneNumber,Address")] Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                await _supplierService.CreateAsync(supplier);

                TempData["SuccessMessage"] = "Supplier created successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var supplier = await _supplierService.GetByIdAsync(id.Value);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,CompanyName,ContactPerson,Email,PhoneNumber,Address")] Supplier supplier)
        {
            if (id != supplier.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var updated = await _supplierService.UpdateAsync(id, supplier);

                if (!updated)
                    return NotFound();

                TempData["SuccessMessage"] = "Supplier updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var supplier = await _supplierService.GetByIdAsync(id.Value);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _supplierService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["ErrorMessage"] =
                    "This supplier cannot be deleted because it does not exist or has associated deliveries.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Supplier deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
