using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("BANKMASTER")]
    public class BankMaster
    {
        [Key]
        public int BankId { get; set; }

        [Required]
        [StringLength(20)]
        public string BankCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string BankName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string RBIBankCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Website { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}