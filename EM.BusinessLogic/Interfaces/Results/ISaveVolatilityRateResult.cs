namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveVolatilityRateResult : ISaveResult
    {
        int CreatedSequenceNumber { get; set; }
        int CreatedVolatilityRateId { get; set; }
    }
}
