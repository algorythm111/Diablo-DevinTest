namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyFile
    {
        public int ConnectorCompanyFileId { get; set; }
        public string FileName { get; set; }
        public bool Included { get; set; }
        public bool IncludedInManual { get; set; }
        public string TransferType { get; set; } 
    }
}
