using EM.BusinessLogic.CustomImport.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class CustomImportLayout
    {
        public int FileTypeId { get; set; }
        public string LayoutName { get; set; }
        public string IgnoredLines { get; set; }
        public int? ConnectorFileDataTypeId { get; set; }
        public int ConnectorFileId { get; set; }
        public int? ConnectorCompanyFileId { get; set; }
        public string FileNameTemplate { get; set; }
        public CustomImportOperationType OperationType { get; set; }
        public List<CustomImportLayoutColumn> LayoutColumns { get; set; }
        public ActionType ActionType { get; set; }
    }
}
