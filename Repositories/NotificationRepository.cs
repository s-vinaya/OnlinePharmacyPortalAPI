using Microsoft.EntityFrameworkCore;
using ReactPharmacyPortal.Data;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReactPharmacyPortal.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly PharmacyDbContext _context;
        public NotificationRepository(PharmacyDbContext context) => _context = context;

        public async Task<IEnumerable<Notification>> GetAllAsync() =>
            await _context.Notifications.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(int userId) =>
            await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId) =>
            await _context.Notifications.Where(n => n.UserId == userId).AsNoTracking().ToListAsync();

        public async Task<Notification> GetByIdAsync(int id) =>
            await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == id);

        public async Task<Notification> CreateAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task AddAsync(Notification notification) => await _context.Notifications.AddAsync(notification);

        public async Task MarkAsReadAsync(int id)
        {
            var n = await _context.Notifications.FindAsync(id);
            if (n != null) { n.IsRead = true; _context.Notifications.Update(n); }
        }

        public async Task DeleteAsync(int id)
        {
            var n = await _context.Notifications.FindAsync(id);
            if (n != null) _context.Notifications.Remove(n);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
