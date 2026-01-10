using CodeChallenge.Api.Controllers;
using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;

namespace CodeChallenge.Api.Logic
{
    public class MessageLogic : IMessageLogic
    {
        private readonly IMessageRepository _repository;
        public MessageLogic(IMessageRepository repo) => _repository = repo;
        public async Task<Result> CreateMessageAsync(Guid organizationId, CreateMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length < 3
            || request.Title.Length > 200)
                return await Result.ValidationError("Title is required and must be between 3 and 200 characters");

            if (request.Content.Length < 10 || request.Content.Length > 1000)
                return await Result.ValidationError("Content must be between 10 and 1000 characters");

            //bool result = await _repository.ExistsTitle(organizationId, request.Title);
            //if (result)
            //    return Result.Conflict("Title already exists");
           
            var message = new Message
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                Title = request.Title,
                Content = request.Content,
                IsActive = true
            };

            var created = await _repository.CreateAsync(message);
            return Result.Success(created);

        }

        public Task<Result> DeleteMessageAsync(Guid organizationId, Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Message>> GetAllMessagesAsync(Guid organizationId)
        {
            throw new NotImplementedException();
        }

        public Task<Message?> GetMessageAsync(Guid organizationId, Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Result> UpdateMessageAsync(Guid organizationId, Guid id, UpdateMessageRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
