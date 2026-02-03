using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using ParkingManagement.Application.Features.Parking.Commands.CreateParking;

namespace ParkingManagement.Application.Features.Parking.Commands.Create
{
    public class CreateParkingCommandValidator : AbstractValidator<CreateParkingCommand>
    {
        public CreateParkingCommandValidator()
        {
            RuleFor(x => x.Nom)
                .NotEmpty().WithMessage("Le nom du parking est obligatoire.")
                .MaximumLength(100).WithMessage("Le nom du parking ne peut pas dépasser 100 caractères.");

            RuleFor(x => x.Adresse)
                .NotEmpty().WithMessage("L'adresse du parking est obligatoire.")
                .MaximumLength(200).WithMessage("L'adresse du parking ne peut pas dépasser 200 caractères.");

            RuleFor(x => x.CapaciteTotale)
                .GreaterThan(0).WithMessage("La capacité totale doit être un nombre positif.")
                .LessThanOrEqualTo(1000).WithMessage("La capacité totale ne peut pas dépasser 1000 places.");

        }


    }
}
    
    

