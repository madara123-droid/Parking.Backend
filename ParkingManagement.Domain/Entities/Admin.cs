using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Domain.Entities
{
    public class Admin : Utilisateur
    {
        public Admin(string nom, string email, string telephone, string motDePasseHash)

            : base(nom, email, telephone, "Admin", motDePasseHash)
        {}


        // Méthodes spécifiques à l'administrateur
        public void CreerParking(string nom, string adresse, int capaciteTotale)
        {
            // Cette logique sera implémentée dans les command handlers
        }
        // cette classe possede deux constructeur, une pour creer un admin et l'autre our EF Core
        protected Admin() { } // Pour EF Core
    }
}

