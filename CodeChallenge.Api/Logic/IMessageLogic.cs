using CodeChallenge.Contracts;
using CodeChallenge.Logic;
using CodeChallenge.Models;

namespace CodeChallenge.Logic;

public interface IMessageLogic
{
    Result GetAll(Guid organizationId);
    Result GetById(Guid organizationId, Guid id);
    Result Create(Guid organizationId, CreateMessageRequest request);
    Result Update(Guid organizationId, Guid id, UpdateMessageRequest request);
    Result Delete(Guid organizationId, Guid id);
}
