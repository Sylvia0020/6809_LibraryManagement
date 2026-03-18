using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagement.Services;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllAsync();
            return View(books);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetDetailsAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateSelectionDataAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Title,AuthorId,LibraryBranchId")] Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Title is required.");
            }

            var authorExists = await _bookService.AuthorExistsAsync(book.AuthorId);
            if (!authorExists)
            {
                ModelState.AddModelError("AuthorId", "Selected author does not exist.");
            }

            var branchExists = await _bookService.BranchExistsAsync(book.LibraryBranchId);
            if (!branchExists)
            {
                ModelState.AddModelError("LibraryBranchId", "Selected branch does not exist.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateSelectionDataAsync(book.AuthorId, book.LibraryBranchId);
                return View(book);
            }

            await _bookService.CreateAsync(book);
            return RedirectToAction(nameof(Index));
        }

        //Edit
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            await PopulateSelectionDataAsync(book.AuthorId, book.LibraryBranchId);
            return View(book);
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,AuthorId,LibraryBranchId")] Book book)
        {
            if (id != book.BookId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Title is required.");
            }

            var authorExists = await _bookService.AuthorExistsAsync(book.AuthorId);
            if (!authorExists)
            {
                ModelState.AddModelError("AuthorId", "Selected author does not exist.");
            }

            var branchExists = await _bookService.BranchExistsAsync(book.LibraryBranchId);
            if (!branchExists)
            {
                ModelState.AddModelError("LibraryBranchId", "Selected branch does not exist.");
            }

            //failed check, back edit
            if (!ModelState.IsValid)
            {
                await PopulateSelectionDataAsync(book.AuthorId, book.LibraryBranchId);
                return View(book);
            }

            // update and failed update
            var updated = await _bookService.UpdateAsync(book);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

       //delete
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetDetailsAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        //delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        //PopulateSelectionDataAsync: Prepare dropdown list data
        //私有方法：只给 Controller 内部用
        private async Task PopulateSelectionDataAsync(int? selectedAuthorId = null, int? selectedBranchId = null)
        {
            var authors = await _bookService.GetAuthorsAsync();
            var branches = await _bookService.GetBranchesAsync();

            ViewBag.AuthorId = new SelectList(authors, "AuthorId", "Name", selectedAuthorId);
            ViewBag.LibraryBranchId = new SelectList(branches, "LibraryBranchId", "BranchName", selectedBranchId);
        }
    }
}
