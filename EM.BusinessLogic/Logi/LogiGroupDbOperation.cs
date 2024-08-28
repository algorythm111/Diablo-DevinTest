namespace EM.BusinessLogic.Logi
{
    public class LogiGroupDbOperation : LogiGroupResult
    {
        public LogiGroupDbOperation()
        {
            Type = LogiGroupOperationType.Create;
        }
        public LogiGroupOperationType Type { get; set; }
        public string GroupName { get; set; }
        public byte SecurityMatrix { get; set; }
    }

    public enum LogiGroupOperationType : byte
    {
        Create = 0,
        Update = 1,
        Delete = 2
    }
}
