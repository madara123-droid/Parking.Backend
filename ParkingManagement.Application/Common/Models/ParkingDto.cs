using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class ParkingDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public int CapaciteTotale { get; set; }
    public int PlacesOccupees { get; set; }
    public int PlacesDisponibles { get; set; }
    public decimal TauxOccupation => CapaciteTotale > 0 ?
        (decimal)PlacesOccupees / CapaciteTotale * 100 : 0;
}