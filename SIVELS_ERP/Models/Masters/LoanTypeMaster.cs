using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanTypeMaster
    {
        [Key]
        public long LoanTypeId { get; set; }

        [Required]
        [StringLength(30)]
        public string TypeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}