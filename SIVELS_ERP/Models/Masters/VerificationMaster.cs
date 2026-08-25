using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("VerificationMaster")]
    public class VerificationMaster
    {
        [Key]
        public long VerificationId { get; set; }

        [Required]
        [MaxLength(30)]
        public string VerificationCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string VerificationName { get; set; } = string.Empty;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}