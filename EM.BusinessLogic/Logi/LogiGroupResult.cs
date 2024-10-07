using System;

namespace EM.BusinessLogic.Logi
{
    public class LogiGroupResult
    {
        public decimal RoleId { get; set; }
        public Guid LogiGroupId { get; set; }
        public string GroupName { get; set; }
        public  int SecurityLevel { get; set; }
    }
}
