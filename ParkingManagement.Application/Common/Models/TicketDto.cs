using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class TicketDto
{
    public int Id { get; set; }
    public string NumeroTicket { get; set; } = string.Empty;
    public DateTime HeureEntree { get; set; }
    public DateTime? HeureSortie { get; set; }
    public decimal Montant { get; set; }
    public string Immatriculation { get; set; } = string.Empty;
    public bool EstPaye { get; set; }
    public string Statut => HeureSortie.HasValue ? "Terminé" : "En cours";
    public string Duree => CalculerDureeAffichage();

    // Relations
    public int ParkingSlotId { get; set; }
    public string PlaceNumero { get; set; } = string.Empty;

    private string CalculerDureeAffichage()
    {
        var fin = HeureSortie ?? DateTime.Now;
        var duree = fin - HeureEntree;
        return $"{(int)duree.TotalHours}h {duree.Minutes}m";
    }
}