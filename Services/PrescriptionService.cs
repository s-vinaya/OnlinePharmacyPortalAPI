using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Interfaces.Services;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IPrescriptionRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public PrescriptionService(IPrescriptionRepository repo, IUserRepository userRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PrescriptionDto>> GetAllAsync()
        {
            var prescriptions = await _repo.GetAllAsync();
            var sortedPrescriptions = prescriptions.OrderByDescending(p => p.UploadedAt);
            return _mapper.Map<IEnumerable<PrescriptionDto>>(sortedPrescriptions);
        }

        public async Task<PrescriptionDto> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Prescription ID must be greater than zero");

            var prescription = await _repo.GetByIdAsync(id);
            if (prescription == null)
                return null;

            return _mapper.Map<PrescriptionDto>(prescription);
        }

        public async Task<IEnumerable<PrescriptionDto>> GetByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be greater than zero");

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var prescriptions = await _repo.GetByUserIdAsync(userId);
            var userPrescriptions = prescriptions.OrderByDescending(p => p.UploadedAt);
            return _mapper.Map<IEnumerable<PrescriptionDto>>(userPrescriptions);
        }

        public async Task<PrescriptionDto> CreateAsync(CreatePrescriptionDto prescriptionDto)
        {
            var user = await _userRepo.GetByIdAsync(prescriptionDto.UserId);
            if (user == null)
                throw new ArgumentException($"User with ID {prescriptionDto.UserId} not found");

            if (string.IsNullOrWhiteSpace(prescriptionDto.FileUrl))
                throw new ArgumentException("File URL is required");

            if (!Uri.IsWellFormedUriString(prescriptionDto.FileUrl, UriKind.Absolute))
                throw new ArgumentException("Invalid file URL format");

            var prescription = _mapper.Map<Prescription>(prescriptionDto);
            prescription.Status = PrescriptionStatus.Pending;
            prescription.UploadedAt = DateTime.UtcNow;
            
            var createdPrescription = await _repo.CreateAsync(prescription);
            return _mapper.Map<PrescriptionDto>(createdPrescription);
        }

        public async Task UpdateAsync(int id, UpdatePrescriptionDto prescriptionDto)
        {
            var existingPrescription = await _repo.GetByIdAsync(id);
            if (existingPrescription == null)
                throw new ArgumentException("Prescription not found");

            existingPrescription.Status = prescriptionDto.Status;

            await _repo.UpdateAsync(existingPrescription);
        }

        public async Task DeleteAsync(int id)
        {
            var prescription = await _repo.GetByIdAsync(id);
            if (prescription == null)
                throw new ArgumentException("Prescription not found");

            if (prescription.Status == PrescriptionStatus.Verified)
                throw new InvalidOperationException("Cannot delete verified prescriptions");

            await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<PrescriptionDto>> GetByStatusAsync(PrescriptionStatus status)
        {
            var prescriptions = await _repo.GetAllAsync();
            var filtered = prescriptions.Where(p => p.Status == status);
            return _mapper.Map<IEnumerable<PrescriptionDto>>(filtered);
        }

        public async Task VerifyPrescriptionAsync(int id, int verifiedBy)
        {
            var prescription = await _repo.GetByIdAsync(id);
            if (prescription == null)
                throw new ArgumentException("Prescription not found");

            var user = await _userRepo.GetByIdAsync(verifiedBy);
            if (user == null)
                throw new ArgumentException("Verifier user not found");

            prescription.Status = PrescriptionStatus.Verified;
            await _repo.UpdateAsync(prescription);
        }
    }
}