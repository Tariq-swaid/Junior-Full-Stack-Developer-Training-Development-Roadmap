using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Data;
using OrderFulfillment.Api.Data.Entities;
using OrderFulfillment.Api.DTOs;
using OrderFulfillment.Api.Exceptions;
using static OrderFulfillment.Api.DTOs.Customers;

namespace OrderFulfillment.Api.Services
{
    public class CustomerService(AppDbContext context): ICustomerService
    {
        private readonly AppDbContext _context = context;
        public async Task<Customers.CustomerDto> CreateAsync(Customers.CreateCustomerDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var emailExists = await _context.Customers.AnyAsync(c => c.Email == email);
            if (emailExists)
                throw new ConflictException($"Customer with email '{email}' already exists.");

            var customer = new Customer
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = dto.Phone.Trim(),
                City = dto.City.Trim()
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return new CustomerDto(
                customer.CustomerId,
                customer.FullName,
                customer.Email,
                customer.Phone,
                customer.City,
                customer.CreatedAt
            );
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _context.Customers
                        .Include(c => c.Orders)
                        .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer is null)
                return false;

            if (customer.Orders.Count > 0)
                throw new BadRequestException("Cannot delete a customer who has existing orders.");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Customers.CustomerDto>> GetAllAsync(string? search = null)
        {
            var query = _context.Customers.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                var term = search.Trim();
                query = query.Where(c =>
                    c.FullName.Contains(term) ||
                    c.Email.Contains(term) ||
                    c.Phone.Contains(term));
            }

            return await query
             .OrderByDescending(c => c.CreatedAt)
             .Select(c => new CustomerDto(
                 c.CustomerId,
                 c.FullName,
                 c.Email,
                 c.Phone,
                 c.City,
                 c.CreatedAt
             ))
             .ToListAsync();
        }

        public async Task<Customers.CustomerDto?> GetByIdAsync(int id)
        {
                return await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerId == id)
                .Select(c=> new CustomerDto(
                    c.CustomerId,
                    c.FullName,
                    c.Email,
                    c.Phone,
                    c.City,
                    c.CreatedAt
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(int id, Customers.UpdateCustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
                return false;

            var email = dto.Email.Trim().ToLowerInvariant();
            var emailTaken = await _context.Customers
                .AnyAsync(c => c.CustomerId != id && c.Email == email);
            if (emailTaken)
                throw new ConflictException($"Email '{email}' is already used by another customer.");

            customer.FullName = dto.FullName.Trim();
            customer.Email = email;
            customer.Phone = dto.Phone.Trim();
            customer.City = dto.City.Trim();

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
