using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("CITYMASTER")]
    public class City
    {
        [Key]
        public int CityId { get; set; }

        public int? DistrictId { get; set; }

        public int? StateId { get; set; }

        [MaxLength(20)]
        public string? CityCode { get; set; }

        [MaxLength(100)]
        public string? CityName { get; set; }

        [MaxLength(10)]
        public string? Pincode { get; set; }

        public bool? IsMetro { get; set; }

        public bool? IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}