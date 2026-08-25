using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Agent
{
    [Table("AgentCustomerDocument")]
    public class AgentCustomerDocument
    {
        [Key]
        public long AgentCustomerDocumentId { get; set; }

        [Required]
        public long AgentCustomerId { get; set; }

        [Required]
        public long DocumentTypeId { get; set; }

        [MaxLength(255)]
        public string? FileName { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}