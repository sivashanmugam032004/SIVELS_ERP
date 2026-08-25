using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.RM
{
    [Table("RMMaster")]
    public class RMMaster
    {
        [Key]
        public long RMId { get; set; }

        [Required]
        [MaxLength(30)]
        public string RMCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        public int? GenderId { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        // Was: string? State  -> table has StateId INT FK to StateMaster
        public int? StateId { get; set; }

        // Was: string? City  -> table has CityId INT FK to CityMaster
        public int? CityId { get; set; }

        [MaxLength(10)]
        public string? Pincode { get; set; }

        [Required]
        [MaxLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? EmailAddress { get; set; }

        [MaxLength(100)]
        public string? Branch { get; set; }

        public DateTime? DateJoined { get; set; }

        // NOTE: not present on the current RMMaster table yet - see migration/ALTER TABLE note.
        [MaxLength(500)]
        public string? AadharDocumentPath { get; set; }

        [MaxLength(20)]
        public string? AccountNumber { get; set; }

        [MaxLength(11)]
        public string? IFSCCode { get; set; }

        // NOTE: not present on the current RMMaster table yet - see migration/ALTER TABLE note.
        [MaxLength(500)]
        public string? ProfileImagePath { get; set; }

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}