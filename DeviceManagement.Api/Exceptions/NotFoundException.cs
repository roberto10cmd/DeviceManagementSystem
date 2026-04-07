namespace DeviceManagement.Api.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entity, string id)
        : base($"{entity} with ID '{id}' was not found.")
    {
        Entity = entity;
        EntityId = id;
    }

    public string Entity { get; }
    public string EntityId { get; }
}
