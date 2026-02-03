using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Tickets.Commands.ProcessExit;

public record ProcessExitCommand : IRequest<PaiementDto>
{
    public int TicketId { get; init; }
    public string ModePaiement { get; init; } = string.Empty;
    public string AgentMatricule { get; init; } = string.Empty;
}