using System.ComponentModel.DataAnnotations;

namespace KennyContact.Models.DTOs.Contacts
{
    public class ContactDTO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public DateTime DateCreated { get; set; }
    }
    public class CreateContactRequestModel
    {
        public int UserId {  get; set; }
        public string? Name { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }
    public class UpdateContactRequestModel
    {
        public string? Name { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }
}
