using Microsoft.Extensions.DependencyInjection;//cela sert a enregistrer des services dans l'application
using System.Reflection;//pour analyser et retrouver les classes
using FluentValidation;//pour la validation des donnees
using ParkingManagement.Application.Common.Behaviors;

namespace ParkingManagement.Application;

public static class DependencyInjection//static veut dire que elle n'instancie pas , on se sert d'elle comme outils
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {//IserviceCollection permet a la fonction d'appeller addapplication() pour brancher mes services lors de la configuration de l"appli

        // 1. MediatR - CQRS Pattern
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());//parcours et trouve les commandes, les requets et leurs handleur puis les enregistre dans le contenaire services

            // Behaviors (exécutés dans cet ordre)
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));//ce Behavior verifie que la comande est correcte
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>)); //celui ci enrigistre ce qui s'est passe
        });

        // 2. FluentValidation - Validation des commands
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());// validator supplementaire

        // 3. AutoMapper - Mapping des objets
        services.AddAutoMapper(Assembly.GetExecutingAssembly());//lui il transforme les objets

        return services; // tu renvoie la liste des services pret a etre utiliser par program.cs
    }
}