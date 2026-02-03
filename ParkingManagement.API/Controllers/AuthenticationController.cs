using MediatR;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Application.Features.Authentication.Commands.Register;

namespace ParkingManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthenticationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST: api/authentication/register
    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // POST: api/authentication/login
    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginRequest request)
    {
        // Note: Tu devras créer cette command si nécessaire
        return Ok($"Login pour {request.Email} - À implémenter");
    }
}

// DTO pour la requête de login
public record LoginRequest(string Email, string Password);