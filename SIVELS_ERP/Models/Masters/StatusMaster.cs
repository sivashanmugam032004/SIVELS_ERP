using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class StatusMaster
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        [StringLength(50)]
        public string StatusCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string StatusName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int? DisplayOrder { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}