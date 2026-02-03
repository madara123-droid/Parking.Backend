using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using ParkingManagement.Application.Common.Models;
namespace ParkingManagement.Application.Features.Tickets.Commands
{
    public record CreateEntryTicketCommand : IRequest<TicketDto> 
    {
        public int ParkingSLotId { get; init; }
        public string Immatriculation { get; init; } = string.Empty;
        public string AgentMatricule { get; init; } = string.Empty;
    }
}