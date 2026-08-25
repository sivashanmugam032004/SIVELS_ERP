using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("EMPLOYMENTTYPEMASTER")]
    public class EmploymentTypeMaster
    {
        [Key]
        public int EmploymentTypeId { get; set; }

        [MaxLength(30)]
        public string? EmploymentCode { get; set; }

        [MaxLength(100)]
        public string? EmploymentTypeName { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}