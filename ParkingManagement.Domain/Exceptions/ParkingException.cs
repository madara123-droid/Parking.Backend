using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Domain.Exceptions
{
    public class ParkingException : DomainException
    {
        public ParkingException(string message) : base(message) { }

        public static ParkingException CapaciteMaximalAtteinte()
                => new ParkingException("La capacité maximale du parking a été atteinte.");

        public static ParkingException PlaceNonTouvee(string numero)
            => new ParkingException($"La place de parking avec le numéro '{numero}' n'a pas été trouvée.");

        public class ReservationException : DomainException
        {
            public ReservationException(string message) : base( message) { }

            public static ReservationException DatesInvalides()
                => new ReservationException("Les dates de réservation sont invalides");

            public static ReservationException DureeMinimumNonAtteinte()
                => new ReservationException("La réservation doit durer au moins 1 heure");

            public static ReservationException DejaAnnulee()
                => new ReservationException("Impossible de modifier une réservation annulée");
        }

        public class PaiementException : DomainException
        {
            public PaiementException(string message) : base( message) { }

            public static PaiementException MontantInvalide()
                => new PaiementException("Le montant du paiement doit être positif");

            public static PaiementException ModePaiementNonSupporté(string mode)
                => new PaiementException($"Le mode de paiement {mode} n'est pas supporté");
        }
    }

}
