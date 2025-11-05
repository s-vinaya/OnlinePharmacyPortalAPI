using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.Interfaces.Services
{
    public interface IPrescriptionService
    {
        Task<IEnumerable<PrescriptionDto>> GetAllAsync();
        Task<PrescriptionDto> GetByIdAsync(int id);
        Task<IEnumerable<PrescriptionDto>> GetByUserIdAsync(int userId);
        Task<IEnumerable<PrescriptionDto>> GetByStatusAsync(PrescriptionStatus status);
        Task<PrescriptionDto> CreateAsync(CreatePrescriptionDto prescriptionDto);
        Task UpdateAsync(int id, UpdatePrescriptionDto prescriptionDto);
        Task VerifyPrescriptionAsync(int id, int pharmacistId);
        Task DeleteAsync(int id);
    }
}
