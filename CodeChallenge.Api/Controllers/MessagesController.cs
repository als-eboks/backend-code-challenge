using CodeChallenge.Api.Logic;
using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CodeChallenge.Api.Controllers;

[ApiController]
[Route("api/v1/organizations/{organizationId}/messages")]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _repository;
    private readonly ILogger<MessagesController> _logger;
   
    public MessagesController(IMessageRepository repository, ILogger<MessagesController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Message>>> GetAll(Guid organizationId)
    {
        
        var messages = await _repository.GetAllByOrganizationAsync(organizationId);
        return Ok(messages);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById(Guid organizationId, Guid id)
    {
        var messages = await _repository.GetByIdAsync(organizationId, id);
        return Ok(messages);
    }

    [HttpPost]
    public async Task<ActionResult<Message>> Create(Guid organizationId, [FromBody] CreateMessageRequest request)
    {

        var message = new Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Title = request.Title,
            Content = request.Content,
            IsActive = true
        };

        var created = await _repository.CreateAsync(message);
        return Ok(created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid organizationId, Guid id, [FromBody] UpdateMessageRequest request)
    {
        var existing = await _repository.GetByIdAsync(organizationId, id);
        if (existing is null)
            return NotFound();

        existing.Title = request.Title;
        existing.Content = request.Content;

        var updated = await _repository.UpdateAsync(existing);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid organizationId, Guid id)
    {
        var deleted = await _repository.DeleteAsync(organizationId, id);
        if (!deleted)
            return NotFound();

        return Ok(deleted);
    }

    //[HttpGet]
    //public async Task<bool> ExistsTitle(Guid organizationId, string title)
    //{
    //    var messages = await _repository.GetAllByOrganizationAsync(organizationId);
    //    return messages.Any(m =>
    //        m.OrganizationId == organizationId &&
    //        m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    //}
}
