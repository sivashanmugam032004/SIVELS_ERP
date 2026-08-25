using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanPurposeMasterDto
    {
        public long LoanPurposeId { get; set; }

        [Required(ErrorMessage = "Loan product is required.")]
        public long LoanProductId { get; set; }

        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Purpose code is required.")]
        [StringLength(30, ErrorMessage = "Purpose code cannot exceed 30 characters.")]
        public string PurposeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purpose name is required.")]
        [StringLength(150, ErrorMessage = "Purpose name cannot exceed 150 characters.")]
        public string PurposeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}