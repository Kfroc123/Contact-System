namespace KennyContact.Models.DTOs.Users
{
    public class UserDto
    {
        public int Id { get; set; }
        public DateTime DateCreated { get; set; }
        //public DateTime DateModified { get; set; }
        public string? UserName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public ICollection<Contact>? Contacts { get; set; } = [];
    }
}
