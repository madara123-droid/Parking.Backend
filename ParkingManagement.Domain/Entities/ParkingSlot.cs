using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities;

public class ParkingSlot
{
    // ✅ ID compatible avec ta base Oracle
    public int Id { get;  set; }

    // ✅ Constructeur pour garantir l'état valide
    public string Numero { get;  set; }
    public TypePlace Type { get; set; }
    public StatutPlace Statut { get; set; }
    public bool Couverte { get; set; }

    // ✅ decimal pour les valeurs monétaires
    public decimal TarifHoraire { get; set; }

    // ✅ Relations (si nécessaire)
    public int ParkingId { get;  set; }
    public Parking Parking { get; set; }// cette propriete permet de faire un lien avec parkingslot lors de l conception du DbContext

    // ✅ Constructeur pour garantir un état valide
    public ParkingSlot(string numero, TypePlace type, bool couverte, decimal tarifHoraire, int parkingId)
    {
        Numero = numero ?? throw new DomainException("Le numéro de place est obligatoire");
        Type = type;
        Couverte = couverte;
        TarifHoraire = tarifHoraire > 0 ? tarifHoraire
            : throw new DomainException("Le tarif horaire doit être positif");
        ParkingId = parkingId;
        Statut = StatutPlace.LIBRE; // ✅ Statut initial cohérent
    }

    // ✅ Méthodes métier avec validation
    public bool EstDisponible() => Statut == StatutPlace.LIBRE;

    public void Reserver()
    {
        if (!EstDisponible())
            throw new DomainException($"La place {Numero} n'est pas disponible");
        Statut = StatutPlace.RESERVEE;
    }

    public void Liberer()
    {
        if (Statut == StatutPlace.LIBRE)
            throw new DomainException($"La place {Numero} est déjà libre");
        Statut = StatutPlace.LIBRE;
    }

    public void Occuper()
    {
        if (Statut != StatutPlace.LIBRE && Statut != StatutPlace.RESERVEE)
            throw new DomainException($"Impossible d'occuper la place {Numero}");
        Statut = StatutPlace.OCCUPEE;
    }

    public void MettreEnMaintenance()
    {
        if (Statut != StatutPlace.LIBRE)
            throw new DomainException($"Impossible de mettre en maintenance une place occupée");
        Statut = StatutPlace.MAINTENANCE;
    }

    // ✅ Méthode pour mettre à jour le tarif avec validation
    public void ChangerTarif(decimal nouveauTarif)
    {
        if (nouveauTarif <= 0)
            throw new DomainException("Le tarif horaire doit être positif");
        TarifHoraire = nouveauTarif;
    }

    // ✅ Constructeur protégé pour Entity Framework
    protected ParkingSlot() { }
}