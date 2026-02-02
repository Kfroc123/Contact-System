using KennyContact.Context;
using KennyContact.Models;
using System.Linq.Expressions;

namespace KennyContact.Interface.Repository
{
    public interface IUserRepository : IBaseRepository
    {
       public Task<User> Get(int id);
       Task<User> GetUserByEmail(string email);
       Task<bool> Any(Expression<Func<User, bool>> expression);
    }
}
