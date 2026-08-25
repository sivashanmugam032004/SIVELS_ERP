using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class BankBranchDto
    {
        public int BankBranchId { get; set; }

        [Required(ErrorMessage = "BankId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "BankId must be a valid bank reference.")]
        public int BankId { get; set; }

        [Required(ErrorMessage = "BranchCode is required.")]
        [StringLength(20, ErrorMessage = "BranchCode cannot exceed 20 characters.")]
        public string BranchCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "BranchName is required.")]
        [StringLength(200, ErrorMessage = "BranchName cannot exceed 200 characters.")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "CityId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "CityId must be a valid city reference.")]
        public int CityId { get; set; }

        [StringLength(20, ErrorMessage = "PhoneNo cannot exceed 20 characters.")]
        [RegularExpression(@"^[0-9+\-\s()]*$", ErrorMessage = "PhoneNo has an invalid format.")]
        public string? PhoneNo { get; set; }

        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}