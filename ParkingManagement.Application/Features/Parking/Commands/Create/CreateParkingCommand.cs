using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Parking.Commands.CreateParking;

public record CreateParkingCommand : IRequest<ParkingDto>
{
    public string Nom { get; init; } = string.Empty;
    public string Adresse { get; init; } = string.Empty;
    public int CapaciteTotale { get; init; }
}