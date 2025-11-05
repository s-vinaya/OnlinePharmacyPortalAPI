using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Services;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionsController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetPrescriptions()
        {
            var prescriptions = await _prescriptionService.GetAllAsync();
            return Ok(prescriptions);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<PrescriptionDto>> GetPrescription(int id)
        {
            var prescription = await _prescriptionService.GetByIdAsync(id);
            if (prescription == null) return NotFound();
            return Ok(prescription);
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetPrescriptionsByUser(int userId)
        {
            var prescriptions = await _prescriptionService.GetByUserIdAsync(userId);
            return Ok(prescriptions);
        }

        [HttpGet("status/{status}")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetPrescriptionsByStatus(PrescriptionStatus status)
        {
            var prescriptions = await _prescriptionService.GetByStatusAsync(status);
            return Ok(prescriptions);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<PrescriptionDto>> CreatePrescription(CreatePrescriptionDto prescriptionDto)
        {
            var createdPrescription = await _prescriptionService.CreateAsync(prescriptionDto);
            return CreatedAtAction(nameof(GetPrescription), new { id = createdPrescription.PrescriptionId }, createdPrescription);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdatePrescription(int id, UpdatePrescriptionDto prescriptionDto)
        {
            await _prescriptionService.UpdateAsync(id, prescriptionDto);
            return NoContent();
        }

        [HttpPut("{id}/verify")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> VerifyPrescription(int id, [FromBody] int pharmacistId)
        {
            await _prescriptionService.VerifyPrescriptionAsync(id, pharmacistId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePrescription(int id)
        {
            await _prescriptionService.DeleteAsync(id);
            return NoContent();
        }
    }
}