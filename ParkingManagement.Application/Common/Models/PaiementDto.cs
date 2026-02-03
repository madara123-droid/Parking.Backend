using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Common.Models;

public class PaiementDto
{
    public int Id { get; set; }
    public string ReferencePaiement { get; set; } = string.Empty;
    public DateTime DatePaiement { get; set; }
    public decimal Montant { get; set; }
    public string ModePaiement { get; set; } = string.Empty;
    public string Statut { get; set; } = string.Empty;
    public string? TransactionId { get; set; }

    // Relations
    public int TicketId { get; set; }
    public string NumeroTicket { get; set; } = string.Empty;
}