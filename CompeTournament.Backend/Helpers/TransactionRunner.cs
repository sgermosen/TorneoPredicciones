namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class TransactionRunner : ITransactionRunner
    {
        private const int MaxAttempts = 4;

        private readonly ApplicationDbContext _context;

        public TransactionRunner(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<ServiceResult<T>> RunAsync<T>(Func<Task<ServiceResult<T>>> operation) => ExecuteAsync(operation);

        public Task<ServiceResult> RunAsync(Func<Task<ServiceResult>> operation) => ExecuteAsync(operation);

        private async Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> operation) where TResult : ServiceResult
        {
            if (_context.Database.CurrentTransaction != null)
            {
                return await operation();
            }

            for (var attempt = 1; ; attempt++)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var result = await operation();
                    if (result.Succeeded)
                    {
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    else
                    {
                        await transaction.RollbackAsync();
                        _context.ChangeTracker.Clear();
                    }

                    return result;
                }
                catch (DbUpdateException) when (attempt < MaxAttempts)
                {
                    await transaction.RollbackAsync();
                    _context.ChangeTracker.Clear();
                }
            }
        }
    }
}
