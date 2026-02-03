using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class ReservationDto
{
    public int Id { get; set; }
    public string NumeroReservation { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string ImmatriculationVehicule { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public string? QRCode { get; set; }

    // Informations de la place
    public string PlaceNumero { get; set; } = string.Empty;
    public string PlaceType { get; set; } = string.Empty;

    // Informations du client
    public string ClientNom { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
}