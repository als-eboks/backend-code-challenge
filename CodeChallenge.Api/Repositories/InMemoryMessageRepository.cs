using CodeChallenge.Api.Models;
using CodeChallenge.Models;

namespace CodeChallenge.Api.Repositories;

public class InMemoryMessageRepository : IMessageRepository
{
    private readonly List<Message> _messages = new();

    public IEnumerable<Message> GetAll(Guid organizationId) =>
        _messages.Where(m => m.OrganizationId == organizationId);

    public Message? Get(Guid organizationId, Guid id) =>
        _messages.FirstOrDefault(m => m.OrganizationId == organizationId && m.Id == id);

    public void Add(Message message) => _messages.Add(message);

    public void Update(Message message)
    {
        var index = _messages.FindIndex(m => m.Id == message.Id);
        if (index >= 0)
            _messages[index] = message;
    }

    public void Delete(Message message) => _messages.Remove(message);
}
