using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Agent
{
    [Table("EmploymentTypeDocumentMapping")]
    public class EmploymentTypeDocumentMapping
    {
        [Key]
        public int EmploymentTypeDocumentMappingId { get; set; }

        [Required]
        public int EmploymentTypeId { get; set; }

        [Required]
        public int DocumentTypeId { get; set; }

        public bool IsMandatory { get; set; } = false;

        public bool IsActive { get; set; } = true;

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}