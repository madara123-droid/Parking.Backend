using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Parking.Queries.GetParkingStats;

public record GetParkingStatsQuery : IRequest<ParkingStatsDto>
{
    public int ParkingId { get; init; }
    public DateTime? DateDebut { get; init; }
    public DateTime? DateFin { get; init; }
}