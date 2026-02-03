using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;                           // 📦 MediatR : permet de gérer les requêtes/commandes avec le pattern CQRS
using Microsoft.Extensions.Logging;      // 📦 Logger : outil intégré à .NET pour écrire des messages dans les logs

namespace ParkingManagement.Application.Common.Behaviors; // 📂 Organisation du code (namespace)

// 📝 Classe générique LoggingBehavior
// TRequest = type de la requête (ex: ReserverPlaceCommand)
// TResponse = type de la réponse (ex: bool)
// Elle implémente IPipelineBehavior pour intercepter toutes les requêtes MediatR
public class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>//ici c est une interface MediatR qui permet d'ajouter des comportement avant et apres le traitement d'une requete
    where TRequest : IRequest<TResponse> // Contrainte : TRequest doit être une requête MediatR
{
    // 🔍 Déclaration d’un logger spécifique à ce behavior
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    // 🛠️ Constructeur : on injecte le logger (il sera fourni automatiquement par .NET)
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    // 🚦 Méthode principale : s’exécute AVANT et APRÈS le handler
    public async Task<TResponse> Handle(
        TRequest request,                        // La requête envoyée (ex: ReserverPlaceCommand)
        RequestHandlerDelegate<TResponse> next,  // Le prochain maillon de la chaîne (le vrai handler)
        CancellationToken cancellationToken)     // Permet d’annuler si besoin
    {
        // 📋 Récupère le nom de la requête (ex: "ReserverPlaceCommand")
        var requestName = typeof(TRequest).Name;

        // 🟢 Log d’information : début du traitement
        _logger.LogInformation("Début du traitement de {RequestName}", requestName);

        try
        {
            // ▶️ Exécute le handler (logique métier réelle)
            var response = await next();

            // 🟢 Log d’information : fin du traitement
            _logger.LogInformation("Fin du traitement de {RequestName}", requestName);

            // ✅ Retourne la réponse du handler
            return response;
        }
        catch (Exception ex)
        {
            // 🔴 Log d’erreur : si une exception survient, on l’écrit dans les logs
            _logger.LogError(ex, "Erreur lors du traitement de {RequestName}", requestName);

            // 🚨 On relance l’exception pour ne pas masquer le problème
            throw;
        }
    }
}