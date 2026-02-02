namespace KennyContact.Models.DTOs.Users
{
    public class CreateUserRequestModel
    {
        public string? UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string ConfirmPassword { get; set; } 
        public DateTime DateCreated { get; set; }
    }
}
