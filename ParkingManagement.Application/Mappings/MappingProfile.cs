using AutoMapper;
using ParkingManagement.Application.Common.Models;//permet d'acceder au DTO
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Mappings;

public class MappingProfile : Profile // herite. Sert a utiliser les regles de mappage d'AutoMapper
{
    public MappingProfile()//constructeur
    {
        // Parking mappings
        CreateMap<Parking, ParkingDto>()// pour dire a AutoMapper comment mapper une entite Parking vers un ParkingDto.Sans configuration a AutoMapper copies les proprites qui ont les meme nom
            .ForMember(dest => dest.PlacesDisponibles, opt => opt.MapFrom(src => src.GetPlacesDisponibles()))
            .ForMember(dest => dest.PlacesOccupees, opt => opt.MapFrom(src => src.Places.Count(p => p.Statut != StatutPlace.LIBRE)));

        // ParkingSlot mappings
        CreateMap<ParkingSlot, ParkingSlotDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.Statut.ToString()))
            .ForMember(dest => dest.ParkingNom, opt => opt.MapFrom(src => src.Parking.Nom));

        // Reservation mappings
        CreateMap<Reservation, ReservationDto>()
            .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.Statut.ToString()))
            .ForMember(dest => dest.PlaceNumero, opt => opt.MapFrom(src => src.ParkingSlot.Numero))
            .ForMember(dest => dest.PlaceType, opt => opt.MapFrom(src => src.ParkingSlot.Type.ToString()))
            .ForMember(dest => dest.ClientNom, opt => opt.MapFrom(src => src.Client.Nom))
            .ForMember(dest => dest.ClientEmail, opt => opt.MapFrom(src => src.Client.Email))
            .ForMember(dest => dest.Montant, opt => opt.MapFrom(src => src.CalculerMontant()));

        // Ticktet mappings
        CreateMap<Ticket, TicketDto>()
            .ForMember(dest => dest.PlaceNumero, opt => opt.MapFrom(src => src.ParkingSlot.Numero));

        // Payment mappings
        CreateMap<Paiement, PaiementDto>()
            .ForMember(dest => dest.ModePaiement, opt => opt.MapFrom(src => src.ModePaiement.ToString()))
            .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.Statut.ToString()))
            .ForMember(dest => dest.NumeroTicket, opt => opt.MapFrom(src => src.Ticket.NumeroTicket));

        //Utilisateur mappings
        CreateMap<Utilisateur, UtilisateurDto>()
            .ForMember(dest => dest.NombreVehicules,
                opt => opt.MapFrom(src => (src as Client) != null ? (src as Client)!.Vehicules.Count : (int?)null))
            .ForMember(dest => dest.ImmatriculationPrincipale,
                opt => opt.MapFrom(src => (src as Client) != null ? (src as Client)!.ImmatriculationPrincipale : null))
            .ForMember(dest => dest.Matricule,
                opt => opt.MapFrom(src => (src as Agent) != null ? (src as Agent)!.Matricule : null));
    }
}