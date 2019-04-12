namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISavePlanResult : ISaveResult
    {
        int CreatedSequenceNumber { get; set; }
        int CreatedPlanId { get; set; }
    }
}
