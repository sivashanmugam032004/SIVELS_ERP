using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class AgentMasterDto
    {
        public long AgentId { get; set; }

        // System-generated (format: AG0001, AG0002, ...). Ignored if sent by client on Create; not editable on Update.
        [StringLength(30, ErrorMessage = "AgentCode cannot exceed 30 characters.")]
        public string AgentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, ErrorMessage = "FullName cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "DateOfBirth is required.")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "GenderId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "GenderId must be a valid gender reference.")]
        public int GenderId { get; set; }

        [Required(ErrorMessage = "RMId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "RMId must be a valid RM reference.")]
        public long RMId { get; set; }

        // Read-only, resolved from RMMaster — populated on GET responses only
        public string? RMName { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required.")]
        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required.")]
        [StringLength(10, ErrorMessage = "Pincode cannot exceed 10 characters.")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Pincode must contain digits only.")]
        public string Pincode { get; set; } = string.Empty;

        [Required(ErrorMessage = "MobileNumber is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MobileNumber must be exactly 10 digits.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "MobileNumber must be a valid 10-digit Indian mobile number starting with 6-9.")]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "EmailAddress cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "EmailAddress format is invalid.")]
        public string? EmailAddress { get; set; }

        [Required(ErrorMessage = "DateJoined is required.")]
        public DateTime DateJoined { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        [StringLength(100, ErrorMessage = "Role cannot exceed 100 characters.")]
        public string Role { get; set; } = string.Empty;

        [Required(ErrorMessage = "Branch is required.")]
        [StringLength(100, ErrorMessage = "Branch cannot exceed 100 characters.")]
        public string Branch { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved from GenderMaster — populated on GET responses only
        public string? GenderName { get; set; }

        [StringLength(300, ErrorMessage = "AadhaarCardPath cannot exceed 300 characters.")]
        public string? AadhaarCardPath { get; set; }

        [StringLength(30, ErrorMessage = "BankAccountNumber cannot exceed 30 characters.")]
        [RegularExpression(@"^[0-9]{9,18}$", ErrorMessage = "BankAccountNumber must be 9 to 18 digits.")]
        public string? BankAccountNumber { get; set; }

        [StringLength(15, ErrorMessage = "IFSCCode cannot exceed 15 characters.")]
        [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "IFSCCode format is invalid. Expected format: ABCD0123456.")]
        public string? IFSCCode { get; set; }

        [StringLength(300, ErrorMessage = "ProfileImagePath cannot exceed 300 characters.")]
        public string? ProfileImagePath { get; set; }
    }
}