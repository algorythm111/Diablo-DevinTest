using System.Collections.Generic;

namespace EM.BusinessLogic.Connectors
{
    public class TransferErrorRows
    {
        public bool IsVerifiedOrSubmitted { get; set; }
        public List<ColumnMeta> Columns { get; set; }
        public List<Dictionary<string, string>> Rows { get; set; }
    }

    public class ColumnMeta
    {
        public string DisplayName { get; set; }
        public string Key { get; set; }
        public bool IsEditable { get; set; } = true;
    }
}
