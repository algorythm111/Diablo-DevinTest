using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class ReportColumnInformationDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string ReportCode { get; set; }
        public string SqlColumnName { get; set; }
        public string ColumnHeading { get; set; }
        public string ColumnAlignmentCode { get; set; }
        public decimal? ColumnOrder { get; set; }
        public string SubTotalFlag { get; set; }
        public string ColumnTypeCode { get; set; }

        public bool DisplayInHeader { get; set; }
        public decimal? ControlBreakLevel { get; set; }

        public string PageBreak { get; set; }
        public string SortOrder { get; set; }
        public bool DontPrintRepeatingValues { get; set; }

        public bool ShowOnReport { get; set; }

        public string LinkUrl { get; set; }
        public string LinkUrlParam { get; set; }
        public string LinkUrlXmlParam { get; set; }

        public string AutoAdjustDecimalPlaces { get; set; }
        public decimal Context { get; set; }

        public decimal RoleId { get; set; }
        public decimal UserId { get; set; }

        public decimal? DontPrintRepeatingValuesKey { get; set; }
        public string PageBreakBeforeValue { get; set; }

        public string UseFractionalSharePrecision { get; set; }

        //Below property added by Shravan 26-Oct-18
        public string ComputedColumnData { get; set; }
        public bool IsComputedColumn { get; set; }
        public string FunctionName { get; set; }
        public string Formula { get; set; }
        public string CreateSubTotalOnChange { get; set; }
        public int DecimalPrecision { get; set; }
        public bool IsSelected { get; set; }
        public int OrderIndex { get; set; }

    }
}
