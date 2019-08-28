using EM.DTO.Equityholders;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    
    //Added by Shravan 16-Oct-2018
    //To take input for generating computed column
    public class ComputedColumnDTO
    {
        public string ReportCode { get; set; }
        public string SqlColumnName { get; set; }
        public string ColumnName { get; set; }
        public string FunctionName { get; set; }
        public string Formula { get; set; } 
       // public string[] ComputedColumnNames { get; set; }
        public bool IsEdit { get; set; }
        public int PosIndex { get; set; }
        public List<ColumnOrder> ColumnOrder { get; set; }
    }

    public class ColumnOrder
    {
        public string elName { get; set; }
        public int elIndex { get; set; }
    }
}
