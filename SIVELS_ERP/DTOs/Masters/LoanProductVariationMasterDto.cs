using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.RM
{
    public class LoanProductVariationMasterDto
    {
        public int LoanProductVariationId { get; set; }

        [Required(ErrorMessage = "LoanProductId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "LoanProductId must be a valid loan product reference.")]
        public long LoanProductId { get; set; }

        [Required(ErrorMessage = "VariationCode is required.")]
        [StringLength(50, ErrorMessage = "VariationCode cannot exceed 50 characters.")]
        public string VariationCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "VariationName is required.")]
        [StringLength(100, ErrorMessage = "VariationName cannot exceed 100 characters.")]
        public string VariationName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "CreatedBy is required.")]
        public int CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? LoanProductName { get; set; }
    }
}