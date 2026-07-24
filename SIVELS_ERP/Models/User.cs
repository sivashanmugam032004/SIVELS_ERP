using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string MobileNumber { get; set; }

        public bool IsMobileVerified { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public CustomerMaster? CustomerMaster { get; set; }
    }
}