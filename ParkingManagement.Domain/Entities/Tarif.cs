using ParkingManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities;

public class Tarif
{
    public int Id { get; set; }
    public string TypePlace { get; set; }
    public decimal TarifHoraire { get; set; }
    public decimal TarifJournalier { get; set; }
    public decimal TarifMensuel { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public bool EstActif { get; set; }

    // Relations
    public int ParkingId { get; set; }
    public Parking Parking { get; set; }

    public Tarif(string typePlace, decimal tarifHoraire, decimal tarifJournalier,
                decimal tarifMensuel, int parkingId)
    {
        TypePlace = typePlace ?? throw new DomainException("Le type de place est obligatoire");
        TarifHoraire = tarifHoraire > 0 ? tarifHoraire
            : throw new DomainException("Le tarif horaire doit être positif");
        TarifJournalier = tarifJournalier > 0 ? tarifJournalier
            : throw new DomainException("Le tarif journalier doit être positif");
        TarifMensuel = tarifMensuel > 0 ? tarifMensuel
            : throw new DomainException("Le tarif mensuel doit être positif");
        ParkingId = parkingId;
        DateDebut = DateTime.UtcNow;
        EstActif = true;

        ValiderCoherenceTarifs();
    }

    public void ModifierTarifs(decimal nouveauHoraire, decimal nouveauJournalier, decimal nouveauMensuel)
    {
        // Désactiver l'ancien tarif
        DateFin = DateTime.UtcNow;
        EstActif = false;

        // En production, on créerait un nouveau tarif au lieu de modifier
        TarifHoraire = nouveauHoraire;
        TarifJournalier = nouveauJournalier;
        TarifMensuel = nouveauMensuel;

        ValiderCoherenceTarifs();
    }

    public void Desactiver()
    {
        DateFin = DateTime.UtcNow;
        EstActif = false;
    }

    public decimal GetTarifPourDuree(TimeSpan duree)
    {
        var totalHeures = (decimal)duree.TotalHours;

        if (totalHeures <= 1) return TarifHoraire;
        if (totalHeures <= 24) return TarifJournalier;

        var nombreMois = Math.Ceiling(totalHeures / (24 * 30));
        return TarifMensuel * nombreMois;
    }

    private void ValiderCoherenceTarifs()
    {
        if (TarifJournalier <= TarifHoraire)
            throw new DomainException("Le tarif journalier doit être supérieur au tarif horaire");

        if (TarifMensuel <= TarifJournalier)
            throw new DomainException("Le tarif mensuel doit être supérieur au tarif journalier");
    }

    protected Tarif() { } // Pour EF Core
}