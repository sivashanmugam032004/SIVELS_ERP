using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.RM
{
    [Table("ApplicationPersonalInformation")]
    public class ApplicationPersonalInformation
    {
        [Key]
        public long PersonalInformationId { get; set; }

        [Required]
        public long ApplicationKYCDocumentId { get; set; }

        [Required]
        public int RelationshipId { get; set; }

        [Required]
        public int TitleId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? MiddleName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? FatherSpouseName { get; set; }

        public int? CasteId { get; set; }

        [Required]
        public int GenderId { get; set; }

        public int? MaritalStatusId { get; set; }

        [MaxLength(15)]
        public string? MobileNumber { get; set; }

        [MaxLength(150)]
        public string? EmailId { get; set; }

        public int? ReligionId { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(150)]
        public string? MothersMaidenName { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}