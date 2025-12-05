using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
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
        // TODO: Implement
        //throw new NotImplementedException();
        try { 
            var messages = await _repository.GetAllByOrganizationAsync(organizationId);
            return Ok(messages);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving messages for organization {OrganizationId}", organizationId);
            return StatusCode(500, "Internal server error");
        }

    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById(Guid organizationId, Guid id)
    {
        // TODO: Implement
        //throw new NotImplementedException();
        try { 
            var message = await _repository.GetByIdAsync(organizationId, id);
            if (message == null)
            {
                return NotFound();
            }
            return Ok(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving message {MessageId} for organization {OrganizationId}", id, organizationId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Message>> Create(Guid organizationId, [FromBody] CreateMessageRequest request)
    {
        // TODO: Implement
        try
        {
            var message = new Message
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                Title = request.Title,
                Content = request.Content,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await _repository.CreateAsync(message);
            return CreatedAtAction(nameof(GetById), new { organizationId = organizationId, id = message.Id }, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating message for organization {OrganizationId}", organizationId);
            return StatusCode(500, "Internal server error");
            // throw new NotImplementedException();
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid organizationId, Guid id, [FromBody] UpdateMessageRequest request)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        try
        {
            var existingMessage = await _repository.GetByIdAsync(organizationId, id);
            if (existingMessage == null)
            {
                return NotFound();
            }
            existingMessage.Title = request.Title;
            existingMessage.Content = request.Content;
            existingMessage.IsActive = request.IsActive;
            await _repository.UpdateAsync(existingMessage);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating message {MessageId} for organization {OrganizationId}", id, organizationId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid organizationId, Guid id)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        try
        {
            var existingMessage = await _repository.GetByIdAsync(organizationId, id);
            if (existingMessage == null)
            {
                return NotFound();
            }
            var deleted = await _repository.DeleteAsync(organizationId, id);
            if (deleted)
            {
                return NoContent();
            }
            else
            {
                return StatusCode(500, "Internal server error");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting message {MessageId} for organization {OrganizationId}", id, organizationId);
            return StatusCode(500, "Internal server error");
        }
    }
}