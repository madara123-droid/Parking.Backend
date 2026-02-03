using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;
using ParkingManagement.Domain.Enums;



namespace ParkingManagement.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; private set; }
        public string NumeroReservation { get; private set; }
        public DateTime DateDebut { get; private set; }
        public DateTime DateFin { get; private set; }
        public StatutReservation Statut { get; set; }
        public string ImmatriculationVehicule { get; private set; }
        public string? QRCode { get; private set; }
        public DateTime DateCreation { get; private set; }

        // Relations
        public int ParkingSlotId { get; private set; }
        public ParkingSlot ParkingSlot { get; private set; }

        public int ClientId { get; private set; }
        public Client Client { get; private set; }

        public Reservation(int parkingSlotId, int clientId, DateTime dateDebut,
       DateTime dateFin, string immatriculationVehicule)
        {
            ParkingSlotId = parkingSlotId;
            ClientId = clientId;
            DateDebut = dateDebut;
            DateFin = dateFin;
            ImmatriculationVehicule = immatriculationVehicule ?? throw new DomainException("L'immatriculation du véhicule est obligatoire");
            Statut = StatutReservation.CONFIRMEE;
            NumeroReservation = GenerateReservationNumber();
            DateCreation = DateTime.UtcNow;

            ValiderDates();
        }

        public decimal CalculerMontant()
        {
            var dureeHeures = (DateFin - DateDebut).TotalHours;
            return Math.Round((decimal)dureeHeures * ParkingSlot.TarifHoraire, 2);
        }

        public void ConfirmerPaiement(string qrCode)
        {
            if (Statut != StatutReservation.EN_ATTENTE_PAIEMENT)
                throw new DomainException("Seules les réservations en attente de paiement peuvent être confirmées");

            Statut = StatutReservation.CONFIRMEE;
            QRCode = qrCode;
        }

        public void Annuler()
        {
            if (Statut == StatutReservation.TERMINEE || Statut == StatutReservation.ANNULEE)
                throw new DomainException("Impossible d'annuler une réservation terminée ou déjà annulée");

            Statut = StatutReservation.ANNULEE;
            ParkingSlot?.Liberer();
        }

        public void MarquerCommeTerminee()
        {
            if (Statut != StatutReservation.CONFIRMEE)
                throw new DomainException("Seules les réservations confirmées peuvent être marquées comme terminées");

            Statut = StatutReservation.TERMINEE;
            ParkingSlot?.Liberer();
        }

        public bool EstEnCours()
        {
            var now = DateTime.Now;
            return Statut == StatutReservation.CONFIRMEE && now >= DateDebut && now <= DateFin;
        }

        private void ValiderDates()
        {
            if (DateDebut < DateTime.Now.AddMinutes(-5)) // 5 minutes de tolérance
                throw new DomainException("La date de début ne peut pas être dans le passé");

            if (DateFin <= DateDebut)
                throw new DomainException("La date de fin doit être après la date de début");

            if ((DateFin - DateDebut).TotalHours < 1)
                throw new DomainException("La réservation doit durer au moins 1 heure");
        }

        private static string GenerateReservationNumber()
            => $"RES-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        protected Reservation() { } // Pour EF Core
    }

}

