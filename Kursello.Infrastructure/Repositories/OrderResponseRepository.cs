using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Data;

namespace Kursello.Infrastructure.Repositories
{
    public class OrderResponseRepository : IOrderResponseRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderResponseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponse?> GetByIdAsync(int id)
        {
            return await _context.OrderResponses
                .Include(r => r.Order)
                .Include(r => r.Master)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<OrderResponse>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderResponses
                .Include(r => r.Master)
                .Where(r => r.OrderId == orderId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderResponse>> GetByMasterIdAsync(int masterId)
        {
            return await _context.OrderResponses
                .Include(r => r.Order)
                    .ThenInclude(o => o.Customer)
                .Where(r => r.MasterId == masterId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<OrderResponse?> GetByOrderAndMasterAsync(int orderId, int masterId)
        {
            return await _context.OrderResponses
                .FirstOrDefaultAsync(r => r.OrderId == orderId && r.MasterId == masterId);
        }

        public async Task AddAsync(OrderResponse response)
        {
            await _context.OrderResponses.AddAsync(response);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OrderResponse response)
        {
            _context.OrderResponses.Update(response);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await GetByIdAsync(id);
            if (response != null)
            {
                _context.OrderResponses.Remove(response);
                await _context.SaveChangesAsync();
            }
        }
    }
}