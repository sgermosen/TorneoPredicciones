namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class TransactionRunner : ITransactionRunner
    {
        private const int MaxAttempts = 12;
        private const int Deadlock = 1205;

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
                try
                {
                    return await AttemptAsync(operation);
                }
                catch (Exception exception) when (attempt < MaxAttempts && IsConflict(exception))
                {
                    _context.ChangeTracker.Clear();
                    await Task.Delay(Random.Shared.Next(5, 25) * attempt);
                }
            }
        }

        private async Task<TResult> AttemptAsync<TResult>(Func<Task<TResult>> operation) where TResult : ServiceResult
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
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

        private static bool IsConflict(Exception exception) =>
            exception is DbUpdateException || exception is SqlException { Number: Deadlock };
    }
}
