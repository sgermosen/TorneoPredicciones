namespace CompeTournament.Backend.Helpers
{
    public enum ServiceError
    {
        None,
        Invalid,
        NotFound,
        Forbidden,
        Conflict
    }

    public class ServiceResult
    {
        public ServiceError Error { get; protected set; }

        public string Message { get; protected set; }

        public bool Succeeded => Error == ServiceError.None;

        public static ServiceResult Ok() => new ServiceResult();

        public static ServiceResult Fail(ServiceError error, string message) =>
            new ServiceResult { Error = error, Message = message };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T Value { get; private set; }

        public static ServiceResult<T> Ok(T value) => new ServiceResult<T> { Value = value };

        public static new ServiceResult<T> Fail(ServiceError error, string message) =>
            new ServiceResult<T> { Error = error, Message = message };

        public static ServiceResult<T> From(ServiceResult result) => Fail(result.Error, result.Message);
    }
}
