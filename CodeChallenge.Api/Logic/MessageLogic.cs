using CodeChallenge.Api.Repositories;
using CodeChallenge.Contracts;
using CodeChallenge.Models;

namespace CodeChallenge.Logic;

public class MessageLogic : IMessageLogic
{
    private readonly IMessageRepository _repository;

    public MessageLogic(IMessageRepository repository)
    {
        _repository = repository;
    }

    public Result GetAll(Guid organizationId) =>
        new Success<IEnumerable<Message>>(_repository.GetAll(organizationId));

    public Result GetById(Guid organizationId, Guid id)
    {
        var message = _repository.Get(organizationId, id);
        return message is null
            ? new NotFound("Message not found")
            : new Success<Message>(message);
    }

    public Result Create(Guid organizationId, CreateMessageRequest request)
    {
        var validation = Validate(request.Title, request.Content);
        if (validation is not null)
            return validation;

        if (TitleExists(organizationId, request.Title))
            return new Conflict("Title must be unique per organization");

        var message = new Message
        {
            OrganizationId = organizationId,
            Title = request.Title,
            Content = request.Content
        };

        _repository.Add(message);
        return new Success<Message>(message);
    }

    public Result Update(Guid organizationId, Guid id, UpdateMessageRequest request)
    {
        var existing = _repository.Get(organizationId, id);
        if (existing is null)
            return new NotFound("Message not found");

        if (!existing.IsActive)
            return new ValidationError("Inactive messages cannot be updated");

        var validation = Validate(request.Title, request.Content);
        if (validation is not null)
            return validation;

        if (TitleExists(organizationId, request.Title, id))
            return new Conflict("Title must be unique per organization");

        existing.Title = request.Title;
        existing.Content = request.Content;
        existing.UpdatedAt = DateTime.UtcNow;

        _repository.Update(existing);
        return new Success<Message>(existing);
    }

    public Result Delete(Guid organizationId, Guid id)
    {
        var message = _repository.Get(organizationId, id);
        if (message is null)
            return new NotFound("Message not found");

        if (!message.IsActive)
            return new ValidationError("Inactive messages cannot be deleted");

        message.IsActive = false;
        message.UpdatedAt = DateTime.UtcNow;

        _repository.Update(message);
        return new Success<object>(new { });
    }

    private static ValidationError? Validate(string title, string content)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length < 3 || title.Length > 200)
            return new ValidationError("Title must be between 3 and 200 characters");

        if (content.Length < 10 || content.Length > 1000)
            return new ValidationError("Content must be between 10 and 1000 characters");

        return null;
    }

    private bool TitleExists(Guid orgId, string title, Guid? excludeId = null) =>
        _repository.GetAll(orgId)
            .Any(m => m.Title == title && m.Id != excludeId);
}
