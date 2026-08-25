using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("DistrictMaster")]
    public class DistrictMaster
    {
        [Key]
        public int DistrictId { get; set; }

        public int StateId { get; set; }

        [MaxLength(20)]
        public string? DistrictCode { get; set; }

        [MaxLength(100)]
        public string? DistrictName { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}