using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class DocumentTypeMaster
    {
        [Key]
        public int DocumentTypeId { get; set; }

        [Required]
        [StringLength(30)]
        public string DocumentTypeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DocumentTypeName { get; set; } = string.Empty;

        public int? EmploymentTypeId { get; set; }

        public bool IsActive { get; set; } = true;

        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}