using System;
using System.ComponentModel.DataAnnotations;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.DTOs
{
    public class PrescriptionDto
    {
        public int PrescriptionId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, Url, MaxLength(255)]
        public string FileUrl { get; set; }

        [Required]
        public PrescriptionStatus Status { get; set; }

        [MaxLength(500)]
        public string Remarks { get; set; }

        public DateTime UploadedAt { get; set; }
    }

    public class CreatePrescriptionDto
    {
        [Required]
        public int UserId { get; set; }

        [Required, Url, MaxLength(255)]
        public string FileUrl { get; set; } // file URL after upload
    }

    public class UpdatePrescriptionDto
    {
        [Required]
        public PrescriptionStatus Status { get; set; }

        [MaxLength(500)]
        public string Remarks { get; set; }
    }
}
