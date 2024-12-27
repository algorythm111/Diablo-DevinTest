using System.Collections.Generic;

namespace EM.BusinessLogic.Connectors
{
    public class TransferErrorRows
    {
        public bool IsVerifiedOrSubmitted { get; set; }
        public IList<ColumnMeta> Columns { get; set; }
        public IList<ErrorRow> Rows { get; set; }
    }
    public class ColumnMeta
    {
        public string DisplayName { get; set; }
        public string Key { get; set; }
        public bool IsEditable { get; set; } = true;
        public bool IsRequired { get; set; }
    }
    public class ErrorRow
    {
        public int RecNum { get; set; }
        public IList<string> Errors { get; set; }
        public Dictionary<string, string> Row { get; set; }  // Key : custom import layout coulmnId, Value: Data Value
    }

    public class TransferData
    { 
        public int TransferQueueId { get; set; }
        public int FileRecNum { get; set; }
    }
}

