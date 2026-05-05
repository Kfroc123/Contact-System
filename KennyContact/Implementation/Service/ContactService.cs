using KennyContact.Interface.Repository;
using KennyContact.Interface.Service;
using KennyContact.Models;
using KennyContact.Models.DTOs;
using KennyContact.Models.DTOs.Contacts;
using Microsoft.EntityFrameworkCore;

namespace KennyContact.Implementation.Services
{
    public class ContactServices : IContactService
    {
        private readonly ILogger<ContactServices> _logger;
        private readonly IContactRepository _contactRepository;
        private readonly IUserRepository _userRepository;
        public ContactServices(ILogger<ContactServices> logger, IContactRepository contactRepository, IUserRepository userRepository)
        {
            _userRepository = userRepository;
            _logger = logger;
            _contactRepository = contactRepository;
        }

        public async Task<BaseResponse<bool>> AddContact(CreateContactRequestModel request)
        {
            if (request == null)
            {
                return new BaseResponse<bool>
                {
                    Message = "Fields cannot be empty",
                    Status = false,
                };
            }

            var getUser = await _userRepository.Get<User>(i => i.Id == request.UserId);

            if (getUser == null)
            {
                _logger.LogError("Create Contact Failed: user not found");
                return new BaseResponse<bool>
                {
                    Message = "Unable to create contact for the current user",
                    Status = false
                };
            }

            var newContact = new Contact
            {
                UserId = getUser.Id,
                Email = request.Email,
                Address = request.Address,
                Phone = request.Phone,
                Name = request.Name,
                Notes = request.Notes,
                DateCreated = DateTime.UtcNow,
            };
            var createContact = await _contactRepository.AddContact(newContact);
            if (createContact == null)
            {
                _logger.LogError("Create Contact Failed");
                return new BaseResponse<bool>
                {
                    Message = "Create Contact Failed",
                    Status = false
                };
            }
            _logger.LogInformation("Create Contact Success");
            return new BaseResponse<bool>
            {
                Message = "Create Contact Success",
                Status = true,

            };
        }

        public async Task<BaseResponse<bool>> DeleteContact(int id)
        {
            var getNote = await _contactRepository.GetContactById(id);
            if (getNote == null)
            {
                _logger.LogError($"Contact with id {id} not found");
                return new BaseResponse<bool>
                {
                    Message = $"Contact with id {id} not found",
                    Status = false
                };
            }

            var deleteContact = await _contactRepository.DeleteContact(id);
            if (deleteContact)
            {
                _logger.LogInformation("Delete Contact Success");
                return new BaseResponse<bool>
                {
                    Message = "Delete Contact Success",
                    Status = true
                };
            }
            _logger.LogError("Delete Note Failed");
            return new BaseResponse<bool>
            {
                Message = "Delete Note Failed",
                Status = false
            };
        }
        public async Task<BaseResponse<IEnumerable<ContactDTO>>> GetAllContactAsync()
        {
            var getAllContact = await _contactRepository.GetAllContact();
            if (!getAllContact.Any())
            {
                _logger.LogError($"No Contact found");
                return new BaseResponse<IEnumerable<ContactDTO>>
                {
                    Message = $"No Contact found",
                    Status = false,
                    Data = Enumerable.Empty<ContactDTO>(),
                };
            }
            _logger.LogInformation("All Contact fetched successfully");
            return new BaseResponse<IEnumerable<ContactDTO>>
            {
                Message = "All Contact fetched successfully",
                Status = true,
                Data = getAllContact.Select(dpt => new ContactDTO
                {
                    Id = dpt.Id,
                    Address = dpt.Address,
                    Email = dpt.Email,
                    Name = dpt.Name,
                    Phone = dpt.Phone,
                    Notes = dpt.Notes,
                    DateCreated = dpt.DateCreated,
                }).ToList()
            };
        }

        public async Task<BaseResponse<ContactDTO>> GetContactById(int id)
        {
            var getContact = await _contactRepository.GetContactById(id);
            if (getContact == null)
            {
                _logger.LogError($"Contact with id {id} not found");
                return new BaseResponse<ContactDTO>
                {
                    Message = $"Note with id {id} not found",
                    Status = false,
                };
            }
            _logger.LogInformation("Note fetched successfully");
            return new BaseResponse<ContactDTO>
            {
                Message = "Contact fetched successfully",
                Status = true,
                Data = new ContactDTO
                {
                    Id = getContact.Id,
                    Address = getContact.Address,
                    Email = getContact.Email,
                    Name = getContact.Name,
                    Phone = getContact.Phone,
                    Notes = getContact.Notes,
                    DateCreated = getContact.DateCreated,
                }
            };
        }
        public async Task<ContactDTO?> GetContact(int id)
        {
            var getContact = await _contactRepository.GetContactById(id);
            if (getContact == null)
            {
                _logger.LogError($"Contact with id {id} not found");
                return null;
            }
            _logger.LogInformation("Contact fetched successfully");
            return new ContactDTO
            {
                Id = getContact.Id,
                Address = getContact.Address,
                Email = getContact.Email,
                Name = getContact.Name,
                Phone = getContact.Phone,
                Notes = getContact.Notes,
                DateCreated = getContact.DateCreated,
            };
        }
        public async Task<ContactDTO?> UpdateContact(int id, UpdateContactRequestModel request)
        {
            var getContact = await _contactRepository.GetContactById(id);
            if (getContact == null)
            {
                _logger.LogError($"Contact with id {id} not found");
                return null;
            }

            getContact.Address = request.Address;
            getContact.Email = request.Email;
            getContact.Name = request.Name;
            getContact.Phone = request.Phone;
            getContact.Notes = request.Notes;


            var updateContact = await _contactRepository.UpdateContact(getContact);
            _logger.LogInformation("Note update successfully");
            return new ContactDTO
            {
                Id = updateContact.Id,
                Name = updateContact.Name,
                Address = updateContact.Address,
                Email = updateContact.Email,
                Phone = updateContact.Phone,
                Notes = updateContact.Notes,
                DateCreated = updateContact.DateCreated,
            };
        }
    }
}
