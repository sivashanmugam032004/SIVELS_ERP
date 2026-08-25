using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.RM
{
    [Table("ApplicationKYCDocuments")]
    public class ApplicationKYCDocuments
    {
        [Key]
        [Column("KYCDocumentId")]
        public long ApplicationKYCDocumentId { get; set; }

        [Required]
        public long ApplicationProductDetailsId { get; set; }

        [MaxLength(4)]
        public string? AadhaarLastFourDigits { get; set; }

        [MaxLength(20)]
        public string? PANCardNo { get; set; }

        [MaxLength(50)]
        public string? DocumentNumber { get; set; }

        [Required]
        public long VerificationId { get; set; }

        [Required]
        public int DocumentTypeId { get; set; }

        [MaxLength(500)]
        public string? DocumentPath { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}