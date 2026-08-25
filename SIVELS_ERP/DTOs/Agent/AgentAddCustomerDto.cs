using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.Agent
{
    public class AgentAddCustomerDto
    {
        public long AgentCustomerId { get; set; }

        [Required(ErrorMessage = "AgentId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "AgentId must be a valid agent reference.")]
        public long AgentId { get; set; }

        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, ErrorMessage = "FullName cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "MobileNumber is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MobileNumber must be exactly 10 digits.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "MobileNumber must be a valid 10-digit Indian mobile number starting with 6-9.")]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "EmploymentTypeId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "EmploymentTypeId must be a valid employment type reference.")]
        public int EmploymentTypeId { get; set; }

        [Required(ErrorMessage = "LoanPurposeId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "LoanPurposeId must be a valid loan purpose reference.")]
        public long LoanPurposeId { get; set; }

        [Required(ErrorMessage = "ExpectedLoanAmount is required.")]
        [Range(0.01, 999999999999.99, ErrorMessage = "ExpectedLoanAmount must be greater than 0.")]
        public decimal ExpectedLoanAmount { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        public string? Remarks { get; set; }

        [StringLength(30, ErrorMessage = "Status cannot exceed 30 characters.")]
        public string Status { get; set; } = "Draft";

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? AgentName { get; set; }
        public string? EmploymentTypeName { get; set; }
        public string? LoanPurposeName { get; set; }
    }
}