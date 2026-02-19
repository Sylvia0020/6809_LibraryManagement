using LibraryManagement.Data;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public interface ICustomerService
    {
        Task<List<CustomerViewModel>> GetAllAsync();
        Task<CustomerViewModel?> GetDetailsAsync(int id);
        Task<Customer?> GetByIdAsync(int id);
        Task CreateAsync(Customer customer);
        Task<bool> UpdateAsync(Customer customer);
        Task<DeleteResult> DeleteAsync(int id);
    }

    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerViewModel>> GetAllAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.CustomerId)
                .Select(c => new CustomerViewModel
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<CustomerViewModel?> GetDetailsAsync(int id)
        {
            return await _context.Customers
                .Where(c => c.CustomerId == id)
                .Select(c => new CustomerViewModel
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();
        }

        public Task<Customer?> GetByIdAsync(int id)
        {
            return _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
            var exists = await _context.Customers.AnyAsync(c => c.CustomerId == customer.CustomerId);
            if (!exists)
            {
                return false;
            }

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteResult> DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return DeleteResult.NotFound;
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return DeleteResult.Deleted;
        }
    }
}
