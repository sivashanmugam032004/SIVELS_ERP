using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("MARITALSTATUSMASTER")]
    public class MaritalStatusMaster
    {
        [Key]
        public int MaritalStatusId { get; set; }

        [MaxLength(10)]
        public string? MaritalStatusCode { get; set; }

        [MaxLength(50)]
        public string? MaritalStatusName { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}