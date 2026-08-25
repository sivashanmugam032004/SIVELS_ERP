using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("CountryMaster")]
    public class CountryMaster
    {
        [Key]
        public int CountryId { get; set; }

        [MaxLength(10)]
        public string? CountryCode { get; set; }

        [MaxLength(100)]
        public string? CountryName { get; set; }

        [MaxLength(50)]
        public string? Nationality { get; set; }

        [MaxLength(10)]
        public string? ISDCode { get; set; }

        [MaxLength(10)]
        public string? CurrencyCode { get; set; }

        [MaxLength(50)]
        public string? TimeZone { get; set; }

        public bool IsActive { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}