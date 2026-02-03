using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities
{
    public class Client : Utilisateur
    {
        public string ImmatriculationPrincipale { get; private set; }
        private readonly List<Vehicule> _vehicules = new List<Vehicule>();
        public IReadOnlyCollection<Vehicule> Vehicules => _vehicules.AsReadOnly();
        private readonly List<Reservation> _reservations = new();
        public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

        public Client(string nom, string email, string telephone, string immatriculationPrincipale, string motDePasseHash)
        : base(nom, email, telephone, "Client", motDePasseHash)
        {
            ImmatriculationPrincipale = immatriculationPrincipale
                ?? throw new DomainException("L'immatriculation principale est obligatoire");
        }

        // Méthodes métier du client
        public void AjouterVehicule(Vehicule vehicule)
        {
            if (_vehicules.Any(v => v.Immatriculation == vehicule.Immatriculation))
                throw new DomainException("Ce véhicule est déjà enregistré");

            _vehicules.Add(vehicule);
        }

        public Reservation ReserverPlace(ParkingSlot place, DateTime dateDebut, DateTime dateFin, string immatriculation)
        {
            if (!place.EstDisponible())
                throw new DomainException("La place n'est pas disponible");

            if (dateDebut >= dateFin)
                throw new DomainException("La date de fin doit être après la date de début");

            var reservation = new Reservation(place.Id, Id, dateDebut, dateFin, immatriculation);
            _reservations.Add(reservation);

            // Marquer la place comme réservée
            place.Reserver();

            return reservation;
        }

        public void ChangerImmatriculationPrincipale(string nouvelleImmatriculation)
        {
            ImmatriculationPrincipale = nouvelleImmatriculation
                ?? throw new DomainException("L'immatriculation ne peut pas être nulle");
        }

        protected Client() { } // Pour EF Core
    }


}

