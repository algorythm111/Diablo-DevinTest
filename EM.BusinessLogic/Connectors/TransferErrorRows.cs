using System.Collections.Generic;

namespace EM.BusinessLogic.Connectors
{

    public class TransferErrorRows
    {
        public bool IsVerifiedOrSubmitted { get; set; }
        public List<ColumnMeta> Columns { get; set; }
        public List<ErrorRow> Rows { get; set; }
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
        public IEnumerable<string> Errors { get; set; }
        public Dictionary<string, string> Row { get; set; }

    }
}
