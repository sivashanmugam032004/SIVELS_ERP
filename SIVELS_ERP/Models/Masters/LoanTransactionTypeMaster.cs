using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanTransactionTypeMaster
    {
        [Key]
        public long LoanTransactionTypeId { get; set; }

        [Required]
        [StringLength(30)]
        public string TransactionTypeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TransactionTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}