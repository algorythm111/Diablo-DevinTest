using EM.BusinessLogic.CustomImport.Enums;

namespace EM.BusinessLogic.CustomImport
{
    public class ImportFileInfo
    {
        public int LayoutId { get; set; }
        public ActionType ActionType { get; set; }
        public byte[] File { get; set; }
    }
}
