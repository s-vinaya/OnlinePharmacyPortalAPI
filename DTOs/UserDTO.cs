using System;
using System.ComponentModel.DataAnnotations;

using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class RegisterUserDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required, MinLength(6), MaxLength(255)]
        public string Password { get; set; }

        public UserRole Role { get; set; }

        [Phone, MaxLength(10)]
        public string Phone { get; set; }
    }

    public class RegisterCustomerDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required, MinLength(6), MaxLength(255)]
        public string Password { get; set; }

        [Phone, MaxLength(10)]
        public string Phone { get; set; }
    }

    public class RegisterPharmacistDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required, MinLength(6), MaxLength(255)]
        public string Password { get; set; }

        [Phone, MaxLength(10)]
        public string Phone { get; set; }
    }

    public class UpdateUserStatusDto
    {
        [Required]
        public UserStatus Status { get; set; }
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
