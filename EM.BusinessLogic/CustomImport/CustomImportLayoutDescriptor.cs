using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class CustomImportLayoutDescriptor
    {
        public int? CImpLayoutId { get; set; }
        public int ConnectorCompanyFileId { get; set; }
        public string Name { get; set; }
        public string FileTypeName { get; set; }
        public int FileTypeId { get; set; }
        public string LayoutType { get; set; }
        public string FileNameTemplate { get; set; }
        public IEnumerable<FileTypeConfig> Configs { get; set; }
        public CustomImportOperationType? ImportType { get; set; }
        public string ActionType { get; set; }

        public string FileTypeCategoryCode { get; set; }   
        public string FileTypeCategoryDisplayName { get; set; }
    }
}
