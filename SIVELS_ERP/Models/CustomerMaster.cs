using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIVELS_ERP.Models
{
    public class CustomerMaster
    {
        [Key]
        public int CustomerId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }

        public string MobileNumber { get; set; }
        public string Email { get; set; }

        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }

        public string? EmployerName { get; set; }
        public string? Designation { get; set; }
        public decimal? Salary { get; set; }

        public string? GSTNumber { get; set; }
        public string? AnnualTurnover { get; set; }
        public string? NatureOfBusiness { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public User User { get; set; }
    }
}