namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ICalculationResult : ISaveResult
    {
        decimal CalculatedValue { get; set; }
    }
}
