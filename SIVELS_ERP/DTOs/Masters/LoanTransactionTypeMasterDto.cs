using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanTransactionTypeMasterDto
    {
        public long LoanTransactionTypeId { get; set; }

        [Required(ErrorMessage = "Transaction type code is required.")]
        [StringLength(30, ErrorMessage = "Transaction type code cannot exceed 30 characters.")]
        public string TransactionTypeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Transaction type name is required.")]
        [StringLength(150, ErrorMessage = "Transaction type name cannot exceed 150 characters.")]
        public string TransactionTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}