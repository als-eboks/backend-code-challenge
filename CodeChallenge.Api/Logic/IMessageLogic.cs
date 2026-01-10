using CodeChallenge.Api.Models;

namespace CodeChallenge.Api.Logic;

public interface IMessageLogic
{
    Task<Result<Message>> CreateMessageAsync(Guid organizationId, CreateMessageRequest request);
    Task<Result<Message>> UpdateMessageAsync(Guid organizationId, Guid id, UpdateMessageRequest request);
    Task<Result<Message>> DeleteMessageAsync(Guid organizationId, Guid id);
    Task<Message?> GetMessageAsync(Guid organizationId, Guid id);
    Task<IEnumerable<Message>> GetAllMessagesAsync(Guid organizationId);
}
