using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.Masters
{
    public class BankMasterDto
    {
        public int BankId { get; set; }

        [Required(ErrorMessage = "Bank code is required.")]
        [StringLength(20, ErrorMessage = "Bank code cannot exceed 20 characters.")]
        public string BankCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bank name is required.")]
        [StringLength(200, ErrorMessage = "Bank name cannot exceed 200 characters.")]
        public string BankName { get; set; } = string.Empty;

        [Required(ErrorMessage = "RBI bank code is required.")]
        [StringLength(20, ErrorMessage = "RBI bank code cannot exceed 20 characters.")]
        public string RBIBankCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Website is required.")]
        [StringLength(200, ErrorMessage = "Website cannot exceed 200 characters.")]
        [Url(ErrorMessage = "Website must be a valid URL.")]
        public string Website { get; set; } = string.Empty;

        [Required(ErrorMessage = "Active status is required.")]
        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}