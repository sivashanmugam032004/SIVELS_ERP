using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Agent
{
    [Table("AgentAddCustomer")]
    public class AgentAddCustomer
    {
        [Key]
        public long AgentCustomerId { get; set; }

        [Required]
        public long AgentId { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Email { get; set; }

        [Required]
        public int EmploymentTypeId { get; set; }

        [Required]
        public long LoanPurposeId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ExpectedLoanAmount { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Draft";

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}