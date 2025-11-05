using ReactPharmacyPortal.DTOs;

namespace ReactPharmacyPortal.Interfaces.Services
{
    public interface IAddressService
    {
        Task<IEnumerable<AddressDTO>> GetAllAsync();
        Task<AddressDTO> GetByIdAsync(int id);
        Task<IEnumerable<AddressDTO>> GetByUserIdAsync(int userId);
        Task<AddressDTO> CreateAsync(CreateAddressDto addressDto);
        Task UpdateAsync(int id, UpdateAddressDto addressDto);
        Task DeleteAsync(int id);
    }
}
