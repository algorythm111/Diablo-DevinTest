using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Get Logi View Data
    /// </summary>
    public class LogiViewData
    {
        public List<LogiAdapter> Adapters { get; set; }
        public string ViewType { get; set; }
        public int Version { get; set; }
        public string Id { get; set; }
        public string ObjectType { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Location { get; set; }
        public string FriendlyName { get; set; }
        public string FriendlyFullName { get; set; }
        public string FriendlyLocation { get; set; }
        public List<string> FriendlyLocationElements { get; set; }
        public string Description { get; set; }
        public string ProjectId { get; set; }
        public bool IsCheckedOut { get; set; }
    }
}
