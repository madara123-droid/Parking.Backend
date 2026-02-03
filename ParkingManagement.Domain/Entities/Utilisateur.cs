using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities
{
    public abstract class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; private set; }
        public string Role { get; private set; }
        public string MotDepasseHash { get; private set; }
        public DateTime DateCreation { get; private set; }
        public bool EstActif { get; private set; }

        protected Utilisateur(string nom, string email, string telephone, string role, string motDePasseHash)
        {
            Nom = nom ?? throw new DomainException("Le nom est obligatoire");
            Email = email ?? throw new DomainException("L'email est obligatoire");
            Telephone = telephone;
            Role = role ?? throw new DomainException("Le rôle est obligatoire");
            MotDepasseHash = motDePasseHash ?? throw new DomainException("Le mot de passe est obligatoire");

            DateCreation = DateTime.UtcNow;
            EstActif = true;

        }

        public void Desactiver() => EstActif = false;
        public void Reactiver() => EstActif = true;
        public void ChangerTelephone(string newtelephone) => Telephone = newtelephone;
        
        //constructeur sans paramètre utilisé par les ORM / la désérialisation.
        // N'utilisez pas directement : les validations sont dans le constructeur principal.
        protected Utilisateur() { }


    }
}
