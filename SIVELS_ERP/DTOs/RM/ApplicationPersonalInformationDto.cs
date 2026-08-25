using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.DTOs.RM
{
    public class ApplicationPersonalInformationDto
    {
        public long PersonalInformationId { get; set; }

        [Required(ErrorMessage = "ApplicationKYCDocumentId is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "ApplicationKYCDocumentId must be a valid KYC document reference.")]
        public long ApplicationKYCDocumentId { get; set; }

        [Required(ErrorMessage = "RelationshipId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "RelationshipId must be a valid relationship reference.")]
        public int RelationshipId { get; set; }

        [Required(ErrorMessage = "TitleId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "TitleId must be a valid title reference.")]
        public int TitleId { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        [StringLength(100, ErrorMessage = "FirstName cannot exceed 100 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "MiddleName cannot exceed 100 characters.")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "LastName is required.")]
        [StringLength(100, ErrorMessage = "LastName cannot exceed 100 characters.")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "FatherSpouseName cannot exceed 150 characters.")]
        public string? FatherSpouseName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "CasteId must be a valid caste reference.")]
        public int? CasteId { get; set; }

        [Required(ErrorMessage = "GenderId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "GenderId must be a valid gender reference.")]
        public int GenderId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "MaritalStatusId must be a valid marital status reference.")]
        public int? MaritalStatusId { get; set; }

        [StringLength(15, ErrorMessage = "MobileNumber cannot exceed 15 characters.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "MobileNumber must be a valid 10-digit Indian mobile number starting with 6-9.")]
        public string? MobileNumber { get; set; }

        [StringLength(150, ErrorMessage = "EmailId cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "EmailId format is invalid.")]
        public string? EmailId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ReligionId must be a valid religion reference.")]
        public int? ReligionId { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(150, ErrorMessage = "MothersMaidenName cannot exceed 150 characters.")]
        public string? MothersMaidenName { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Read-only, resolved on GET responses only
        public string? RelationshipName { get; set; }
        public string? TitleName { get; set; }
        public string? CasteName { get; set; }
        public string? GenderName { get; set; }
        public string? MaritalStatusName { get; set; }
        public string? ReligionName { get; set; }
    }
}