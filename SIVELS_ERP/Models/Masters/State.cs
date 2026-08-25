using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("STATEMASTER")]
    public class State
    {
        [Key]
        public int StateId { get; set; }

        public int CountryId { get; set; }

        [MaxLength(10)]
        public string? StateCode { get; set; }

        [MaxLength(100)]
        public string? StateName { get; set; }

        [MaxLength(5)]
        public string? GSTStateCode { get; set; }

        public bool? IsActive { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}