using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class FileType
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string FileName { get; set; }
        public int ConnectorFileDataTypeId { get; set; }
        public int ConnectorFileId { get; set; }
        public decimal? CategoryId { get; set; }
        public string CategoryDisplayName { get; set; }
        public IEnumerable<FileTypeConfig> Configs { get; set; }
    }
}
