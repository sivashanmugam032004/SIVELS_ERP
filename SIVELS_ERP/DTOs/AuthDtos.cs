namespace SIVELS_ERP.DTOs
{
    public class UserLoginRequest
    {
        public string MobileNumber { get; set; }
    }

    public class LoginResponseDto
    {
        public string Message { get; set; } = "Login successful";
        public int UserId { get; set; }
        public string MobileNumber { get; set; } = string.Empty;
        public CustomerResponseDto? Customer { get; set; }
    }

    public class CustomerResponseDto
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
    }
}