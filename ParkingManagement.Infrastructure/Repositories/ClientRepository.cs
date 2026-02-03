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

public class ClientRepository : IClientRepository
{
    private readonly ParkingDbContext _context;

    public ClientRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await _context.Clients
            .Include(c => c.Vehicules)
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Client?> GetByEmailAsync(string email)
    {
        return await _context.Clients
            .Include(c => c.Vehicules)
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<Client?> GetByImmatriculationAsync(string immatriculation)
    {
        return await _context.Clients
            .Include(c => c.Vehicules)
            .FirstOrDefaultAsync(c => c.ImmatriculationPrincipale == immatriculation ||
                                     c.Vehicules.Any(v => v.Immatriculation == immatriculation));
    }

    public async Task<IEnumerable<Client>> GetAllAsync()
    {
        return await _context.Clients
            .Include(c => c.Vehicules)
            .ToListAsync();
    }

    public async Task AddAsync(Client client)
    {
        await _context.Clients.AddAsync(client);
    }

    public async Task UpdateAsync(Client client)
    {
        _context.Clients.Update(client);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}