using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ParkingManagement.Application.Common.Exceptions;

public class BusinessRuleException : Exception
{
    public string ErrorCode { get; }
    public object Code { get; set; }

    public BusinessRuleException(string errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
}