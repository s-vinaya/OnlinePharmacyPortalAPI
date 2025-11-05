using Microsoft.EntityFrameworkCore;
using ReactPharmacyPortal.Data;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReactPharmacyPortal.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly PharmacyDbContext _context;
        public AddressRepository(PharmacyDbContext context) => _context = context;

        public async Task<IEnumerable<Address>> GetAllAsync() =>
            await _context.Addresses.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Address>> GetByUserIdAsync(int userId) =>
            await _context.Addresses.Where(a => a.UserId == userId).AsNoTracking().ToListAsync();

        public async Task<Address> GetByIdAsync(int id) =>
            await _context.Addresses.FirstOrDefaultAsync(a => a.AddressId == id);

        public async Task<Address> CreateAsync(Address address)
        {
            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();
            return address;
        }

        public async Task AddAsync(Address address) => await _context.Addresses.AddAsync(address);

        public Task UpdateAsync(Address address)
        {
            _context.Addresses.Update(address);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var a = await _context.Addresses.FindAsync(id);
            if (a != null) _context.Addresses.Remove(a);
        }

        public async Task SetDefaultAddressAsync(int userId, int addressId)
        {
            var list = await _context.Addresses.Where(a => a.UserId == userId).ToListAsync();
            foreach (var a in list)
            {
                a.IsDefault = a.AddressId == addressId;
            }
            _context.Addresses.UpdateRange(list);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
