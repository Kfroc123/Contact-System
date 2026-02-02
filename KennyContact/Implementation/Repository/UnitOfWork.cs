using KennyContact.Context;
using KennyContact.Interface.Repository;
using Microsoft.EntityFrameworkCore.Storage;

namespace KennyContact.Implementation.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ContactContext _context;

        public UnitOfWork(ContactContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public IExecutionStrategy CreateExecutionStrategy()
        {
            return _context.Database.CreateExecutionStrategy();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
