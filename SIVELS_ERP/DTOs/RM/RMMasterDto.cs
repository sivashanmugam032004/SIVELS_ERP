namespace SIVELS_ERP.DTOs.RM
{
    public class RMMasterDto
    {
        public long RMId { get; set; }
        public string RMCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }

        public int? GenderId { get; set; }
        public string? GenderName { get; set; }

        public string? Address { get; set; }

        public int? StateId { get; set; }
        public string? StateName { get; set; }

        public int? CityId { get; set; }
        public string? CityName { get; set; }

        public string? Pincode { get; set; }
        public string MobileNumber { get; set; } = string.Empty;
        public string? EmailAddress { get; set; }
        public string? Branch { get; set; }
        public DateTime? DateJoined { get; set; }
        public string? AadharDocumentPath { get; set; }
        public string? AccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? ProfileImagePath { get; set; }
        public bool IsActive { get; set; } = true;
        public long? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}