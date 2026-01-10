

using CodeChallenge.Api.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CodeChallenge.Api.Logic;

public enum ResultType
{
    Success,
    ValidationError,
    NotFound,
    Conflict
}
public class Result<T>
{
    public ResultType Type { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }


    public static Result<T> Fail(ResultType type, string error)
    {
        if (type == ResultType.Success)
            throw new ArgumentException("Fail result cannot be Success");

        return new Result<T>
        {
            Type = type,
            Error = error
        };
    }

    public static Result<T> Ok(T data)
    {
        return new Result<T>
        {
            Type = ResultType.Success,
            Data = data
        };
    }

   
}
