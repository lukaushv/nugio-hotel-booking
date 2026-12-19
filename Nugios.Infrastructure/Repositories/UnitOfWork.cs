using Microsoft.EntityFrameworkCore;
using Nugios.Application.Interfaces;
using Nugios.Infrastructure.Database;
 
namespace Nugios.Infrastructure.Repositories
{
    public class UnitOfWork(BookingDbContext dbContext) : IUnitOfWork
    {
        public async Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
        {
            var strategy = dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async t =>
            {
                dbContext.ChangeTracker.Clear();
                await using var transaction = await dbContext.Database.BeginTransactionAsync(t);
                var result = await action(t);
                await transaction.CommitAsync(t);
                return result;

            }, cancellationToken);
        }
    }
}
