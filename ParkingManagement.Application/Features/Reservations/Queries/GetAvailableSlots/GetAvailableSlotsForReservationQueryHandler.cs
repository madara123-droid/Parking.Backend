using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Features.Reservations.Queries.GetAvailableSlots;

public class GetAvailableSlotsForReservationQueryHandler
    : IRequestHandler<GetAvailableSlotsForReservationQuery, List<ParkingSlotDto>>
{
    private readonly IParkingSlotRepository _parkingSlotRepository;
    private readonly IReservationRepository _reservationRepository;

    public GetAvailableSlotsForReservationQueryHandler(
        IParkingSlotRepository parkingSlotRepository,
        IReservationRepository reservationRepository)
    {
        _parkingSlotRepository = parkingSlotRepository;
        _reservationRepository = reservationRepository;
    }

    public async Task<List<ParkingSlotDto>> Handle(
        GetAvailableSlotsForReservationQuery request,
        CancellationToken cancellationToken)
    {
        // Récupérer toutes les places
        var toutesLesPlaces = await _parkingSlotRepository.GetByParkingIdAsync(
            request.ParkingId ?? 1); // Par défaut le premier parking

        // Filtrer par type si spécifié
        if (!string.IsNullOrEmpty(request.TypePlace) &&
            Enum.TryParse<TypePlace>(request.TypePlace, out var typePlace))
        {
            toutesLesPlaces = toutesLesPlaces.Where(p => p.Type == typePlace);
        }

        // Récupérer les réservations qui chevauchent la période demandée
        var reservations = await _reservationRepository.GetReservationsEnCoursAsync();
        var placesReservees = reservations
            .Where(r => r.DateDebut < request.DateFin && r.DateFin > request.DateDebut)
            .Select(r => r.ParkingSlotId)
            .ToList();

        // Filtrer les places disponibles
        var placesDisponibles = toutesLesPlaces
            .Where(p => p.EstDisponible() && !placesReservees.Contains(p.Id))
            .ToList();

        // Convertir en DTO
        return placesDisponibles.Select(p => new ParkingSlotDto
        {
            Id = p.Id,
            Numero = p.Numero,
            Type = p.Type.ToString(),
            Statut = p.Statut.ToString(),
            Couverte = p.Couverte,
            TarifHoraire = p.TarifHoraire,
            ParkingId = p.ParkingId,
            ParkingNom = p.Parking?.Nom ?? "N/A"
        }).ToList();
    }
}