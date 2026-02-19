using LibraryManagement.Data;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public interface IBookService
    {
        Task<List<BookViewModel>> GetAllAsync();
        Task<BookViewModel?> GetDetailsAsync(int id);
        Task<Book?> GetByIdAsync(int id);
        Task<List<Author>> GetAuthorsAsync();
        Task<List<LibraryBranch>> GetBranchesAsync();
        Task<bool> AuthorExistsAsync(int authorId);
        Task<bool> BranchExistsAsync(int branchId);
        Task CreateAsync(Book book);
        Task<bool> UpdateAsync(Book book);
        Task<DeleteResult> DeleteAsync(int id);
    }

    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookViewModel>> GetAllAsync()
        {
            var books = await _context.Books
                .OrderBy(b => b.BookId)
                .ToListAsync();
            var authors = await _context.Authors.ToListAsync();
            var branches = await _context.LibraryBranches.ToListAsync();

            var authorNameById = authors.ToDictionary(a => a.AuthorId, a => a.Name);
            var branchNameById = branches.ToDictionary(b => b.LibraryBranchId, b => b.BranchName);

            return books.Select(book => new BookViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                AuthorName = authorNameById.TryGetValue(book.AuthorId, out var authorName) ? authorName : "Unknown",
                BranchName = branchNameById.TryGetValue(book.LibraryBranchId, out var branchName) ? branchName : "Unknown"
            }).ToList();
        }

        public async Task<BookViewModel?> GetDetailsAsync(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null)
            {
                return null;
            }

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == book.AuthorId);
            var branch = await _context.LibraryBranches.FirstOrDefaultAsync(b => b.LibraryBranchId == book.LibraryBranchId);

            return new BookViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                AuthorName = author?.Name ?? "Unknown",
                BranchName = branch?.BranchName ?? "Unknown"
            };
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            return _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
        }

        public Task<List<Author>> GetAuthorsAsync()
        {
            return _context.Authors.OrderBy(a => a.Name).ToListAsync();
        }

        public Task<List<LibraryBranch>> GetBranchesAsync()
        {
            return _context.LibraryBranches.OrderBy(b => b.BranchName).ToListAsync();
        }

        public Task<bool> AuthorExistsAsync(int authorId)
        {
            return _context.Authors.AnyAsync(a => a.AuthorId == authorId);
        }

        public Task<bool> BranchExistsAsync(int branchId)
        {
            return _context.LibraryBranches.AnyAsync(b => b.LibraryBranchId == branchId);
        }

        public async Task CreateAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            var exists = await _context.Books.AnyAsync(b => b.BookId == book.BookId);
            if (!exists)
            {
                return false;
            }

            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteResult> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return DeleteResult.NotFound;
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return DeleteResult.Deleted;
        }
    }
}
