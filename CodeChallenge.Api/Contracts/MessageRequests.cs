namespace CodeChallenge.Contracts;

public record CreateMessageRequest(string Title, string Content);

public record UpdateMessageRequest(string Title, string Content);
