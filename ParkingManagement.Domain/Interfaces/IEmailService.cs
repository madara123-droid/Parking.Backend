using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ParkingManagement.Domain.Interfaces;

public interface IEmailService
{
    Task SendReservationConfirmationAsync(string email, string reservationNumber, DateTime start, DateTime end);
}