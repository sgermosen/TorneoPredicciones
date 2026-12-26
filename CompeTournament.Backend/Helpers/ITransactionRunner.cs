namespace CompeTournament.Backend.Helpers
{
    using System;
    using System.Threading.Tasks;

    public interface ITransactionRunner
    {
        Task<ServiceResult<T>> RunAsync<T>(Func<Task<ServiceResult<T>>> operation);

        Task<ServiceResult> RunAsync(Func<Task<ServiceResult>> operation);
    }
}
