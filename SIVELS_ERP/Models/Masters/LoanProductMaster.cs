using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanProductMaster
    {
        [Key]
        public long LoanProductId { get; set; }

        [Required]
        public long LoanTypeId { get; set; }

        [Required]
        [StringLength(30)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        [ForeignKey(nameof(LoanTypeId))]
        public LoanTypeMaster? LoanType { get; set; }
    }
}