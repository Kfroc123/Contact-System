using KennyContact.Contracts;
using System.Linq.Expressions;

namespace KennyContact.Interface.Repository
{
    public interface IBaseRepository
    {
        Task<T> Get<T>(Expression<Func<T, bool>> expression) where T : BaseEntities;
    }
}
