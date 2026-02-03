using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Interfaces;
using ParkingManagement.Infrastructure.Data;

namespace ParkingManagement.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ParkingDbContext _context;

    public ReservationRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.ParkingSlot)
            .Include(r => r.Client)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reservation?> GetByNumeroAsync(string numeroReservation)
    {
        return await _context.Reservations
            .Include(r => r.ParkingSlot)
            .Include(r => r.Client)
            .FirstOrDefaultAsync(r => r.NumeroReservation == numeroReservation);
    }

    public async Task<IEnumerable<Reservation>> GetReservationsClientAsync(int clientId)
    {
        return await _context.Reservations
            .Include(r => r.ParkingSlot)
            .Where(r => r.ClientId == clientId)
            .OrderByDescending(r => r.DateCreation)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetReservationsEnCoursAsync()
    {
        var now = DateTime.Now;
        return await _context.Reservations
            .Include(r => r.ParkingSlot)
            .Include(r => r.Client)
            .Where(r => r.Statut == StatutReservation.CONFIRMEE &&
                       r.DateDebut <= now &&
                       r.DateFin >= now)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetByParkingSlotAsync(int parkingSlotId)
    {
        return await _context.Reservations
            .Include(r => r.Client)
            .Where(r => r.ParkingSlotId == parkingSlotId)
            .OrderByDescending(r => r.DateCreation)
            .ToListAsync();
    }

    public async Task AddAsync(Reservation reservation)
    {
        await _context.Reservations.AddAsync(reservation);
    }

    public async Task UpdateAsync(Reservation reservation)
    {
        _context.Reservations.Update(reservation);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}