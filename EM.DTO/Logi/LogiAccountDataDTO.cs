using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Account Data dto used for creating new account on to Logi Symphony
    /// </summary>
    public class LogiAccountDataDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string AccountType { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsGlobal { get; set; } = true;
        public bool TrackLogOnHistory { get; set; } = true;
        public int LogOnCount { get; set; }
        public LogiSeatKindDTO SeatKind { get; set; }
        public bool IsSeatReserved { get; set; } = false;
        public string Password { get; set; }
        public bool CanChangePassword { get; set; } = false;
        public string DisplayName { get; set; }
        public string EmailAddress { get; set; }
        public bool IsAccountExpired { get; set; } = false;
        public bool IsPasswordExpired { get; set; } = false;
        public bool IsLocked { get; set; } = false;
        public IList<CustomAttributeData> CustomAttributes { get; set; }
    }
    public class CustomAttributeData
    {
        public string Key { get; set; }
        public Value Value { get; set; }
        public string UIClassName { get; set; }
    }
    public class Value
    {
        public string AttributeId { get; set; }
        public string SingleValue { get; set; }
        public IList<string> Values { get; set; }
    }
}
