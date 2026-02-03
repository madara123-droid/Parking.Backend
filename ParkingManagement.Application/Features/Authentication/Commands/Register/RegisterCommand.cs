using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using ParkingManagement.Application.Common.Models;

namespace ParkingManagement.Application.Features.Authentication.Commands.Register;

public record RegisterCommand : IRequest<UtilisateurDto>
{
    public string Nom { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Telephone { get; init; } = string.Empty;
    public string MotDePasse { get; init; } = string.Empty;
    public string Role { get; init; } = "Client";
    public string? Immatriculation { get; init; } // Pour les clients
    public string? Matricule { get; init; } // Pour les agents
}