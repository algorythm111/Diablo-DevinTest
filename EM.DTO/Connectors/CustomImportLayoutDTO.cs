using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class CustomImportLayoutDTO
    {
        public int FileTypeId { get; set; }
        public string LayoutName { get; set; }
        public string IgnoredLines { get; set; }
        public int? ConnectorFileDataTypeId { get; set; }
        public int? ConnectorCompanyFileId { get; set; }
        public int? ConnectorFileId { get; set; }
        public int OperationType { get; set; }
        public List<CustomImportLayoutColumnDTO> LayoutColumns { get; set; }
        public string ActionType { get; set; }
        public string FileNameTemplate { get; set; }
    }
}

