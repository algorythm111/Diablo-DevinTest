using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class TransferErrorRowsDTO
    {
        public bool IsVerifiedOrSubmitted { get; set; }
        public List<ColumnMetaDTO> Columns { get; set; } = new List<ColumnMetaDTO>();
        public List<ErrorRowDTO> Rows { get; set; } = new List<ErrorRowDTO>();
    }
    public class ColumnMetaDTO
    {
        public string DisplayName { get; set; }
        public string Key { get; set; }
        public bool IsEditable { get; set; } = true;
        public bool IsRequired { get; set; }
    }
    public class ErrorRowDTO
    {
        public int RecNum { get; set; }
        public IList<string> Errors { get; set; }
        public Dictionary<string, string> Row { get; set; }
    }
}
