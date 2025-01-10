using Newtonsoft.Json;

namespace EM.DTO.Connectors
{
    public class CustomImportFileDTO
    {
        public int LayoutId { get; set; }
        public string ActionType { get; set; }
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
    }
}
