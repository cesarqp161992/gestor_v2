using MediatR;
using Microsoft.AspNetCore.Mvc;
using Siga.Modules.AccessControl.Application.Commands;
using System.Threading.Tasks;

namespace Siga.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }
}
