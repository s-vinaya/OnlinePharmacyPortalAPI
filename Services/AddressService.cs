using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Interfaces.Services;
using ReactPharmacyPortal.Models;

namespace ReactPharmacyPortal.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public AddressService(IAddressRepository repo, IUserRepository userRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AddressDTO>> GetAllAsync()
        {
            var addresses = await _repo.GetAllAsync();
            var activeAddresses = addresses.OrderByDescending(a => a.CreatedAt);
            return _mapper.Map<IEnumerable<AddressDTO>>(activeAddresses);
        }

        public async Task<AddressDTO> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Address ID must be greater than zero");

            var address = await _repo.GetByIdAsync(id);
            if (address == null)
                return null;

            return _mapper.Map<AddressDTO>(address);
        }

        public async Task<IEnumerable<AddressDTO>> GetByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be greater than zero");

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var addresses = await _repo.GetByUserIdAsync(userId);
            var userAddresses = addresses.OrderByDescending(a => a.CreatedAt);
            return _mapper.Map<IEnumerable<AddressDTO>>(userAddresses);
        }

        public async Task<AddressDTO> CreateAsync(CreateAddressDto addressDto)
        {
            var user = await _userRepo.GetByIdAsync(addressDto.UserId);
            if (user == null)
                throw new ArgumentException($"User with ID {addressDto.UserId} not found");

            if (string.IsNullOrWhiteSpace(addressDto.FullName) || addressDto.FullName.Length < 2)
                throw new ArgumentException("Full name must be at least 2 characters long");

            if (string.IsNullOrWhiteSpace(addressDto.PhoneNumber) || addressDto.PhoneNumber.Length < 10)
                throw new ArgumentException("Phone number must be at least 10 digits");

            if (string.IsNullOrWhiteSpace(addressDto.AddressLine1) || addressDto.AddressLine1.Length < 5)
                throw new ArgumentException("Address line 1 must be at least 5 characters long");

            if (string.IsNullOrWhiteSpace(addressDto.City) || addressDto.City.Length < 2)
                throw new ArgumentException("City must be at least 2 characters long");

            if (string.IsNullOrWhiteSpace(addressDto.PostalCode) || addressDto.PostalCode.Length < 5)
                throw new ArgumentException("Postal code must be at least 5 characters long");

            var userAddresses = await _repo.GetByUserIdAsync(addressDto.UserId);
            if (userAddresses.Count() >= 5)
                throw new InvalidOperationException("Maximum 5 addresses allowed per user");

            if (addressDto.IsDefault)
            {
                foreach (var existingAddress in userAddresses.Where(a => a.IsDefault))
                {
                    existingAddress.IsDefault = false;
                    await _repo.UpdateAsync(existingAddress);
                }
            }
            else if (!userAddresses.Any())
            {
                addressDto.IsDefault = true;
            }

            var address = _mapper.Map<Address>(addressDto);
            address.CreatedAt = DateTime.UtcNow;
            
            var createdAddress = await _repo.CreateAsync(address);
            return _mapper.Map<AddressDTO>(createdAddress);
        }

        public async Task UpdateAsync(int id, UpdateAddressDto addressDto)
        {
            var existingAddress = await _repo.GetByIdAsync(id);
            if (existingAddress == null)
                throw new ArgumentException("Address not found");

            if (string.IsNullOrWhiteSpace(addressDto.FullName) || addressDto.FullName.Length < 2)
                throw new ArgumentException("Full name must be at least 2 characters long");

            if (addressDto.IsDefault && !existingAddress.IsDefault)
            {
                var userAddresses = await _repo.GetByUserIdAsync(existingAddress.UserId);
                foreach (var addr in userAddresses.Where(a => a.IsDefault && a.AddressId != id))
                {
                    addr.IsDefault = false;
                    await _repo.UpdateAsync(addr);
                }
            }

            existingAddress.FullName = addressDto.FullName;
            existingAddress.PhoneNumber = addressDto.PhoneNumber;
            existingAddress.AddressLine1 = addressDto.AddressLine1;
            existingAddress.AddressLine2 = addressDto.AddressLine2;
            existingAddress.City = addressDto.City;
            existingAddress.State = addressDto.State;
            existingAddress.PostalCode = addressDto.PostalCode;
            existingAddress.IsDefault = addressDto.IsDefault;

            await _repo.UpdateAsync(existingAddress);
        }

        public async Task DeleteAsync(int id)
        {
            var address = await _repo.GetByIdAsync(id);
            if (address == null)
                throw new ArgumentException("Address not found");

            if (address.IsDefault)
            {
                var userAddresses = await _repo.GetByUserIdAsync(address.UserId);
                var otherAddress = userAddresses.FirstOrDefault(a => a.AddressId != id);
                if (otherAddress != null)
                {
                    otherAddress.IsDefault = true;
                    await _repo.UpdateAsync(otherAddress);
                }
            }

            await _repo.DeleteAsync(id);
        }
    }
}