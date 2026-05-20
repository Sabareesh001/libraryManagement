namespace LibraryManagement.Exceptions
{
    /// <summary>
    /// Exception thrown when an entity is not found in the database.
    /// </summary>
    public class EntityNotFoundException : Exception
    {
        public string EntityType { get; }
        public int EntityId { get; }

        public EntityNotFoundException(string entityType, int entityId)
            : base($"{entityType} with ID {entityId} was not found.")
        {
            EntityType = entityType;
            EntityId = entityId;
        }

        public EntityNotFoundException(string entityType, int entityId, string message)
            : base(message)
        {
            EntityType = entityType;
            EntityId = entityId;
        }
    }
}
