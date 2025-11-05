using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ReactPharmacyPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;

        public AuthController(IUserService userService, IEmailService emailService, IOptions<JwtSettings> jwtSettings)
        {
            _userService = userService;
            _emailService = emailService;
            _jwtSettings = jwtSettings.Value;
        }

        // Register a new customer account (public access)
        [HttpPost("register-customer")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterCustomer(RegisterCustomerDto dto)
        {
            try
            {
                var registerDto = new RegisterUserDto
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = dto.Password,
                    Phone = dto.Phone,
                    Role = ReactPharmacyPortal.Enums.UserRole.Customer
                };
                var user = await _userService.CreateAsync(registerDto);
                await _emailService.SendWelcomeEmailAsync(user.Email, user.Name, "Customer");
                return Ok(new { message = "Customer registered successfully", user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Register a new pharmacist account (requires admin approval)
        [HttpPost("register-pharmacist")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterPharmacist(RegisterPharmacistDto dto)
        {
            try
            {
                var registerDto = new RegisterUserDto
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = dto.Password,
                    Phone = dto.Phone,
                    Role = ReactPharmacyPortal.Enums.UserRole.Pharmacist
                };
                var user = await _userService.CreateAsync(registerDto);
                await _emailService.SendWelcomeEmailAsync(user.Email, user.Name, "Pharmacist");
                return Ok(new { message = "Pharmacist registration submitted. Awaiting admin approval.", user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Authenticate user and return JWT token
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                var user = await _userService.LoginAsync(dto);
                
                // Check if pharmacist is approved
                if (user.Role == "Pharmacist" && user.Status != "Active")
                {
                    return Unauthorized(new { message = "Your pharmacist account is pending admin verification. Please wait for approval before accessing the system." });
                }

                var token = GenerateJwtToken(user);

                return Ok(new
                {
                    Token = token,
                    Name = user.Name,
                    Role = user.Role,
                    UserId = user.UserId
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // Create JWT token with user claims for authentication
        private string GenerateJwtToken(UserDTO user)
        {
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        // Approve a pending pharmacist account and send confirmation email
        [HttpPut("approve-pharmacist/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApprovePharmacist(int id)
        {
            try
            {
                var statusDto = new UpdateUserStatusDto { Status = ReactPharmacyPortal.Enums.UserStatus.Active };
                await _userService.UpdateStatusAsync(id, statusDto);
                var user = await _userService.GetByIdAsync(id);
                await _emailService.SendApprovalEmailAsync(user.Email, user.Name);
                return Ok(new { message = "Pharmacist approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}