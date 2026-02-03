using MediatR;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Application.Features.Reservations.Commands.CreateReservation;
using ParkingManagement.Application.Features.Reservations.Queries.GetAvailableSlots;

namespace ParkingManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/reservations/available
    [HttpGet("available")]
    public async Task<ActionResult> GetAvailableSlotsForReservation(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string? typePlace = null,
        [FromQuery] int? parkingId = null)
    {
        var query = new GetAvailableSlotsForReservationQuery
        {
            DateDebut = startDate,
            DateFin = endDate,
            TypePlace = typePlace,
            ParkingId = parkingId
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    // POST: api/reservations
    [HttpPost]
    public async Task<ActionResult> CreateReservation([FromBody] CreateReservationCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAvailableSlotsForReservation), new { }, result);
    }

    // GET: api/reservations/client/client@example.com
    [HttpGet("client/{clientEmail}")]
    public async Task<ActionResult> GetClientReservations(string clientEmail)
    {
        // Note: Tu devras créer cette query si nécessaire
        return Ok($"Réservations pour {clientEmail} - À implémenter");
    }

    // DELETE: api/reservations/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> CancelReservation(int id)
    {
        // Note: Tu devras créer cette command si nécessaire
        return Ok($"Réservation {id} annulée - À implémenter");
    }
}