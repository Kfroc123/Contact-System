using KennyContact.Contracts;
using KennyContact.Interface.Repository;
using KennyContact.Interface.Service;
using KennyContact.Models;
using KennyContact.Models.DTOs;
using KennyContact.Models.DTOs.Users;
using Microsoft.AspNetCore.Identity;

namespace KennyContact.Implementation.Service
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;
        private readonly IIdentityService _identityService;
        private readonly UserManager<User> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository,
            UserManager<User> userManager,
            ILogger<UserService> logger,
             IIdentityService identityService,
             IUnitOfWork unitOfWork
            )
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _logger = logger;
            _identityService = identityService;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<bool>> CreateAsync(CreateUserRequestModel request)
        {
            var userExist = await _userRepository.Any(u => u.Email == request.Email);
            if (userExist)
            {
                _logger.LogError("User with email already exist");
                return new BaseResponse<bool>
                {
                    Message = "User with email already exist",
                    Status = false
                };
            }
            if (request.PasswordHash != request.ConfirmPassword) return new BaseResponse<bool>
            {
                Message = "Password doesnt match!",
                Status = false,
            };
            (var passwordResult, var message) = ValidatePassword(request.PasswordHash);
            if (!passwordResult) return new BaseResponse<bool> { Message = message, Status = false };
            var createUser = new User
            {
                Email = request.Email,
                UserName = request.UserName,
                ConfirmPassword = request.ConfirmPassword,
                PasswordHash = _identityService.GetPasswordHash(request.PasswordHash),
                DateCreated = DateTime.UtcNow
            };

            var newUserResult = await _userManager.CreateAsync(createUser);
            if (!newUserResult.Succeeded)
            {
                throw new Exception("User creation failed: " + string.Join(", ", newUserResult.Errors.Select(e => e.Description)));
            }

            await _unitOfWork.SaveChangesAsync();

            return new BaseResponse<bool>
            {
                Message = "User created successfully",
                Status = true
            };
        }

        public Task<BaseResponse<UserDto>> GetUserByEmail(string email, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<BaseResponse<LoginResponseModel>> LoginAsync(LoginRequestModel request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByEmail(request.Email);
            if (user == null)
            {
                _logger.LogError("Invalid credentials");
                return new BaseResponse<LoginResponseModel>
                {
                    Message = "Invalid credentials",
                    Status = false
                };
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                _logger.LogError("Invalid credentials");
                return new BaseResponse<LoginResponseModel>
                {
                    Message = "Invalid credentials",
                    Status = false
                };
            }




            return new BaseResponse<LoginResponseModel>
            {
                Message = "Login successful",
                Status = true,
                Data = new LoginResponseModel
                {

                    UserId = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                }
            };

        }
        private static (bool, string?) ValidatePassword(string password)
        {
            // Minimum length of password
            int minLength = 8;

            // Maximum length of password
            int maxLength = 50;

            // Check for null or empty password
            if (string.IsNullOrEmpty(password))
            {
                return (false, "Password cannot be null or empty.");
            }

            // Check length of password
            if (password.Length < minLength || password.Length > maxLength)
            {
                return (false, $"Password must be between {minLength} and {maxLength} characters long.");
            }

            // Check for at least one uppercase letter, one lowercase letter, and one digit
            bool hasUppercase = false;
            bool hasLowercase = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUppercase = true;
                }
                else if (char.IsLower(c))
                {
                    hasLowercase = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
            }

            if (!hasUppercase || !hasLowercase || !hasDigit)
            {
                return (false, "Password must contain at least one uppercase letter, one lowercase letter, and one digit.");
            }

            // Check for any characters
            string invalidCharacters = @" !""#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
            if (password.IndexOfAny(invalidCharacters.ToCharArray()) == -1)
            {
                return (false, "Password must contain one or more characters.");
            }

            // Password is valid
            return (true, null);
        }
    }
}
