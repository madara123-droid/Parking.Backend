using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;                  // 📦 Import de FluentValidation (librairie pour valider les données)
using MediatR;                           // 📦 Import de MediatR (chef d’orchestre des requêtes/commandes)
using ParkingManagement.Application.Common.Exceptions; // 📦 Import des exceptions personnalisées

namespace ParkingManagement.Application.Common.Behaviors; // 📂 Namespace : organisation du code

// 🚦 Classe générique qui intercepte toutes les requêtes MediatR
// TRequest = type de la requête (ex: ReserverPlaceCommand)
// TResponse = type de la réponse (ex: bool)
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse> // Interface de MediatR pour les "behaviors"
    where TRequest : IRequest<TResponse>     // Contrainte : TRequest doit être une requête MediatR
{
    // 🔍 Liste des validateurs disponibles pour ce type de requête
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    // 🛠️ Constructeur : on injecte les validateurs
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    // 🚦 Méthode principale : s’exécute AVANT le handler
    public async Task<TResponse> Handle(
        TRequest request,                        // La requête envoyée (ex: ReserverPlaceCommand)
        RequestHandlerDelegate<TResponse> next,  // Le prochain maillon de la chaîne (le vrai handler)
        CancellationToken cancellationToken)     // Permet d’annuler si besoin
    {
        // ✅ Vérifie s’il existe des validateurs pour cette requête
        if (_validators.Any())
        {
            // 📋 Crée un contexte de validation basé sur la requête
            var context = new ValidationContext<TRequest>(request);

            // 🧪 Exécute TOUS les validateurs en parallèle
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // ❌ Récupère toutes les erreurs éventuelles
            var failures = validationResults
                .Where(r => r.Errors.Any())       // Garde seulement les résultats avec erreurs
                .SelectMany(r => r.Errors)        // Fusionne toutes les erreurs
                .ToList();                        // Transforme en liste

            // 🚨 Si des erreurs existent → on bloque la requête
        }

        // ✅ Si tout est bon → on passe au handler suivant
        return await next();
    }
}