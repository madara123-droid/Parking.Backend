using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Application.Features.Parking.Commands.CreateParking;

public class CreateParkingCommandHandler
    : IRequestHandler<CreateParkingCommand, ParkingDto>// cette ligne indique que cette classe gère les requêtes de type CreateParkingCommand et retourne un ParkingDto
{
    private readonly IParkingRepository _parkingRepository;

    public CreateParkingCommandHandler(IParkingRepository parkingRepository)
    {
        _parkingRepository = parkingRepository;
    }

    public async Task<ParkingDto> Handle(CreateParkingCommand request,CancellationToken cancellationToken)
    {
        // Créer l'entité Parking
        var parking = new ParkingManagement.Domain.Entities.Parking(request.Nom, request.Adresse, request.CapaciteTotale);

        // Sauvegarder
        await _parkingRepository.AddAsync(parking);
        await _parkingRepository.SaveAsync();

        // Retourner le DTO
        return new ParkingDto
        {
            Id = parking.Id,
            Nom = parking.Nom,
            Adresse = parking.Adresse,
            CapaciteTotale = parking.CapaciteTotale,
            PlacesDisponibles = parking.GetPlacesDisponibles(),
            PlacesOccupees = 0 // Nouveau parking, aucune place occupée
        };
    }
}