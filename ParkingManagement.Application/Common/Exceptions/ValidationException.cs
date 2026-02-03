using FluentValidation.Results;

namespace ParkingManagement.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public ValidationException() : base("Une ou plusieurs erreurs de validation sont survenues.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures) : this()// this calls the first constructor
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }

    public IDictionary<string, string[]> Errors { get; }
}