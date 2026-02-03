using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class UtilisateurDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
    public bool EstActif { get; set; }

    // Spécifique aux clients
    public string? ImmatriculationPrincipale { get; set; }
    public int? NombreVehicules { get; set; }

    // Spécifique aux agents
    public string? Matricule { get; set; }
}