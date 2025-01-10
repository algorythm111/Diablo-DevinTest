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
    public class ErrorRowDTO : RowBaseDTO
    {
        public IList<string> Errors { get; set; }
    }

    public class RowBaseDTO
    {
        public int RecNum { get; set; }
        public Dictionary<int, string> Row { get; set; }
    }

    public class TransferEditDTO
    {
        public string RequestType { get; set; }
        public RowBaseDTO[] Items { get; set; }
    }
}
