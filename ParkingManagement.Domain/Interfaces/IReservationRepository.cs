using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Entities;

namespace ParkingManagement.Domain.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(int id);
    Task<Reservation?> GetByNumeroAsync(string numeroReservation);
    Task<IEnumerable<Reservation>> GetReservationsClientAsync(int clientId);
    Task<IEnumerable<Reservation>> GetReservationsEnCoursAsync();
    Task<IEnumerable<Reservation>> GetByParkingSlotAsync(int parkingSlotId);
    Task AddAsync(Reservation reservation);
    Task UpdateAsync(Reservation reservation);
    Task SaveAsync();
}