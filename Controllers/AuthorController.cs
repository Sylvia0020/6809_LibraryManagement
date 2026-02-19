using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Services;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> Index()
        {
            var authors = await _authorService.GetAllAsync();
            return View(authors);
        }

        public async Task<IActionResult> Details(int id)
        {
            var author = await _authorService.GetDetailsAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AuthorId,Name")] Author author)
        {
            if (string.IsNullOrWhiteSpace(author.Name))
            {
                ModelState.AddModelError("Name", "Name is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(author);
            }

            await _authorService.CreateAsync(author);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AuthorId,Name")] Author author)
        {
            if (id != author.AuthorId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(author.Name))
            {
                ModelState.AddModelError("Name", "Name is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(author);
            }

            var updated = await _authorService.UpdateAsync(author);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            var hasReferences = await _authorService.IsReferencedAsync(id);
            if (hasReferences)
            {
                ViewBag.ReferenceError = "Cannot delete this author because one or more books still reference it.";
            }

            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleteResult = await _authorService.DeleteAsync(id);
            if (deleteResult == DeleteResult.NotFound || deleteResult == DeleteResult.Deleted)
            {
                return RedirectToAction(nameof(Index));
            }

            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ReferenceError = "Cannot delete this author because one or more books still reference it.";
            return View("Delete", author);
        }
    }
}
