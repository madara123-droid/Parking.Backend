using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Entities;
// 📦 Import des entités du domaine (ici, la classe Parking).
// Cela permet d’utiliser le type Parking dans l’interface.

namespace ParkingManagement.Domain.Interfaces;
// 📂 Organisation du code : cette interface est rangée dans le dossier "Interfaces" du domaine.
// Les interfaces définissent des contrats que les repositories doivent respecter.

public interface IParkingRepository
// 📝 Déclaration de l’interface IParkingRepository.
// Une interface définit les méthodes qu’un repository doit implémenter.
// Ici, c’est le contrat pour gérer les données liées aux parkings.
{
    Task<Parking?> GetByIdAsync(int id);
    // 🔍 Récupère un parking par son identifiant (id).
    // Retourne Parking ou null si aucun parking n’est trouvé.
    // Utilise Task car c’est une opération asynchrone (accès BD).

    Task<IEnumerable<Parking>> GetAllAsync();
    // 📋 Récupère la liste de tous les parkings.
    // Retourne une collection de Parking (IEnumerable).

    Task AddAsync(Parking parking);
    // ➕ Ajoute un nouveau parking dans la base.
    // Paramètre : un objet Parking à insérer.

    Task UpdateAsync(Parking parking);
    // ✏️ Met à jour un parking existant.
    // Paramètre : l’objet Parking avec ses nouvelles valeurs.

    Task DeleteAsync(int id);
    // ❌ Supprime un parking par son identifiant.
    // Paramètre : l’id du parking à supprimer.

    Task SaveAsync();
    // 💾 Sauvegarde les changements dans la base de données.
    // Utile pour valider les opérations (Add, Update, Delete).
}