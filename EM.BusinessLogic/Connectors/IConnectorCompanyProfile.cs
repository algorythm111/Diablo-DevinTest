using EM.BusinessLogic.Connectors.Enums;

namespace EM.BusinessLogic.Connectors
{
    public interface IConnectorCompanyProfile
    {
        int ConnectorId { get; set; }
        int ConnectorCompanyId { get; set; }
        bool AutomaticApproval { get; set; }
        bool Enabled { get; set; }
        int? ImportScheduleId { get; set; }
        int? ExportScheduleId { get; set; }
        int? ReleaseLookbackDays { get; set; }
        int? ReleaseLookForwardDays { get; set; }
        string ConnectorClientId { get; set; }
        bool InImplementation { get; set; }
        string FileNamePrefix { get; set; }
        ConnectorType ConnectorType { get; }
        ConnectorInterfaceType ConnectorInterfaceType { get; }
        bool UseBankedSharesModel { get; set; }
        public string BofALEPNumber { get; set; }
    }
}
