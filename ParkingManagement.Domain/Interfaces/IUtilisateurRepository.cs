using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Entities;

namespace ParkingManagement.Domain.Interfaces;

public interface IUtilisateurRepository
{
    Task<Utilisateur?> GetByIdAsync(int id);
    Task<Utilisateur?> GetByEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email);
    Task AddAsync(Utilisateur utilisateur);
    Task UpdateAsync(Utilisateur utilisateur);
    Task SaveAsync();
}