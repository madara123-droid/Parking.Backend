using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Reservations.Queries.GetAvailableSlots;

public record GetAvailableSlotsForReservationQuery : IRequest<List<ParkingSlotDto>>
{
    public DateTime DateDebut { get; init; }
    public DateTime DateFin { get; init; }
    public string? TypePlace { get; init; }
    public int? ParkingId { get; init; }
}