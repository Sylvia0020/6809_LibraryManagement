using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Services;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers
{
    public class LibraryBranchController : Controller
    {
        private readonly ILibraryBranchService _branchService;

        public LibraryBranchController(ILibraryBranchService branchService)
        {
            _branchService = branchService;
        }

        public async Task<IActionResult> Index()
        {
            var branches = await _branchService.GetAllAsync();
            return View(branches);
        }

        public async Task<IActionResult> Details(int id)
        {
            var branch = await _branchService.GetDetailsAsync(id);
            if (branch == null)
            {
                return NotFound();
            }

            return View(branch);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LibraryBranchId,BranchName")] LibraryBranch branch)
        {
            if (string.IsNullOrWhiteSpace(branch.BranchName))
            {
                ModelState.AddModelError("BranchName", "Branch name is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            await _branchService.CreateAsync(branch);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }

            return View(branch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LibraryBranchId,BranchName")] LibraryBranch branch)
        {
            if (id != branch.LibraryBranchId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(branch.BranchName))
            {
                ModelState.AddModelError("BranchName", "Branch name is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            var updated = await _branchService.UpdateAsync(branch);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }

            var hasReferences = await _branchService.IsReferencedAsync(id);
            if (hasReferences)
            {
                ViewBag.ReferenceError = "Cannot delete this branch because one or more books still reference it.";
            }

            return View(branch);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleteResult = await _branchService.DeleteAsync(id);
            if (deleteResult == DeleteResult.NotFound || deleteResult == DeleteResult.Deleted)
            {
                return RedirectToAction(nameof(Index));
            }

            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ReferenceError = "Cannot delete this branch because one or more books still reference it.";
            return View("Delete", branch);
        }
    }
}
