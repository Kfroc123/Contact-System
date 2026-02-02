using KennyContact.Contracts;

namespace KennyContact.Models
{
    public class User : BaseEntities
    {

        public string? UserName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public ICollection<Contact>? Contacts { get; set; } = [];
        public string ChangePassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new ArgumentException("Password cannot be empty", nameof(newPassword));
            }
            PasswordHash = newPassword;
            return PasswordHash;
        }
    }
}
