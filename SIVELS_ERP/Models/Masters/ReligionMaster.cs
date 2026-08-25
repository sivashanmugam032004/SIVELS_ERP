// Models/Masters/ReligionMaster.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SivelsERP.Models.Masters
{
    [Table("RELIGIONMASTER")]
    public class ReligionMaster
    {
        [Key]
        public int ReligionId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ReligionName { get; set; }

        [Required]
        [MaxLength(30)]
        public string ReligionCode { get; set; }

        public bool IsActive { get; set; } = true;

        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}