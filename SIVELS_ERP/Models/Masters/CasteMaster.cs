// Models/Masters/CasteMaster.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SivelsERP.Models.Masters
{
    [Table("CASTEMASTER")]
    public class CasteMaster
    {
        [Key]
        public int CasteId { get; set; }

        [Required]
        [ForeignKey(nameof(Religion))]
        public int ReligionId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CasteCategory { get; set; }

        [Required]
        [MaxLength(100)]
        public string CasteName { get; set; }

        [Required]
        [MaxLength(20)]
        public string ReservationCategory { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        [MaxLength(30)]
        public string CasteCode { get; set; }

        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public ReligionMaster Religion { get; set; }
    }
}