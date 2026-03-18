using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Services;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers
{
    public class AuthorController : Controller 
    //Inherit from the MVC Controller base class
    {
        //Service layer handling author-related data and business logic
        // (the Controller does not directly manipulate the database).
        private readonly IAuthorService _authorService;

//ASP.NET Core automatically passes in the IAuthorService instance via Dependency Injection (DI).
//stored in the field _authorService.
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> Index()//An asynchronous Action that returns an MVC result (page, redirect, 404,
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

        //Restrict binding to only AuthorId and Name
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

        //delete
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


        //delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleteResult = await _authorService.DeleteAsync(id);
            if (deleteResult == DeleteResult.NotFound || deleteResult == DeleteResult.Deleted)
            {
                return RedirectToAction(nameof(Index));//return list page both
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
