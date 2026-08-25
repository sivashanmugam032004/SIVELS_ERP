using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class DocumentTypeMasterDto
    {
        public int DocumentTypeId { get; set; }

        [Required(ErrorMessage = "Document type code is required.")]
        [StringLength(30, ErrorMessage = "Document type code cannot exceed 30 characters.")]
        public string DocumentTypeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Document type name is required.")]
        [StringLength(100, ErrorMessage = "Document type name cannot exceed 100 characters.")]
        public string DocumentTypeName { get; set; } = string.Empty;

        public int? EmploymentTypeId { get; set; }

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "CreatedBy is required.")]
        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved from EmploymentTypeMaster — populated on GET responses only
        public string? EmploymentTypeName { get; set; }
    }
}