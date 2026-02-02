using KennyContact.Models;

namespace KennyContact.Interface.Repository
{
    public interface IContactRepository
    {
        public Task<Contact> AddContact(Contact Contact);
        public Task<bool> DeleteContact(int id);
        public Task<Contact> GetContactById(int id);

        Task<List<Contact>> GetAllContact();

        Task<Contact> UpdateContact(Contact contact);
    }
}
