using CodeChallenge.Api.Logic;
using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using Xunit;

namespace CodeChallenge.Tests;

public class MessageLogicTests
{
    private readonly Mock<IMessageRepository> _repoMock;
    private readonly IMessageLogic _logic;

    public MessageLogicTests()
    {
        _repoMock = new Mock<IMessageRepository>();
        _logic = new MessageLogic(_repoMock.Object);
    } 

    [Fact]
    public void CreateMessage_InvalidContentLength_ReturnsValidationError()
    {
        var model = new Api.Models.CreateMessageRequest { Title = "Test", Content = "short" };

        var result = _logic.CreateMessageAsync(Guid.Parse("a2d07e06-7655-4502-9c65-b4316fb5e360"), model);

        result.Result.Type.Should().Be(ResultType.ValidationError);
       
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Api.Models.Message>()), Times.Never);
    }
}
