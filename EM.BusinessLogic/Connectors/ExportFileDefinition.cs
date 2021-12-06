using System;

namespace EM.BusinessLogic.Connectors
{
    public class ExportFileDefinition
    {
        public int ConnectorCompanyFileId { get; set; }
        public int ConnectorFileId { get; set; }
        public string FileName { get; set; }
        public string DefaultFileName { get; set; }
        public string Description { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public bool IsIncluded { get; set; }
        public bool IsOptional { get; set; }
    }
}
