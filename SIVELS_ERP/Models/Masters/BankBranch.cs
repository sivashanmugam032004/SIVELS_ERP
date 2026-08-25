using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models.Masters
{
    [Table("BANKBRANCHMASTER")]
    public class BankBranch
    {
        [Key]
        public int BankBranchId { get; set; }

        public int? BankId { get; set; }

        [MaxLength(20)]
        public string? BranchCode { get; set; }

        [MaxLength(200)]
        public string? BranchName { get; set; }

        public int? CityId { get; set; }

        [MaxLength(20)]
        public string? PhoneNo { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        public bool? IsActive { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}