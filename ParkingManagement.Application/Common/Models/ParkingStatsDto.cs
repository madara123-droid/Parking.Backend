using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class ParkingStatsDto
{
    public int ParkingId { get; set; }
    public string ParkingNom { get; set; } = string.Empty;
    public int TotalPlaces { get; set; }
    public int PlacesOccupees { get; set; }
    public int PlacesDisponibles { get; set; }
    public int PlacesReservees { get; set; }
    public decimal TauxOccupation { get; set; }
    public decimal ChiffreAffairesJour { get; set; }
    public decimal ChiffreAffairesMois { get; set; }
    public int ReservationsActives { get; set; }
    public int TicketsEnCours { get; set; }
}