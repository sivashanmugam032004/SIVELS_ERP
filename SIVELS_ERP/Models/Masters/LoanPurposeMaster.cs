using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanPurposeMaster
    {
        [Key]
        public long LoanPurposeId { get; set; }

        [Required]
        public long LoanProductId { get; set; }

        [Required]
        [StringLength(30)]
        public string PurposeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string PurposeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        [ForeignKey(nameof(LoanProductId))]
        public LoanProductMaster? LoanProduct { get; set; }
    }
}