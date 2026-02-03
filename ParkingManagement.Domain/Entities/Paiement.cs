using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;
using ParkingManagement.Domain.Enums;


namespace ParkingManagement.Domain.Entities
{
    public class Paiement
    {
        public int Id { get; private set; }
        public string ReferencePaiement { get; private set; }
        public DateTime DatePaiement { get; private set; }
        public decimal Montant { get; private set; }
        public ModePaiement ModePaiement { get; private set; }
        public StatutPaiement Statut { get; private set; }
        public string? TransactionId { get; private set; }

        //Relation
        public int TicketId { get; private set; }
        public Ticket Ticket { get; private set; }

        public Paiement (int ticketId, decimal montant, ModePaiement modePaiement)
        {
            TicketId = ticketId;
            Montant = montant > 0 ? montant : throw new DomainException("Le montant doit etre positif");
            ModePaiement = modePaiement;
            DatePaiement = DateTime.UtcNow;
            Statut = StatutPaiement.EN_ATTENTE;
            ReferencePaiement = GeneratePaymentReference();


        }

        public void ConfirmerPaiement(string transactionId)
        {

            if (Statut != StatutPaiement.EN_ATTENTE)
                throw new DomainException("Seuls les paiements en attente peuvent être confirmés");

            Statut = StatutPaiement.CONFIRME;
            TransactionId = transactionId;
            Ticket.MarquerCommePaye();
        }
        public void Echouer()
        {
            Statut = StatutPaiement.ECHOUE;
        }
        public void Annuler()
        {
            Statut = StatutPaiement.ANNULE;
        }
        public bool EstReussi() => Statut == StatutPaiement.CONFIRME;

        private static string GeneratePaymentReference()
            => $"PAY-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        protected Paiement() { } // Pour EF Core
    }


}

