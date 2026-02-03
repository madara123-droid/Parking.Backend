using Microsoft.EntityFrameworkCore;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Enums;
using ParkingManagement.Domain.Interfaces;
using ParkingManagement.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ParkingManagement.Infrastructure.Repositories
{
    public class ParkingSlotRepository : IParkingSlotRepository
    {
        private readonly ParkingDbContext _Context;

        public ParkingSlotRepository(ParkingDbContext  context )
        {
            _Context = context;
        }

        public async Task<ParkingSlot?> GetByIdAsync(int id)
        {
            return await _Context.Places
                .Include(p => p.Parking)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<ParkingSlot?> GetByNumeroAsync(string numero)
        {
            return await _Context.Places
                .Include(p => p.Parking)
                .FirstOrDefaultAsync(p => p.Numero == numero);
        }
        public async Task<IEnumerable<ParkingSlot>> GetPlacesDisponiblesAsync(TypePlace? type = null)
        {
            var query = _Context.Places
                .Include(p => p.Parking)
                .Where(p => p.Statut == StatutPlace.LIBRE);

            if (type.HasValue)
            {
                query = query.Where(p => p.Type == type.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<ParkingSlot>> GetByParkingIdAsync(int parkingId)
        {
            return await _Context.Places
                .Where(p => p.ParkingId == parkingId)
                .Include(p => p.Parking)
                .ToListAsync();
        }

        public async Task AddAsync(ParkingSlot parkingSlot)
        {
            await _Context.Places.AddAsync(parkingSlot);
        }

        public async Task UpdateAsync(ParkingSlot parkingSlot)
        {
            _Context.Places.Update(parkingSlot);
        }

        public async Task SaveAsync()
        {
            await _Context.SaveChangesAsync();
        }


    }
}
