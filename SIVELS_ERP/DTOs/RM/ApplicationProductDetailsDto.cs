using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.RM
{
    public class ApplicationProductDetailsDto
    {
        public long ApplicationProductDetailsId { get; set; }

        [Required(ErrorMessage = "AgentId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "AgentId must be a valid agent reference.")]
        public long AgentId { get; set; }

        [Required(ErrorMessage = "SourcingChannelId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "SourcingChannelId must be a valid sourcing channel reference.")]
        public int SourcingChannelId { get; set; }

        [Required(ErrorMessage = "LoanProductId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "LoanProductId must be a valid loan product reference.")]
        public long LoanProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "LoanProductVariationId must be a valid loan product variation reference.")]
        public int? LoanProductVariationId { get; set; }

        [Required(ErrorMessage = "LoanTransactionTypeId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "LoanTransactionTypeId must be a valid loan transaction type reference.")]
        public long LoanTransactionTypeId { get; set; }

        [Required(ErrorMessage = "LoanPurposeId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "LoanPurposeId must be a valid loan purpose reference.")]
        public long LoanPurposeId { get; set; }

        [Required(ErrorMessage = "LoanAmount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "LoanAmount must be greater than 0.")]
        public decimal LoanAmount { get; set; }

        [Required(ErrorMessage = "LoanTenure is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "LoanTenure must be greater than 0.")]
        public int LoanTenure { get; set; }

        [Required(ErrorMessage = "InterestTypeId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "InterestTypeId must be a valid interest type reference.")]
        public int InterestTypeId { get; set; }

        [Required(ErrorMessage = "ROI is required.")]
        [Range(0, 999.99, ErrorMessage = "ROI must be 0 or greater.")]
        public decimal ROI { get; set; }

        [Required(ErrorMessage = "DistanceFromBranch is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "DistanceFromBranch must be 0 or greater.")]
        public decimal DistanceFromBranch { get; set; }

        [Required(ErrorMessage = "NoOfCoApplicants is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "NoOfCoApplicants must be 0 or greater.")]
        public int NoOfCoApplicants { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? AgentName { get; set; }
        public string? SourcingChannelName { get; set; }
        public string? LoanProductName { get; set; }
        public string? LoanProductVariationName { get; set; }
        public string? LoanTransactionTypeName { get; set; }
        public string? LoanPurposeName { get; set; }
        public string? InterestTypeName { get; set; }
    }
}