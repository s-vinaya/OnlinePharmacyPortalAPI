using ReactPharmacyPortal.Data;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.Enums;
using ReactPharmacyPortal.Services.Helpers;
using Microsoft.EntityFrameworkCore;

namespace ReactPharmacyPortal.Services
{
    public class DataSeedService
    {
        private readonly PharmacyDbContext _context;

        public DataSeedService(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            // Check if admin exists
            if (!await _context.Users.AnyAsync(u => u.Email == "admin@pharmacy.com"))
            {
                var adminSalt = HashHelper.GenerateSalt();
                var admin = new User
                {
                    Name = "System Admin",
                    Email = "admin@pharmacy.com",
                    Salt = adminSalt,
                    PasswordHash = HashHelper.HashPassword("password123", adminSalt),
                    Role = UserRole.Admin,
                    Status = UserStatus.Active,
                    Phone = "1234567890",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(admin);
            }

            // Check if pharmacist exists
            if (!await _context.Users.AnyAsync(u => u.Email == "pharmacist@pharmacy.com"))
            {
                var pharmacistSalt = HashHelper.GenerateSalt();
                var pharmacist = new User
                {
                    Name = "System Pharmacist",
                    Email = "pharmacist@pharmacy.com",
                    Salt = pharmacistSalt,
                    PasswordHash = HashHelper.HashPassword("password123", pharmacistSalt),
                    Role = UserRole.Pharmacist,
                    Status = UserStatus.Active,
                    Phone = "9987654321",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(pharmacist);
            }

            await _context.SaveChangesAsync();
        }
    }
}