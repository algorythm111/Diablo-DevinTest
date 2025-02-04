using EM.BusinessLogic.Connectors.Enums;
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
    public class RowBase
    {
        public int RecNum { get; set; }
        public Dictionary<int, string> Row { get; set; }  // Key : custom import layout columnId, Value: Data Value

    }

    public class ErrorRow : RowBase
    {
        public IList<string> Errors { get; set; }
    }

    public class TransferEdit
    {
        public TransferEditRequestType RequestType { get; set; }
        public RowBase[] Items { get; set; }
    }
}
