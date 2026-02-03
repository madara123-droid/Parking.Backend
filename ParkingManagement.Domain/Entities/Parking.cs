using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Domain.Entities;

public class Parking
{
    public int Id { get; private set; }
    public string Nom { get; private set; }
    public string Adresse { get; private set; }
    public int CapaciteTotale { get; private set; }

    // Navigation properties (Collections privées pour l'encapsulation)
    private readonly List<ParkingSlot> _places = new();
    public IReadOnlyCollection<ParkingSlot> Places => _places.AsReadOnly();

    private readonly List<Tarif> _tarifs = new();
    public IReadOnlyCollection<Tarif> Tarifs => _tarifs.AsReadOnly();

    // Constructeur principal
    public Parking(string nom, string adresse, int capaciteTotale)
    {
        Nom = nom ?? throw new DomainException("Le nom du parking est obligatoire");
        Adresse = adresse ?? throw new DomainException("L'adresse du parking est obligatoire");
        CapaciteTotale = capaciteTotale > 0 ? capaciteTotale
            : throw new DomainException("La capacité totale doit être positive");
    }

    // Méthodes métier

    /// <summary>
    /// Retourne le nombre de places disponibles
    /// </summary>
    public int GetPlacesDisponibles()
        => _places.Count(p => p.Statut == StatutPlace.LIBRE);

    /// <summary>
    /// Retourne le nombre de places occupées
    /// </summary>
    public int GetPlacesOccupees()
        => _places.Count(p => p.Statut == StatutPlace.OCCUPEE);

    /// <summary>
    /// Retourne le nombre de places réservées
    /// </summary>
    public int GetPlacesReservees()
        => _places.Count(p => p.Statut == StatutPlace.RESERVEE);

    /// <summary>
    /// Retourne le taux d'occupation en pourcentage
    /// </summary>
    public decimal GetTauxOccupation()
    {
        if (CapaciteTotale == 0) return 0;
        var placesOccupees = GetPlacesOccupees() + GetPlacesReservees();
        return (decimal)placesOccupees / CapaciteTotale * 100;
    }

    /// <summary>
    /// Ajoute une place au parking
    /// </summary>
    public void AjouterPlace(ParkingSlot place)
    {
        if (place == null)
            throw new DomainException("La place ne peut pas être nulle");

        if (_places.Count >= CapaciteTotale)
            throw new DomainException("Capacité maximale du parking atteinte");

        if (_places.Any(p => p.Numero == place.Numero))
            throw new DomainException($"Une place avec le numéro {place.Numero} existe déjà");

        place.ParkingId = Id; // Lier la place à ce parking
        _places.Add(place);
    }

    /// <summary>
    /// Supprime une place du parking par son numéro
    /// </summary>
    public void SupprimerPlace(string numero)
    {
        var place = _places.FirstOrDefault(p => p.Numero == numero);

        if (place == null)
            throw new DomainException($"Place avec le numéro {numero} non trouvée");

        if (place.Statut != StatutPlace.LIBRE)
            throw new DomainException($"Impossible de supprimer la place {numero} car elle n'est pas libre");

        _places.Remove(place);
    }

    /// <summary>
    /// Trouve une place par son numéro
    /// </summary>
    public ParkingSlot? GetPlaceByNumero(string numero)
        => _places.FirstOrDefault(p => p.Numero == numero);

    /// <summary>
    /// Trouve une place par son ID
    /// </summary>
    public ParkingSlot? GetPlaceById(int id)
        => _places.FirstOrDefault(p => p.Id == id);

    /// <summary>
    /// Retourne toutes les places disponibles d'un type spécifique
    /// </summary>
    public IEnumerable<ParkingSlot> GetPlacesDisponiblesByType(TypePlace? type = null)
    {
        var query = _places.Where(p => p.Statut == StatutPlace.LIBRE);

        if (type.HasValue)
        {
            query = query.Where(p => p.Type == type.Value);
        }

        return query;
    }

    /// <summary>
    /// Ajoute un tarif au parking
    /// </summary>
    public void AjouterTarif(Tarif tarif)
    {
        if (tarif == null)
            throw new DomainException("Le tarif ne peut pas être nul");

        if (_tarifs.Any(t => t.TypePlace == tarif.TypePlace && t.EstActif))
            throw new DomainException($"Un tarif actif existe déjà pour le type {tarif.TypePlace}");

        tarif.ParkingId = Id; // Lier le tarif à ce parking
        _tarifs.Add(tarif);
    }

    /// <summary>
    /// Retourne le tarif actif pour un type de place
    /// </summary>
    public Tarif? GetTarifActuel(string typePlace)
        => _tarifs.FirstOrDefault(t =>
            t.TypePlace == typePlace &&
            t.EstActif &&
            t.DateDebut <= DateTime.UtcNow &&
            (t.DateFin == null || t.DateFin >= DateTime.UtcNow));

    /// <summary>
    /// Met à jour les informations du parking
    /// </summary>
    public void ModifierInformations(string? nom = null, string? adresse = null, int? capaciteTotale = null)
    {
        if (!string.IsNullOrWhiteSpace(nom))
            Nom = nom;

        if (!string.IsNullOrWhiteSpace(adresse))
            Adresse = adresse;

        if (capaciteTotale.HasValue)
        {
            if (capaciteTotale.Value < _places.Count)
                throw new DomainException($"La nouvelle capacité ({capaciteTotale.Value}) est inférieure au nombre actuel de places ({_places.Count})");

            CapaciteTotale = capaciteTotale.Value;
        }
    }

    /// <summary>
    /// Vérifie si le parking a de la place disponible
    /// </summary>
    public bool ADeLaPlaceDisponible()
        => GetPlacesDisponibles() > 0;

    /// <summary>
    /// Vérifie si le parking a de la place disponible pour un type spécifique
    /// </summary>
    public bool ADeLaPlaceDisponible(TypePlace type)
        => GetPlacesDisponiblesByType(type).Any();

    // Constructeur protégé pour Entity Framework
    protected Parking()
    {
        Nom = string.Empty;
        Adresse = string.Empty;
    }
}