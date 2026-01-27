using CodeChallenge.Api.Repositories;
using CodeChallenge.Contracts;
using CodeChallenge.Logic;
using CodeChallenge.Models;
using FluentAssertions;
using Moq;
using Xunit;

public class MessageLogicTests
{
    private readonly Mock<IMessageRepository> _repo;
    private readonly MessageLogic _logic;
    private readonly Guid _orgId = Guid.NewGuid();

    public MessageLogicTests()
    {
        _repo = new Mock<IMessageRepository>();
        _logic = new MessageLogic(_repo.Object);
    }

    [Fact]
    public void Create_ValidMessage_ReturnsSuccess()
    {
        _repo.Setup(r => r.GetAll(_orgId)).Returns(new List<Message>());

        var result = _logic.Create(_orgId, new CreateMessageRequest("Title", "Valid content here"));

        result.Should().BeOfType<Success<Message>>();
    }

    [Fact]
    public void Create_DuplicateTitle_ReturnsConflict()
    {
        _repo.Setup(r => r.GetAll(_orgId)).Returns(new[]
        {
            new Message { Title = "Title", OrganizationId = _orgId }
        });

        var result = _logic.Create(_orgId, new CreateMessageRequest("Title", "Valid content here"));

        result.Should().BeOfType<Conflict>();
    }

    [Fact]
    public void Create_InvalidContent_ReturnsValidationError()
    {
        var result = _logic.Create(_orgId, new CreateMessageRequest("Title", "short"));

        result.Should().BeOfType<ValidationError>();
    }

    [Fact]
    public void Update_NonExisting_ReturnsNotFound()
    {
        _repo.Setup(r => r.Get(_orgId, It.IsAny<Guid>())).Returns((Message?)null);

        var result = _logic.Update(_orgId, Guid.NewGuid(), new UpdateMessageRequest("Title", "Valid content"));

        result.Should().BeOfType<NotFound>();
    }

    [Fact]
    public void Update_Inactive_ReturnsValidationError()
    {
        _repo.Setup(r => r.Get(_orgId, It.IsAny<Guid>()))
            .Returns(new Message { IsActive = false });

        var result = _logic.Update(_orgId, Guid.NewGuid(), new UpdateMessageRequest("Title", "Valid content"));

        result.Should().BeOfType<ValidationError>();
    }

    [Fact]
    public void Delete_NonExisting_ReturnsNotFound()
    {
        _repo.Setup(r => r.Get(_orgId, It.IsAny<Guid>())).Returns((Message?)null);

        var result = _logic.Delete(_orgId, Guid.NewGuid());

        result.Should().BeOfType<NotFound>();
    }
}
