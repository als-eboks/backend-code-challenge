using CodeChallenge.Api.Controllers;
using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CodeChallenge.Api.Logic
{
    public class MessageLogic : IMessageLogic
    {
        private readonly IMessageRepository _repository;
        public MessageLogic(IMessageRepository repo) => _repository = repo;
        public async Task<Result<Message>> CreateMessageAsync(Guid organizationId, CreateMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length < 3
            || request.Title.Length > 200)
                return Result<Message>.Fail(
     ResultType.ValidationError,
     "Title is required and must be between 3 and 200 characters"
 );
            //return await Result.ValidationError("Title is required and must be between 3 and 200 characters");

            if (request.Content.Length < 10 || request.Content.Length > 1000)
                return Result<Message>.Fail(
    ResultType.ValidationError,
    "Content must be between 10 and 1000 characters"
);

            Message msg = await _repository.GetByTitleAsync(organizationId, request.Title);
            if (msg != null)
                return Result<Message>.Fail(
   ResultType.Conflict,
   "Title must be unique per organization");


           var message = new Message
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                Title = request.Title,
                Content = request.Content,
                IsActive = true
            };

            var created = await _repository.CreateAsync(message);
            return Result<Message>.Ok( created );

        }

        public Task<Result<Message>>  DeleteMessageAsync(Guid organizationId, Guid id)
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

        public Task<Result<Message>> UpdateMessageAsync(Guid organizationId, Guid id, UpdateMessageRequest request)
        {
            throw new NotImplementedException();
        }

     
    }
}
