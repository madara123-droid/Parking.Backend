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

public class ParkingRepository : IParkingRepository
{
    private readonly ParkingDbContext _context;

    public ParkingRepository(ParkingDbContext context)// ici c est un constructeur 
    {
        _context = context;
    }//L’application crée un DbContext et te le donne.

    public async Task<Parking?> GetByIdAsync(int id)
    {
        return await _context.Parkings
            .Include(p => p.Places)
            .Include(p => p.Tarifs)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Parking>> GetAllAsync()
    {
        return await _context.Parkings
            .Include(p => p.Places)
            .ToListAsync();
    }

    public async Task AddAsync(Parking parking)
    {
        await _context.Parkings.AddAsync(parking);
    }

    public async Task UpdateAsync(Parking parking)
    {
        _context.Parkings.Update(parking);
    }

    public async Task DeleteAsync(int id)
    {
        var parking = await GetByIdAsync(id);
        if (parking != null)
        {
            _context.Parkings.Remove(parking);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();// c et ici que tout est envoyer a la base
    }
}