using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Infrastructure.Services;

public class EmailService : IEmailService
{
    public Task SendReservationConfirmationAsync(string email, string reservationNumber, DateTime start, DateTime end)
    {
        throw new NotImplementedException();
    }
}