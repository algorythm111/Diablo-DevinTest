using EM.DTO.Logi.Enums;

namespace EM.BusinessLogic.Logi
{
    public class LogiGroupDbOperation : LogiGroupResult
    {
        public LogiGroupOperationType Type { get; set; } = LogiGroupOperationType.Create;
        public string ComposerPrivilegesAdded { get; set; }
        public short SecurityLevel { get; set; }
        public bool Status { get; set; }
    }
}
