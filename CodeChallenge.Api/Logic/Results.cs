namespace CodeChallenge.Logic;

public abstract record Result;

public record Success<T>(T Value) : Result;

public record NotFound(string Message) : Result;

public record Conflict(string Message) : Result;

public record ValidationError(string Message) : Result;
