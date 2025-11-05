using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Services;

namespace ReactPharmacyPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;
        private readonly IMapper _mapper;

        public AddressesController(IAddressService addressService, IMapper mapper)
        {
            _addressService = addressService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AddressDTO>>> GetAddresses()
        {
            var addresses = await _addressService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<AddressDTO>>(addresses));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<AddressDTO>> GetAddress(int id)
        {
            var address = await _addressService.GetByIdAsync(id);
            if (address == null) return NotFound();
            return Ok(_mapper.Map<AddressDTO>(address));
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<AddressDTO>>> GetAddressesByUser(int userId)
        {
            var addresses = await _addressService.GetByUserIdAsync(userId);
            return Ok(_mapper.Map<IEnumerable<AddressDTO>>(addresses));
        }



        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<AddressDTO>> CreateAddress(CreateAddressDto addressDto)
        {
            var createdAddress = await _addressService.CreateAsync(addressDto);
            return CreatedAtAction(nameof(GetAddress), new { id = createdAddress.AddressId }, createdAddress);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdateAddress(int id, UpdateAddressDto addressDto)
        {
            await _addressService.UpdateAsync(id, addressDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            await _addressService.DeleteAsync(id);
            return NoContent();
        }
    }
}