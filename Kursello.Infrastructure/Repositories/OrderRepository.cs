using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Data;

namespace Kursello.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.AcceptedMaster)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.AcceptedMaster)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOpenOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .Where(o => o.Status == OrderStatus.Open)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByMasterIdAsync(int masterId)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.AcceptedMaster)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .Where(o => o.AcceptedMasterId == masterId || o.Responses.Any(r => r.MasterId == masterId))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersWithResponsesAsync(int customerId)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .Where(o => o.CustomerId == customerId && o.Responses.Any())
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> SearchAsync(string? title, string? status, decimal? maxBudget)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Responses)
                    .ThenInclude(r => r.Master)
                .AsQueryable();

            if (!string.IsNullOrEmpty(title))
                query = query.Where(o => o.Title.Contains(title));

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var statusEnum))
                query = query.Where(o => o.Status == statusEnum);

            if (maxBudget.HasValue)
                query = query.Where(o => o.Budget <= maxBudget.Value);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Order order)
        {
            order.UpdatedAt = DateTime.UtcNow;
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await GetByIdAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}