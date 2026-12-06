using Core.Shared.ResultModels;

namespace Core.Shared.ResultModelsl; 

public class Result
{
    protected Result(bool isSuccess, ErrorModel? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    protected Result()
    {
        IsSuccess = true;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ErrorModel? Error { get; }


    public static Result Success() => new Result();
    public static Result Failure(ErrorModel error) => new Result(false, error);
}


public class Result<T> : Result
{
    private readonly T? _value;
    protected Result(T value) : base(true, null)
    {
        _value = value;
    }
    protected Result(ErrorModel error) : base(false, error)
    {
        _value = default;
    }
    public T Value
    {
        get
        {
            if (IsFailure)
                throw new InvalidOperationException("Cannot access the value of a failed result.");
            return _value!;
        }
    }
    public static Result<T> Success(T value) => new Result<T>(value);
    public static new Result<T> Failure(ErrorModel error) => new Result<T>(error);
}
