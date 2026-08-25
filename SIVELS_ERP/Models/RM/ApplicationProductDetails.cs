using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.RM
{
    [Table("ApplicationProductDetails")]
    public class ApplicationProductDetails
    {
        [Key]
        public long ApplicationProductDetailsId { get; set; }

        [Required]
        public long AgentId { get; set; }

        [Required]
        public int SourcingChannelId { get; set; }

        [Required]
        public long LoanProductId { get; set; }

        public int? LoanProductVariationId { get; set; }

        [Required]
        public long LoanTransactionTypeId { get; set; }

        [Required]
        public long LoanPurposeId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }

        [Required]
        public int LoanTenure { get; set; }

        [Required]
        public int InterestTypeId { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal ROI { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DistanceFromBranch { get; set; }

        [Required]
        public int NoOfCoApplicants { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}