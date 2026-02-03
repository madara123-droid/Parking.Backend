using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ParkingManagement.Domain.Interfaces;

public interface IQrCodeService
{
    Task<string> GenerateQrCodeAsync(string content);
}