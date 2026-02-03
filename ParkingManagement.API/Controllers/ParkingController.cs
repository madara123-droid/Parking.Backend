using MediatR;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Application.Features.Parking.Commands.CreateParking;
using ParkingManagement.Application.Features.Parking.Queries.GetAvailableSlots;
using ParkingManagement.Application.Features.Parking.Queries.GetParkingStats;

namespace ParkingManagement.API.Controllers;

[ApiController]// cette ligne sert a dire que c'est une API
[Route("api/[controller]")]
public class ParkingController : ControllerBase// il herite d'une classe qui contient toute les fonctionnalites necessaire pour gerer les requette HTTP et autres 
{
    private readonly IMediator _mediator;// pour envoyer des commandes et des requetes

    public ParkingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/parking/slots/available
    [HttpGet("slots/available")]//ici tu defini l'url que tu uilisera 
    public async Task<ActionResult> GetAvailableSlots(
        [FromQuery] string? typePlace = null,
        [FromQuery] int? parkingId = null)//[FromQuery] signifie que les parametre sont lu depuis l'url
    {
        var query = new GetAvailableParkingSlotsQuery
        {
            TypePlace = typePlace,
            ParkingId = parkingId
        };

        var result = await _mediator.Send(query);// envoie la requete au mediatr
        return Ok(result);
    }

    // POST: api/parking
    [HttpPost]
    public async Task<ActionResult> CreateParking([FromBody] CreateParkingCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAvailableSlots), new { parkingId = result.Id }, result);
    }

    // GET: api/parking/1/stats
    [HttpGet("{parkingId}/stats")]
    public async Task<ActionResult> GetParkingStats(int parkingId, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
    {
        var query = new GetParkingStatsQuery
        {
            ParkingId = parkingId,
            DateDebut = startDate,
            DateFin = endDate
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}