using ParkingManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using ParkingManagement.Domain.Entities;

namespace ParkingManagement.Domain.Interfaces;

public interface ITarifRepository
{
    Task<Tarif?> GetByIdAsync(int id);
    Task<Tarif?> GetTarifActuelAsync(string typePlace, int parkingId);
    Task<IEnumerable<Tarif>> GetTarifsByParkingAsync(int parkingId);
    Task<IEnumerable<Tarif>> GetTarifsActifsAsync(int parkingId);
    Task AddAsync(Tarif tarif);
    Task UpdateAsync(Tarif tarif);
    Task SaveAsync();
}