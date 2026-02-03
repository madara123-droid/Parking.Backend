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

public class TarifRepository : ITarifRepository
{
    private readonly ParkingDbContext _context;

    public TarifRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<Tarif?> GetByIdAsync(int id)
    {
        return await _context.Tarifs
            .Include(t => t.Parking)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tarif?> GetTarifActuelAsync(string typePlace, int parkingId)
    {
        return await _context.Tarifs
            .Where(t => t.TypePlace == typePlace &&
                       t.ParkingId == parkingId &&
                       t.EstActif &&
                       t.DateDebut <= DateTime.UtcNow &&
                       (t.DateFin == null || t.DateFin >= DateTime.UtcNow))
            .OrderByDescending(t => t.DateDebut)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Tarif>> GetTarifsByParkingAsync(int parkingId)
    {
        return await _context.Tarifs
            .Where(t => t.ParkingId == parkingId)
            .OrderByDescending(t => t.DateDebut)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarif>> GetTarifsActifsAsync(int parkingId)
    {
        return await _context.Tarifs
            .Where(t => t.ParkingId == parkingId &&
                       t.EstActif &&
                       t.DateDebut <= DateTime.UtcNow &&
                       (t.DateFin == null || t.DateFin >= DateTime.UtcNow))
            .ToListAsync();
    }

    public async Task AddAsync(Tarif tarif)
    {
        await _context.Tarifs.AddAsync(tarif);
    }

    public async Task UpdateAsync(Tarif tarif)
    {
        _context.Tarifs.Update(tarif);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}