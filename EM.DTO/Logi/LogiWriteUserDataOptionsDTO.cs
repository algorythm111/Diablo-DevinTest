using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Write User Data Options DTO
    /// </summary>
    public class LogiWriteUserDataOptionsDto
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public Guid? TenantId { get; set; }
        public bool? IsTenantAgnostic { get; set; }
    }

}
