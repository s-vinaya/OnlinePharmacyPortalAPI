using System.ComponentModel.DataAnnotations;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Salt { get; set; } = string.Empty;

        [MaxLength(255)]
        public string ResetToken { get; set; } = string.Empty;

        public DateTime ResetTokenExpiry { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Customer;

        [MaxLength(10)]
        public string Phone { get; set; } = string.Empty;

        public UserStatus Status { get; set; } = UserStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}
