using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanProductMasterDto
    {
        public long LoanProductId { get; set; }

        [Required(ErrorMessage = "Loan type is required.")]
        public long LoanTypeId { get; set; }

        public string? LoanTypeName { get; set; }

        [Required(ErrorMessage = "Product code is required.")]
        [StringLength(30, ErrorMessage = "Product code cannot exceed 30 characters.")]
        public string ProductCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150, ErrorMessage = "Product name cannot exceed 150 characters.")]
        public string ProductName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}