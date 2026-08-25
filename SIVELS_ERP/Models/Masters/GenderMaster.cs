using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("GENDERMASTER")]
    public class GenderMaster
    {
        [Key]
        public int GenderId { get; set; }

        [MaxLength(10)]
        public string? GenderCode { get; set; }

        [MaxLength(50)]
        public string? GenderName { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}