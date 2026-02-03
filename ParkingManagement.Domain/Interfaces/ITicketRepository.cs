using ParkingManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Entities;

namespace ParkingManagement.Domain.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);
    Task<Ticket?> GetByNumeroAsync(string numeroTicket);
    Task<IEnumerable<Ticket>> GetTicketsEnCoursAsync();
    Task<IEnumerable<Ticket>> GetByClientAsync(int clientId);
    Task AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task SaveAsync();
}