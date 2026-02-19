using LibraryManagement.Data;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public interface IAuthorService
    {
        Task<List<AuthorViewModel>> GetAllAsync();
        Task<AuthorViewModel?> GetDetailsAsync(int id);
        Task<Author?> GetByIdAsync(int id);
        Task<bool> IsReferencedAsync(int id);
        Task CreateAsync(Author author);
        Task<bool> UpdateAsync(Author author);
        Task<DeleteResult> DeleteAsync(int id);
    }

    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;

        public AuthorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuthorViewModel>> GetAllAsync()
        {
            return await _context.Authors
                .OrderBy(a => a.AuthorId)
                .Select(a => new AuthorViewModel
                {
                    AuthorId = a.AuthorId,
                    Name = a.Name
                })
                .ToListAsync();
        }

        public async Task<AuthorViewModel?> GetDetailsAsync(int id)
        {
            return await _context.Authors
                .Where(a => a.AuthorId == id)
                .Select(a => new AuthorViewModel
                {
                    AuthorId = a.AuthorId,
                    Name = a.Name
                })
                .FirstOrDefaultAsync();
        }

        public Task<Author?> GetByIdAsync(int id)
        {
            return _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);
        }

        public Task<bool> IsReferencedAsync(int id)
        {
            return _context.Books.AnyAsync(b => b.AuthorId == id);
        }

        public async Task CreateAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Author author)
        {
            var exists = await _context.Authors.AnyAsync(a => a.AuthorId == author.AuthorId);
            if (!exists)
            {
                return false;
            }

            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteResult> DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return DeleteResult.NotFound;
            }

            var hasReferencedBooks = await IsReferencedAsync(id);
            if (hasReferencedBooks)
            {
                return DeleteResult.Blocked;
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return DeleteResult.Deleted;
        }
    }
}
