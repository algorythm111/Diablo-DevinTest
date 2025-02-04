using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class CustomImportLayoutDescriptor
    {
        public int CImpLayoutId { get; set; }
        public string Name { get; set; }
        public string FileTypeName { get; set; }
        public int FileTypeId { get; set; }
        public IEnumerable<FileTypeConfig> Configs { get; set; }
    }
}
