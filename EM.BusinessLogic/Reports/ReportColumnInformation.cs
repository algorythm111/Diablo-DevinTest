using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Reports
{
    public class ReportColumnInformation : BaseEntity
    {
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
        public bool IsComputedColumn { get; set; }

        //Below 3 properties Added by Shravan 27-Dec-18 for report builder
        public string CreateSubTotalOnChange { get; set; }
        public int DecimalPrecision { get; set; }
        public bool IsSelected { get; set; }
        public decimal? FeatureId { get; set; }
        public string CompanyFlag { get; set; }
        public decimal? CSVColumnOrder { get; set; }
    }
}
