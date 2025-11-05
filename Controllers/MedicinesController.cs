using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Services;

namespace ReactPharmacyPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicinesController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<MedicineDto>>> GetMedicines()
        {
            var medicines = await _medicineService.GetAllAsync();
            return Ok(medicines);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<MedicineDto>> GetMedicine(int id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            return Ok(medicine);
        }

        [HttpGet("category/{categoryId}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<MedicineDto>>> GetMedicinesByCategory(int categoryId)
        {
            try
            {
                var medicines = await _medicineService.GetByCategoryAsync(categoryId);
                return Ok(medicines);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("search")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<MedicineDto>>> SearchMedicines([FromQuery] string name)
        {
            try
            {
                var medicines = await _medicineService.SearchByNameAsync(name);
                return Ok(medicines);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("expiring")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<MedicineDto>>> GetExpiringMedicines([FromQuery] int days = 30)
        {
            var medicines = await _medicineService.GetExpiringMedicinesAsync(days);
            return Ok(medicines);
        }

        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<MedicineDto>>> GetLowStockMedicines([FromQuery] int threshold = 10)
        {
            var medicines = await _medicineService.GetLowStockMedicinesAsync(threshold);
            return Ok(medicines);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<MedicineDto>> CreateMedicine(CreateMedicineDto medicineDto)
        {
            try
            {
                var createdMedicine = await _medicineService.CreateAsync(medicineDto);
                return CreatedAtAction(nameof(GetMedicine), new { id = createdMedicine.MedicineId }, createdMedicine);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> UpdateMedicine(int id, UpdateMedicineDto medicineDto)
        {
            try
            {
                await _medicineService.UpdateAsync(id, medicineDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/stock")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> UpdateMedicineStock(int id, [FromBody] int newStock)
        {
            try
            {
                await _medicineService.UpdateStockAsync(id, newStock);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMedicine(int id)
        {
            try
            {
                await _medicineService.DeleteAsync(id);
                return NoContent();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}