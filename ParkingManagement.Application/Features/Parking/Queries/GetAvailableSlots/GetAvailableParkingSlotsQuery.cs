using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Parking.Queries.GetAvailableSlots;

public record GetAvailableParkingSlotsQuery : IRequest<List<ParkingSlotDto>>
{
    public string? TypePlace { get; init; }
    public int? ParkingId { get; init; }
}