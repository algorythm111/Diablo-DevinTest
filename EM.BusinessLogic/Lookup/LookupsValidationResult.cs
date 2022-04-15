namespace EM.BusinessLogic.Lookup
{
    public enum Status
    {
        Successful,
        Failed
    }
    public class LookupsValidationResult
    {
        public Status Status { get; set; }
        public string Message { get; set; }
        public LookupsValidationResult()
        {
            Status = Status.Successful;
            Message = string.Empty;
        }
        public LookupsValidationResult(string message)
        {
            Status = Status.Failed;
            Message = message;
        }
    }
}
