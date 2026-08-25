using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Agent.Dtos
{
    public class EmploymentTypeDocumentMappingDto
    {
        public int EmploymentTypeDocumentMappingId { get; set; }

        [Required(ErrorMessage = "EmploymentTypeId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "EmploymentTypeId must be a valid employment type reference.")]
        public int EmploymentTypeId { get; set; }

        [Required(ErrorMessage = "DocumentTypeId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "DocumentTypeId must be a valid document type reference.")]
        public int DocumentTypeId { get; set; }

        public bool IsMandatory { get; set; } = false;

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "CreatedBy is required.")]
        public int CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? EmploymentTypeName { get; set; }
        public string? DocumentTypeName { get; set; }
    }
}