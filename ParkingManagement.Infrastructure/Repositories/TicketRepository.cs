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

public class TicketRepository : ITicketRepository
{
    private readonly ParkingDbContext _context;

    public TicketRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.ParkingSlot)
            .Include(t => t.Paiement)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket?> GetByNumeroAsync(string numeroTicket)
    {
        return await _context.Tickets
            .Include(t => t.ParkingSlot)
            .Include(t => t.Paiement)
            .FirstOrDefaultAsync(t => t.NumeroTicket == numeroTicket);
    }

    public async Task<IEnumerable<Ticket>> GetTicketsEnCoursAsync()
    {
        return await _context.Tickets
            .Include(t => t.ParkingSlot)
            .Where(t => t.HeureSortie == null)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ticket>> GetByClientAsync(int clientId)
    {
        // Cette implémentation suppose qu'on peut lier les tickets aux clients via l'immatriculation
        // Tu devras peut-être adapter selon ta logique métier
        return await _context.Tickets
            .Include(t => t.ParkingSlot)
            .Where(t => _context.Clients.Any(c =>
                c.Id == clientId &&
                (c.ImmatriculationPrincipale == t.Immatriculation ||
                 c.Vehicules.Any(v => v.Immatriculation == t.Immatriculation))))
            .ToListAsync();
    }

    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}