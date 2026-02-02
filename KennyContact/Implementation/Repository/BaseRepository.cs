using KennyContact.Context;
using KennyContact.Contracts;
using KennyContact.Interface.Repository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace KennyContact.Implementation.Repository
{
    public class BaseRepository : IBaseRepository
    {
        protected readonly ContactContext _context;
        public BaseRepository(ContactContext context)
        {
            _context = context;
        }
        public virtual async Task<T> Get<T>(Expression<Func<T, bool>> expression) where T : BaseEntities
        {
             return await _context.Set<T>().FirstOrDefaultAsync(expression);
        }
    }
}
