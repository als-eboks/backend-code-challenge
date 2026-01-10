

using CodeChallenge.Api.Models;

namespace CodeChallenge.Api.Logic;

public abstract record Result
{
    internal static Result Conflict(string v)
    {
        return Conflict(v);
    }

    internal static Result Success(Message created)
    {
        return Success(created);
    }

    internal static async Task<Result> ValidationError(string v)
    {
       return await ValidationError(v);
    }
}

public record Success : Result;
public record Created<T>(T Value) : Result;
public record Updated : Result;
public record Deleted : Result;
public record NotFound(string Message) : Result;
public record Conflict(string Message) : Result;
public record ValidationError(Dictionary<string, string[]> Errors) : Result;
