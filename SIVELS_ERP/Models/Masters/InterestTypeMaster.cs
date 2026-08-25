using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class InterestTypeMaster
    {
        [Key]
        public int InterestTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string InterestTypeName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? InterestTypeCode { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}