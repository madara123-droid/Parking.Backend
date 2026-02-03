using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Infrastructure.Services;

public class QrCodeService : IQrCodeService
{
    public async Task<string> GenerateQrCodeAsync(string data)
    {
        // TODO: Générer un vrai QR code
        // Pour l'instant, retourne une chaîne simulée
        await Task.Delay(50);

        return $"QR-{data}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        //Guid.NewGuid() genere un nouveau identifiant unique 
        //.ToString() convertit ce Guid en une haine de caratere 
        //.[..8] prend les 8 premiers caracteres de cette chaine
        //ToUpper() convertit ces caracteres en majuscules
    }
}