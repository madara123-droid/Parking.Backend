using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models
{
    public class ParkingSlotDto
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Statut { get; set; } = string.Empty;
        public bool Couverte { get; set; }
        public decimal TarifHoraire { get; set; }
        public int ParkingId { get; set; }
        public string ParkingNom { get; set; } = string.Empty;
    
    //Methode utilitaire
    public bool EstDisponible => Statut == "LIBRE";

    }
}
