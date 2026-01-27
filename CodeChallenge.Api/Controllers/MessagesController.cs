using CodeChallenge.Contracts;
using CodeChallenge.Logic;
using CodeChallenge.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeChallenge.Api.Controllers;

[ApiController]
[Route("api/v1/organizations/{organizationId}/messages")]
public class MessagesController : ControllerBase
{
    private readonly IMessageLogic _logic;

    public MessagesController(IMessageLogic logic)
    {
        _logic = logic;
    }

    [HttpGet]
    public IActionResult GetAll(Guid organizationId) =>
        Map(_logic.GetAll(organizationId));

    [HttpGet("{id}")]
    public IActionResult Get(Guid organizationId, Guid id) =>
        Map(_logic.GetById(organizationId, id));

    [HttpPost]
    public IActionResult Create(Guid organizationId, CreateMessageRequest request)
    {
        var result = _logic.Create(organizationId, request);
        return result is Success<Message> success
            ? CreatedAtAction(nameof(Get), new { organizationId, id = success.Value.Id }, success.Value)
            : Map(result);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid organizationId, Guid id, UpdateMessageRequest request) =>
        Map(_logic.Update(organizationId, id, request));

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid organizationId, Guid id) =>
        Map(_logic.Delete(organizationId, id));

    private IActionResult Map(Result result) => result switch
    {
        Success<object> => Ok(),
        Success<Message> s => Ok(s.Value),
        Success<IEnumerable<Message>> s => Ok(s.Value),
        NotFound n => NotFound(n.Message),
        Conflict c => Conflict(c.Message),
        ValidationError v => BadRequest(v.Message),
        _ => StatusCode(500)
    };
}
