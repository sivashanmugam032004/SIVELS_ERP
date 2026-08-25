using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class VerificationMasterDto
    {
        public long VerificationId { get; set; }

        [Required(ErrorMessage = "VerificationCode is required.")]
        [StringLength(30, ErrorMessage = "VerificationCode cannot exceed 30 characters.")]
        public string VerificationCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "VerificationName is required.")]
        [StringLength(100, ErrorMessage = "VerificationName cannot exceed 100 characters.")]
        public string VerificationName { get; set; } = string.Empty;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}