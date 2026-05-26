namespace DDD_Architecture.Shared.Result
{
    public class Result
    {
        public bool Success { get; init; }

        public string? Error { get; init; }

        public Result() { }

        public Result(bool success, string? error)
        {
            Success = success;
            Error = error;
        }

        public static Result Ok()
        {
            return new Result(true, null);
        }

        public static Result Fail(string error)
        {
            return new Result(false, error);
        }
    }

    public class Result<T> : Result
    {
        public T? Data { get; init; }

        public Result(bool success, T data) : base(success, null)
        {
            Data = data;
        }

        public Result(bool success, string? error) : base(success, error)
        {

        }

        public static Result<T> Ok(T data)
        {
            return new Result<T>(true, data);
        }

        public new static Result<T> Fail(
            string error)
        {
            return new Result<T>(false, error);
        }
    }
}
