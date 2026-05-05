
using KennyContact.Models;
using KennyContact.Models.DTOs;
using KennyContact.Models.DTOs.Contacts;

namespace KennyContact.Interface.Service
{
    public interface IContactService
    {
        public Task<BaseResponse<bool>> AddContact(CreateContactRequestModel request);
        public Task<BaseResponse<bool>> DeleteContact(int id);
        public Task<BaseResponse<ContactDTO>> GetContactById(int id);
        public Task<ContactDTO?> GetContact(int id);

        Task<BaseResponse<IEnumerable<ContactDTO>>> GetAllContactAsync();
        Task<ContactDTO?> UpdateContact(int id, UpdateContactRequestModel model);
    }
}
