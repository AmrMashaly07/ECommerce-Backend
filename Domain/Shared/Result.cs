namespace Domain.Shared;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }


    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None ||
            !isSuccess && error == Error.None)
        {
            throw new ArgumentException("Invalid result state.", nameof(error));
        }
        IsSuccess = isSuccess;
        Error = error;
    }


    public static Result Success() => new Result(true, Error.None);
    public static Result Failure(Error error) => new Result(false, error);
}


    public class Result<TValue> : Result
    {
        public TValue? Value { get; }

    protected internal Result(bool isSuccess, Error error, TValue value) : base(isSuccess, error)
        {
            Value = value;
        }

    public static Result<TValue> Success(TValue value) => new(true, Error.None, value);
        public static new Result<TValue> Failure(Error error) => new(false, error, default!);
    }

