using EM.DTO.Logi.Enums;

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
        public short SecurityLevel { get; set; }
    }
}
