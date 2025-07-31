namespace EM.BusinessLogic.Connectors
{
    public class ConnectorFile
    {
        public int ConnectorFileId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public string FileNameTemplate { get; set; }
        public string Optional { get; set; }
        public string CacheTableName { get; set; }
        public bool Included { get; set; }
        public int ConnectorCompanyFileId { get; set; }
        public bool IncludedInManual { get; set; }
    }
}
