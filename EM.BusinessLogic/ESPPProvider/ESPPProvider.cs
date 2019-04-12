using EM.BusinessLogic.Brokers;

namespace EM.BusinessLogic.ESPPProvider
{
    public class ESPPProvider
    {
        public decimal ConnectorId { get; set; }
        public decimal CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Relationship { get; set; }
        public Schedule ImportSchedule { get; set; }
        public Schedule ExportSchedule { get; set; }
    }
}
