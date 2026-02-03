using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Reservations.Commands.CreateReservation;

public record CreateReservationCommand : IRequest<ReservationDto>
{
    public int ParkingSlotId { get; init; }
    public string ClientEmail { get; init; } = string.Empty;
    public DateTime DateDebut { get; init; }
    public DateTime DateFin { get; init; }
    public string ImmatriculationVehicule { get; init; } = string.Empty;
}