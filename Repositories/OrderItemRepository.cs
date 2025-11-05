using Microsoft.EntityFrameworkCore;
using ReactPharmacyPortal.Data;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReactPharmacyPortal.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly PharmacyDbContext _context;
        public OrderItemRepository(PharmacyDbContext context) => _context = context;

        public async Task<IEnumerable<OrderItem>> GetAllAsync() =>
            await _context.OrderItems.Include(oi => oi.Medicine).AsNoTracking().ToListAsync();

        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId) =>
            await _context.OrderItems.Where(oi => oi.OrderId == orderId).Include(oi => oi.Medicine).AsNoTracking().ToListAsync();

        public async Task<OrderItem> GetByIdAsync(int id) =>
            await _context.OrderItems.Include(oi => oi.Medicine).FirstOrDefaultAsync(oi => oi.OrderItemId == id);

        public async Task<OrderItem> CreateAsync(OrderItem orderItem)
        {
            await _context.OrderItems.AddAsync(orderItem);
            await _context.SaveChangesAsync();
            return orderItem;
        }

        public async Task AddAsync(OrderItem orderItem) => await _context.OrderItems.AddAsync(orderItem);

        public Task UpdateAsync(OrderItem orderItem)
        {
            _context.OrderItems.Update(orderItem);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var oi = await _context.OrderItems.FindAsync(id);
            if (oi != null) _context.OrderItems.Remove(oi);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
