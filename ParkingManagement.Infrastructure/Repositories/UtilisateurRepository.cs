using ParkingManagement.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;
using ParkingManagement.Infrastructure.Data;

namespace ParkingManagement.Infrastructure.Repositories;

public class UtilisateurRepository : IUtilisateurRepository

    //proprites
{
    private readonly ParkingDbContext _context;

    // constructeur pour definir le contexte de la base de donnee
    public UtilisateurRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<Utilisateur?> GetByIdAsync(int id)
    {
        return await _context.Utilisateurs.FindAsync(id);
    }

    public async Task<Utilisateur?> GetByEmailAsync(string email)
    {
        return await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExisteAsync(string email)
    {
        return await _context.Utilisateurs
            .AnyAsync(u => u.Email == email);
    }

    public async Task AddAsync(Utilisateur utilisateur)
    {
        await _context.Utilisateurs.AddAsync(utilisateur);
    }

    public async Task UpdateAsync(Utilisateur utilisateur)
    {
        _context.Utilisateurs.Update(utilisateur);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}