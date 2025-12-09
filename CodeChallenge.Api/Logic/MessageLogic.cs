using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;

namespace CodeChallenge.Api.Logic
{
    public class MessageLogic : IMessageLogic
    {
        InMemoryMessageRepository inMemoryMessageRepository = new InMemoryMessageRepository();

        public Task<Result> CreateMessageAsync(Guid organizationId, CreateMessageRequest request)
        {
            if (organizationId.Equals(Guid.Empty))
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "OrganizationId", new[] { "Organization Id should not be null or empty" } } }));
            }

            var messages = inMemoryMessageRepository.GetAllByOrganizationAsync(organizationId);
            if (messages != null)
            {
                var titlePresent = messages.Result.FirstOrDefault(m => m.Title.ToLower() == request.Title.ToLower());

                if (titlePresent != null)
                {
                    return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title must be unique per organization" } } }));
                }

            }

            if (string.IsNullOrEmpty(request.Title) || request.Title.Length < 3 || request.Title.Length > 200)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));
            }

            if (request.Content.Length < 10 || request.Content.Length > 1000)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));
            }

            var message = new Message
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                Title = request.Title,
                Content = request.Content,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = inMemoryMessageRepository.CreateAsync(message);

            return Task.FromResult<Result>((result != null) ? new Created<Message>(message) : new NotFound("Organization not found"));
        }

        public Task<Result> DeleteMessageAsync(Guid organizationId, Guid id)
        {
            if (organizationId.Equals(Guid.Empty))
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "OrganizationId", new[] { "Organization Id should not be null or empty" } } }));
            }

            var existingMessage = inMemoryMessageRepository.GetByIdAsync(organizationId, id);
            if (existingMessage == null)
            {
                return Task.FromResult<Result>(new NotFound("Organization not found"));
            }
            else if (existingMessage?.Result?.IsActive == false)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Organization", new[] { "Cannot update or delete inactive organization" } } }));
            }
            else
            {
                var deleteresult = inMemoryMessageRepository.DeleteAsync(organizationId, id);

                return Task.FromResult<Result>((deleteresult != null) ? new Deleted() : new NotFound("Organization not found"));
            }
        }

        public Task<IEnumerable<Message>> GetAllMessagesAsync(Guid organizationId)
        {
            return inMemoryMessageRepository.GetAllByOrganizationAsync(organizationId);
        }

        public Task<Message?> GetMessageAsync(Guid organizationId, Guid id)
        {
            return inMemoryMessageRepository.GetByIdAsync(organizationId, id);
        }

        public Task<Result> UpdateMessageAsync(Guid organizationId, Guid id, UpdateMessageRequest request)
        {
            if (organizationId.Equals(Guid.Empty))
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "OrganizationId", new[] { "Organization Id should not be null or empty" } } }));
            }

            var existingMessage = inMemoryMessageRepository.GetByIdAsync(organizationId, id);

            if (existingMessage == null)
            {
                return Task.FromResult<Result>(new NotFound("Organization not found"));
            }

            else if (existingMessage?.Result?.IsActive == false)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Organization", new[] { "Cannot update or delete inactive messages" } } }));
            }

            else if (string.IsNullOrEmpty(request.Title) || request.Title.Length < 3 || request.Title.Length > 200)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));
            }

            else if (request.Content.Length < 10 || request.Content.Length > 1000)
            {
                return Task.FromResult<Result>(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));
            }

            else
            {
                var message = new Message
                {
                    Id = id,
                    OrganizationId = organizationId,
                    Title = request.Title,
                    Content = request.Content,
                    IsActive = request.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                var updateresult = inMemoryMessageRepository.UpdateAsync(message);

                return Task.FromResult<Result>((updateresult != null) ? new Updated() : new NotFound("Message not found"));
            }
        }
    }
}
