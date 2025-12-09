using Castle.Components.DictionaryAdapter.Xml;
using CodeChallenge.Api.Controllers;
using CodeChallenge.Api.Logic;
using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using System;
using System.Threading.Tasks;
using Message = CodeChallenge.Api.Models.Message;

namespace CodeChallenge.Tests
{
    public class MessageTests
    {
        private readonly Mock<IMessageLogic> _messageLogicMock;
        private readonly Mock<ILogger<MessagesController>> _logger;

        private MessagesController _controller;

        private Guid orgId = new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa7");
        private Guid id = new Guid("a1c20f25-426a-477a-baf3-6df79d92be21");

        public MessageTests()
        {
            _messageLogicMock = new Mock<IMessageLogic>();
            _logger = new Mock<ILogger<MessagesController>>();
            _controller = new MessagesController(_messageLogicMock.Object, _logger.Object);
        }

        [Fact]
        public async Task Create()
        {
            Guid orgId = new Guid();

            var request = new CreateMessageRequest
            {
                Title = "Test Org",
                Content = "This is a test content for the organization."
            };

            var expectedMessage = new Api.Models.Message
            {
                Id = Guid.NewGuid(),
                OrganizationId = orgId,
                Title = request.Title,
                Content = request.Content,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new Created<Message>(expectedMessage));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var createdWrapper = okResult.Value.Should().BeOfType<Created<Message>>().Subject;

            createdWrapper.Value.Should().BeEquivalentTo(expectedMessage);
        }

        [Fact]
        public async Task Update()
        {
            Guid orgId = new Guid();
            Guid msgId = new Guid();
            var request = new UpdateMessageRequest
            {
                Title = "Updated Org",
                Content = "This is updated content for the organization."
            };
            _messageLogicMock
                .Setup(s => s.UpdateMessageAsync(orgId, msgId, request))
                .ReturnsAsync(new Updated());
            var result = await _controller.Update(orgId, msgId, request);
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<Updated>();
        }

        [Fact]
        public async Task Delete()
        {
            _messageLogicMock
                .Setup(s => s.DeleteMessageAsync(orgId, id))
                .ReturnsAsync(new Deleted());

            var result = await _controller.Delete(orgId, id);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<Deleted>();
        }

        [Fact]
        public async Task Create_DuplicateTitle()
        {
            var request = new CreateMessageRequest
            {
                Title = "Existing Org",
                Content = "This is a test content for the organization."
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title must be unique per organization" } } }));

            var result = await _controller.Create(orgId, request);


            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
               .Which.Errors.Should().ContainKey("Title");
        }

        [Fact]
        public async Task Create_InvalidContent()
        {
            var request = new CreateMessageRequest
            {
                Title = "Valid Org",
                Content = "Small"
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Content");
        }

        [Fact]
        public async Task Create_InvalidTitle()
        {
            var request = new CreateMessageRequest
            {
                Title = "OR",
                Content = "This is a valid content for the organization."
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;

            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Title");
        }

        [Fact]
        public async Task Create_EmptyOrganizationId()
        {
            Guid orgId = Guid.Empty;

            var request = new CreateMessageRequest
            {
                Title = "Valid Org",
                Content = "This is a valid content for the organization."
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "OrganizationId", new[] { "Organization Id should not be null or empty" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("OrganizationId");
        }

        [Fact]
        public async Task Create_NullRequest()
        {
            CreateMessageRequest? request = null;

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request!))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Request", new[] { "Request cannot be null" } } }));

            var result = await _controller.Create(orgId, request!);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Request");
        }

        [Fact]
        public async Task Create_TitleTooLong()
        {
            var request = new CreateMessageRequest
            {
                Title = new string('A', 201),
                Content = "This is a test content for the organization."
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Title");
        }

        [Fact]
        public async Task Create_ContentTooLong()
        {
            var request = new CreateMessageRequest
            {
                Title = "Valid Org",
                Content = new string('B', 1001)
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Content");
        }

        [Fact]
        public async Task Create_NullContent()
        {
            var request = new CreateMessageRequest
            {
                Title = "Valid Org",
                Content = null!
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Content");
        }

        [Fact]
        public async Task Create_NullTitle()
        {
            var request = new CreateMessageRequest
            {
                Title = null!,
                Content = "This is a test content for the organization."
            };
            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));
            var result = await _controller.Create(orgId, request);
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Title");
        }

        [Fact]
        public async Task Create_EmptyTitle()
        {
            var request = new CreateMessageRequest
            {
                Title = "",
                Content = "This is a test content for the organization."
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Title", new[] { "Title is required and must be between 3 and 200 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Title");
        }

        [Fact]
        public async Task Create_EmptyContent()
        {
            var request = new CreateMessageRequest
            {
                Title = "Valid Org",
                Content = ""
            };

            _messageLogicMock
                .Setup(s => s.CreateMessageAsync(orgId, request))
                .ReturnsAsync(new ValidationError(new Dictionary<string, string[]> { { "Content", new[] { "Content must be between 10 and 1000 characters" } } }));

            var result = await _controller.Create(orgId, request);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeOfType<ValidationError>()
                .Which.Errors.Should().ContainKey("Content");
        }

        [Fact]
        public async Task Get()
        {
            var expected = new InMemoryMessageRepository().GetAllByOrganizationAsync(orgId).Result;

            _messageLogicMock
                .Setup(s => s.GetAllMessagesAsync(orgId))
                .ReturnsAsync(expected);

            var result = await _controller.GetAll(orgId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task GetById()
        {
            Guid orgId = new Guid();
            Guid msgId = new Guid();

            var expected = new InMemoryMessageRepository().GetByIdAsync(orgId, msgId).Result;

            _messageLogicMock
                .Setup(s => s.GetMessageAsync(orgId, msgId))
                .ReturnsAsync(expected);

            var result = await _controller.GetById(orgId, msgId);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(expected);
        }
    }
}
