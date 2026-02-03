using ParkingManagement.Domain.Entities;
using System;// importation des outils de base de c#
using System.Collections.Generic;//imporatation du type liste
using System.Linq;// cela permet de filter ou manipuler des liste
using System.Text;// cela permet de gerer des textes
using System.Threading.Tasks;//pour utiliser  async et await

namespace ParkingManagement.Domain.Interfaces // cela permet de regrouper des fichier lier un peu comme une sorte de dossier. Aussi c'est lui que tu utilise pour l'importation.
{
    public interface IPlaceRepository // ici le mot interface est un contrat qui dit a une classe ce que elle doit faire
    {
        //tout ce qui est en dessous ces sonr des methodes
        Task<ParkingSlot> GetByIdAsync(Guid id);
        Task<IEnumerable<ParkingSlot>> GetAllAsync();
        Task<IEnumerable<ParkingSlot>> GetPlacesDisponiblesAsync();
        Task AddAsync(ParkingSlot place);
        Task UpdateAsync(ParkingSlot place);
    }
}
