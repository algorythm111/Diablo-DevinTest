using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Connectors
{
    public class TransferErrorRowsDTO
    {
        public List<ColumnMetaDTO> Columns { get; set; }
        public List<Dictionary<string, string>> Rows { get; set; }
    }

    public class ColumnMetaDTO
    {
        public string DisplayName { get; set; }
        public string Key { get; set; }
        public bool IsEditable { get; set; } = true;
    }

}
