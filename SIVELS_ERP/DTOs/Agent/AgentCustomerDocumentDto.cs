using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Agent.Dtos
{
    public class AgentCustomerDocumentDto
    {
        public long AgentCustomerDocumentId { get; set; }

        [Required(ErrorMessage = "AgentCustomerId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "AgentCustomerId must be a valid customer reference.")]
        public long AgentCustomerId { get; set; }

        [Required(ErrorMessage = "DocumentTypeId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "DocumentTypeId must be a valid document type reference.")]
        public long DocumentTypeId { get; set; }

        [StringLength(255, ErrorMessage = "FileName cannot exceed 255 characters.")]
        public string? FileName { get; set; }

        [Required(ErrorMessage = "FilePath is required.")]
        [StringLength(500, ErrorMessage = "FilePath cannot exceed 500 characters.")]
        public string FilePath { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? DocumentTypeName { get; set; }
    }
}