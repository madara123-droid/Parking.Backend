using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities
{
    public class Agent : Utilisateur
    {
        public string Matricule { get; set; }
        public Agent(string nom, string email, string telephone, string matricule, string motDepasseHash)
                : base(nom, email, telephone, "Agent", motDepasseHash)
        {
            Matricule = matricule ?? throw new DomainException("Le matricule est obligatoire");
        }

            // Méthodes spécifiques à l'agent
    public Ticket CreerTicketEntree(ParkingSlot place, string immatriculation)
        {
            if (!place.EstDisponible())
                throw new DomainException("La place n'est pas disponible");

            var ticket = new Ticket(place.Id, DateTime.Now, immatriculation);
            place.Reserver();

            return ticket;

        }
    }
}
