using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.RM
{
    public class ApplicationKYCDocumentsDto
    {
        public long ApplicationKYCDocumentId { get; set; }

        [Required(ErrorMessage = "ApplicationProductDetailsId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "ApplicationProductDetailsId must be a valid application reference.")]
        public long ApplicationProductDetailsId { get; set; }

        [RegularExpression(@"^\d{4}$", ErrorMessage = "AadhaarLastFourDigits must be exactly 4 digits.")]
        public string? AadhaarLastFourDigits { get; set; }

        [StringLength(20, ErrorMessage = "PANCardNo cannot exceed 20 characters.")]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "PANCardNo must be a valid PAN format (e.g. ABCDE1234F).")]
        public string? PANCardNo { get; set; }

        [StringLength(50, ErrorMessage = "DocumentNumber cannot exceed 50 characters.")]
        public string? DocumentNumber { get; set; }

        [Required(ErrorMessage = "VerificationId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "VerificationId must be a valid verification reference.")]
        public long VerificationId { get; set; }

        [Required(ErrorMessage = "DocumentTypeId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "DocumentTypeId must be a valid document type reference.")]
        public int DocumentTypeId { get; set; }

        [StringLength(500, ErrorMessage = "DocumentPath cannot exceed 500 characters.")]
        public string? DocumentPath { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? VerificationName { get; set; }
        public string? DocumentTypeName { get; set; }
    }
}