using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Domain.Enums
{
    public enum ModePaiement
    {
        Cash,              // Espèces
        CreditCard,        // Carte bancaire
        Contactless,       // Sans contact (CB / smartphone)
        Online,            // Paiement en ligne
        Subscription,      // Abonnement
        ElectronicWallet   // Carte / badge rechargeable
    }

}
