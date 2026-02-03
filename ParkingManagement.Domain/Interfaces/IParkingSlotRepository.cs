using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Domain.Interfaces;

public interface IParkingSlotRepository
{
    Task<ParkingSlot?> GetByIdAsync(int id);
    Task<ParkingSlot?> GetByNumeroAsync(string numero);
    Task<IEnumerable<ParkingSlot>> GetPlacesDisponiblesAsync(TypePlace? type = null);
    Task<IEnumerable<ParkingSlot>> GetByParkingIdAsync(int parkingId);
    Task AddAsync(ParkingSlot parkingSlot);
    Task UpdateAsync(ParkingSlot parkingSlot);
    Task SaveAsync();
}