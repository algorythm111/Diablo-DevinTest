namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Abstraction for an Oracle sequence. Use this to keep raw SQL out of business logic and to promote testability.
    /// </summary>
    public interface ISequence
    {
        public string Name { get; }
        decimal GetNextVal();
    }
}