using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Get Logi Metric Set Binding
    /// </summary>
    public class LogiMetricSetBinding
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public string MetricSetId { get; set; }
        public List<LogiBinding> Bindings { get; set; }
    }
}
