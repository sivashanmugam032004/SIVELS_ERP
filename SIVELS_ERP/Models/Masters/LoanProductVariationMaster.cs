using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.RM
{
    [Table("LoanProductVariationMaster")]
    public class LoanProductVariationMaster
    {
        [Key]
        public int LoanProductVariationId { get; set; }

        [Required]
        public long LoanProductId { get; set; }

        [Required]
        [MaxLength(50)]
        public string VariationCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string VariationName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}