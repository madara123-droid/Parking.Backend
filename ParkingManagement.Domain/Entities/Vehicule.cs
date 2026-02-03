using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Exceptions;

namespace ParkingManagement.Domain.Entities
{
    public class Vehicule
    {
        public int Id { get; set; }
        public string Immatriculation { get; private set; }
        public string TypeVehicule { get; private set; }
        public string Marque { get; private set; }
        public string Modele { get; private set; }
        public DateTime DateAjout { get; private set; }

        //Relation
        public int ClientId { get; private set; }
        public Client Client { get; private set; }

        public Vehicule(string immatriculation, string typeVehicule, string marque, string modele, int clientId)
        {
            Immatriculation = immatriculation ?? throw new DomainException("L'immatriculation est obligatoire");
            TypeVehicule = typeVehicule ?? "VOITURE";
            Marque = marque;
            Modele = modele;
            ClientId = clientId;
            DateAjout = DateTime.UtcNow;

            ValiderImmtriculation();
        }

        private void ValiderImmtriculation()
        {
            //Validation immatriculation
            if (Immatriculation.Length < 4 || Immatriculation.Length > 20)
            {
                throw new DomainException("L'immatriculation doit contenir entre 4 et 20 caractères");
            }
        }

        public void ModifierInfos(string marque, string modele, string typeVehicule)
        {
            Marque = marque;
            Modele = modele;
            typeVehicule = typeVehicule;
        }

        protected Vehicule() {}



        }
    }

