using CodeChallenge.Api.Models;
using CodeChallenge.Models;

namespace CodeChallenge.Api.Repositories;

public interface IMessageRepository
{
    IEnumerable<Message> GetAll(Guid organizationId);
    Message? Get(Guid organizationId, Guid id);
    void Add(Message message);
    void Update(Message message);
    void Delete(Message message);
}
