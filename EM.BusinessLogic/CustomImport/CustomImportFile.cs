using EM.BusinessLogic.CustomImport.Enums;

namespace EM.BusinessLogic.CustomImport
{
    public class CustomImportFile
    {
        public int? LayoutId { get; set; }
        public ActionType? ActionType { get; set; }
        public string FileName { get; set; }
        public int ConnectorCompanyFileId { get; set; }
        public byte[] FileContent { get; set; }
    }
}
