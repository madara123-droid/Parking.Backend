using AutoMapper;
using MediatR;
using ParkingManagement.Application.Common.Exceptions;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Application.Features.Parking.Queries.GetAvailableSlots;

public class GetAvailableParkingSlotsQueryHandler: IRequestHandler< GetAvailableParkingSlotsQuery, List<ParkingSlotDto> >
{
    private readonly IParkingSlotRepository _parkingSlotRepository;
    private readonly IMapper _mapper; // ✅ AJOUT

    public GetAvailableParkingSlotsQueryHandler( IParkingSlotRepository parkingSlotRepository, IMapper mapper) // ✅ AJOUT
    {
        _parkingSlotRepository = parkingSlotRepository;
        _mapper = mapper; // ✅ AJOUT
    }

    public async Task<List<ParkingSlotDto>> Handle(GetAvailableParkingSlotsQuery request,CancellationToken cancellationToken)
    {
        // Validation du type de place - AVEC EXCEPTION
        if (!string.IsNullOrEmpty(request.TypePlace) &&
            !Enum.TryParse<TypePlace>(request.TypePlace, out _))
        {
            throw new BusinessRuleException("INVALID_PLACE_TYPE",
                $"Type de place invalide: {request.TypePlace}. Valeurs acceptées: {string.Join(", ", Enum.GetNames<TypePlace>())}");
        }

        // Récupérer les places disponibles
        var placesDisponibles = await _parkingSlotRepository.GetPlacesDisponiblesAsync();

        // Filtrer par type si spécifié
        if (!string.IsNullOrEmpty(request.TypePlace) &&
            Enum.TryParse<TypePlace>(request.TypePlace, out var typePlace))
        {
            placesDisponibles = placesDisponibles.Where(p => p.Type == typePlace);
        }

        // Filtrer par parking si spécifié
        if (request.ParkingId.HasValue)
        {
            placesDisponibles = placesDisponibles.Where(p => p.ParkingId == request.ParkingId.Value);
        }

        // Convertir en DTO - AVEC AUTOMAPPER
        return _mapper.Map<List<ParkingSlotDto>>(placesDisponibles); // ✅ UTILISATION AUTOMAPPER
    }
}