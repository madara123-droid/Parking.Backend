using FluentValidation;
using ParkingManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Features.Parking.Queries.GetAvailableSlots;

public class GetAvailableParkingSlotsQueryValidator : AbstractValidator<GetAvailableParkingSlotsQuery>
{
    public GetAvailableParkingSlotsQueryValidator()
    {
        // Validation optionnelle pour le type de place
        When(x => !string.IsNullOrEmpty(x.TypePlace), () =>
        {
            RuleFor(x => x.TypePlace)
                .Must(BeAValidTypePlace)// avec must je eux creer une regle personnalisée
                .WithMessage("Type de place invalide. Valeurs acceptées: VOITURE, MOTO, HANDICAPE, ELECTRIQUE");
        });

        // Le parkingId est optionnel, mais doit être positif si fourni
        When(x => x.ParkingId.HasValue, () =>
        {
            RuleFor(x => x.ParkingId!.Value)
                .GreaterThan(0)
                .WithMessage("L'ID du parking doit être positif");
        });
    }

    private bool BeAValidTypePlace(string typePlace)
    {
        return Enum.TryParse<TypePlace>(typePlace, out _);
    }
}