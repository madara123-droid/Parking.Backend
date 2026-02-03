using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities;

public class Ticket
{
    public int Id { get; private set; }
    public string NumeroTicket { get; private set; }
    public DateTime HeureEntree { get; private set; }
    public DateTime? HeureSortie { get; private set; }
    public decimal Montant { get; private set; }
    public string Immatriculation { get; private set; }
    public bool EstPaye { get; private set; }

    // Relations
    public int ParkingSlotId { get; private set; }
    public ParkingSlot ParkingSlot { get; private set; }

    public Paiement Paiement { get; private set; }

    public Ticket(int parkingSlotId, DateTime heureEntree, string immatriculation)
    {
        ParkingSlotId = parkingSlotId;
        HeureEntree = heureEntree;
        Immatriculation = immatriculation
            ?? throw new DomainException("L'immatriculation est obligatoire");
        NumeroTicket = GenerateTicketNumber();
        Montant = 0;
        EstPaye = false;
    }

    public void EnregistrerSortie(DateTime heureSortie)
    {
        if (heureSortie <= HeureEntree)
            throw new DomainException("L'heure de sortie doit être après l'heure d'entrée");

        HeureSortie = heureSortie;
        Montant = CalculerMontant();
    }

    public void MarquerCommePaye()
    {
        if (HeureSortie == null)
            throw new DomainException("Impossible de payer un ticket sans heure de sortie");

        EstPaye = true;
    }

    public long CalculerDuree()
    {
        var fin = HeureSortie ?? DateTime.Now;
        return (long)(fin - HeureEntree).TotalMinutes;
    }

    public decimal CalculerMontant()
    {
        if (ParkingSlot == null)
            throw new DomainException("Impossible de calculer le montant sans information de place");

        var dureeHeures = (CalculerDuree() / 60.0m);
        var montant = Math.Round(dureeHeures * ParkingSlot.TarifHoraire, 2);

        // Minimum 1 heure de facturation
        return Math.Max(montant, ParkingSlot.TarifHoraire);
    }

    public bool EstEnCours() => HeureSortie == null;

    private static string GenerateTicketNumber()
        => $"TKT-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

    protected Ticket() { } // Pour EF Core
}