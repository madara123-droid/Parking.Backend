namespace ParkingManagement.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public string Entity { get; } // C'est le nom de l'entité qui n'a pas été trouvée
    public object Key { get; } // C'est la clé ou l'identifiant de l'entité

    public NotFoundException(string entity, object key)
        : base($"L'entité '{entity}' avec l'identifiant '{key}' n'a pas été trouvée.")
    {
        Entity = entity;
        Key = key;
    }

    public NotFoundException(string message) : base(message)
    {
        Entity = "Unknown";
        Key = "Unknown";
    }
}