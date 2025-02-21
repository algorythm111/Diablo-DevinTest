
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Custom Attribute
    /// </summary>
    public  class LogiCustomAttributeDTO
    {
        public string Key { get; set; }
        public string UIClassName { get; set; }
        public LogiCustomAttributeValue Value { get; set; }
    }
    public class LogiCustomAttributeValue
    {
        public string Description { get; set; }
        public string Id { get; set; }
        public bool IsBuiltIn { get; set; }
        public bool IsMultiValue { get; set; }
        public bool IsSecure { get; set; }
        public string Name { get; set; }
        public string TenantId { get; set; }
        public IList<string> Values { get; set; }
    }
}
