using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Adapter
    /// </summary>
    public class LogiAdapter
    {
        public List<LogiMetricSetBinding> MetricSetBindings { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string FriendlyName { get; set; }
    }
}
