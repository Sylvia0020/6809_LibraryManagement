using LibraryManagement.Data;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public interface ILibraryBranchService
    {
        Task<List<LibraryBranchViewModel>> GetAllAsync();
        Task<LibraryBranchViewModel?> GetDetailsAsync(int id);
        Task<LibraryBranch?> GetByIdAsync(int id);
        Task<bool> IsReferencedAsync(int id);
        Task CreateAsync(LibraryBranch branch);
        Task<bool> UpdateAsync(LibraryBranch branch);
        Task<DeleteResult> DeleteAsync(int id);
    }

    public class LibraryBranchService : ILibraryBranchService
    {
        private readonly AppDbContext _context;

        public LibraryBranchService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LibraryBranchViewModel>> GetAllAsync()
        {
            return await _context.LibraryBranches
                .OrderBy(b => b.LibraryBranchId)
                .Select(b => new LibraryBranchViewModel
                {
                    BranchId = b.LibraryBranchId,
                    BranchName = b.BranchName
                })
                .ToListAsync();
        }

        public async Task<LibraryBranchViewModel?> GetDetailsAsync(int id)
        {
            return await _context.LibraryBranches
                .Where(b => b.LibraryBranchId == id)
                .Select(b => new LibraryBranchViewModel
                {
                    BranchId = b.LibraryBranchId,
                    BranchName = b.BranchName
                })
                .FirstOrDefaultAsync();
        }

        public Task<LibraryBranch?> GetByIdAsync(int id)
        {
            return _context.LibraryBranches.FirstOrDefaultAsync(b => b.LibraryBranchId == id);
        }

        public Task<bool> IsReferencedAsync(int id)
        {
            return _context.Books.AnyAsync(b => b.LibraryBranchId == id);
        }

        public async Task CreateAsync(LibraryBranch branch)
        {
            _context.LibraryBranches.Add(branch);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(LibraryBranch branch)
        {
            var exists = await _context.LibraryBranches.AnyAsync(b => b.LibraryBranchId == branch.LibraryBranchId);
            if (!exists)
            {
                return false;
            }

            _context.LibraryBranches.Update(branch);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteResult> DeleteAsync(int id)
        {
            var branch = await _context.LibraryBranches.FindAsync(id);
            if (branch == null)
            {
                return DeleteResult.NotFound;
            }

            var hasReferencedBooks = await IsReferencedAsync(id);
            if (hasReferencedBooks)
            {
                return DeleteResult.Blocked;
            }

            _context.LibraryBranches.Remove(branch);
            await _context.SaveChangesAsync();
            return DeleteResult.Deleted;
        }
    }
}
