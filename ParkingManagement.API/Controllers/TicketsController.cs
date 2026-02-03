using MediatR;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Application.Features.Tickets.Commands;
using ParkingManagement.Application.Features.Tickets.Commands;
using ParkingManagement.Application.Features.Tickets.Commands.ProcessExit;

namespace ParkingManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST: api/tickets/entry
    [HttpPost("entry")]
    public async Task<ActionResult> CreateEntryTicket([FromBody] CreateEntryTicketCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // POST: api/tickets/exit
    [HttpPost("exit")]
    public async Task<ActionResult> ProcessExit([FromBody] ProcessExitCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // GET: api/tickets/active
    [HttpGet("active")]
    public async Task<ActionResult> GetActiveTickets()
    {
        // Note: Tu devras créer cette query si nécessaire
        return Ok("Tickets actifs - À implémenter");
    }

    // GET: api/tickets/5
    [HttpGet("{id}")]
    public async Task<ActionResult> GetTicketDetails(int id)
    {
        // Note: Tu devras créer cette query si nécessaire
        return Ok($"Détails ticket {id} - À implémenter");
    }
}