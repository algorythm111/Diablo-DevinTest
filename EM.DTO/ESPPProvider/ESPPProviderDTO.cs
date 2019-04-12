using EM.DTO.Brokers;

namespace EM.DTO.ESPPProvider
{
    public class ESPPProviderDTO
    {
        public int ConnectorId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Relationship { get; set; }
        public ScheduleDTO ImportSchedule { get; set; }
        public ScheduleDTO ExportSchedule { get; set; }
    }
}