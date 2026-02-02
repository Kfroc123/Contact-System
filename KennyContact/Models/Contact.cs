using System.ComponentModel.DataAnnotations;

namespace KennyContact.Models
{
    public class Contact
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string? Name  { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public User? User {get; set;}
        public int UserId { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
