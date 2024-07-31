namespace EM.DTO.ESPP
{
    public class ESPPManualExportDTO
    {
        public int ConnectorId { get; set; }
        public int ConnectorFileId { get; set; }
        public int EsppPlanId { get; set; }
        public int OfferingPeriodId { get; set; }
        public int PurchasePeriodId { get; set; }
        public int MasterPurchaseId { get; set; }
        public string DestinationCode { get; set; }
        public bool ExportSentItems { get; set; }
        public bool IsDelta { get; set; }
    }
}
