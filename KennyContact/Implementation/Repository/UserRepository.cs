using KennyContact.Context;
using KennyContact.Interface.Repository;
using KennyContact.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace KennyContact.Implementation.Repository
{
    public class UserRepository : BaseRepository, IUserRepository 
    {
      
        public UserRepository(ContactContext context) : base(context)
        {
           
        }

        public async Task<bool> Any(Expression<Func<User, bool>> expression)
        {
            return await _context.Set<User>()
                 .AnyAsync(expression);
        }

        public async Task<User> Get(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<User> GetUserByEmail(string email)
        {
            return await _context.Set<User>()
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
