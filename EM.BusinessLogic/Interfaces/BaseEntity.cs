namespace EM.BusinessLogic.Interfaces
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool IsValid { get; protected internal set; }

    }
}
