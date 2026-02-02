using KennyContact.Models;

namespace KennyContact.Contracts
{
    public interface IIdentityService
    {
   
            string GenerateSalt();

            public string GetPasswordHash(string password, string salt = null);
            Task<User> FindByNameAsync(string userName);
            Task<User> FindUserAsync(string userName);
            //bool CheckPasswordAsync(User user, string password);
            public Task<User> GetLoggedInUser();
    }
}
