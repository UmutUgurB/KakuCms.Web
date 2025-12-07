namespace KakuCms.Application.Common
{
    public class Result
    {
        protected Result(bool succeeded, IEnumerable<string> errors)
        {
            Succeeded = succeeded;
            Errors = errors.ToArray();
        }

        public bool Succeeded { get; }
        public string[] Errors { get; }
        public bool IsSuccess => Succeeded;
        public string Error => Errors.Length > 0 ? string.Join(", ", Errors) : string.Empty;

        public static Result Success() => new Result(true, Array.Empty<string>());

        public static Result Failure(params string[] errors)
            => new Result(false, errors);

        public static Result Failure(IEnumerable<string> errors)
            => new Result(false, errors);
    }

    public class Result<T> : Result
    {
        private Result(bool succeeded, T? data, IEnumerable<string> errors)
            : base(succeeded, errors)
        {
            Data = data;
        }

        public T? Data { get; }

        public static Result<T> Success(T data)
            => new Result<T>(true, data, Array.Empty<string>());

        public new static Result<T> Failure(params string[] errors)
            => new Result<T>(false, default, errors);

        public new static Result<T> Failure(IEnumerable<string> errors)
            => new Result<T>(false, default, errors);
    }
}
