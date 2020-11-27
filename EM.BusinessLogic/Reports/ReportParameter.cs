using System;

namespace EM.BusinessLogic.Reports
{
    public class ReportParameter
    {
        public ReportParameter()
        {
            
        }

        public ReportParameter(string paramCode, string paramValue, int? paramId = null, DateTime? paramFromDate = null, DateTime? paramToDate = null, decimal? paramNumeric = null, string paramName = "")
        {
            ParamCode = paramCode;
            ParamValue = paramValue;
            ParamId = paramId;
            ParamFromDate = paramFromDate;
            ParamToDate = paramToDate;
            ParamNumeric = paramNumeric;
            ParamName = paramName;
        }

        public string ParamCode { get; set; }
        public int? ParamId { get; set; }
        public string ParamValue { get; set; }
        public DateTime? ParamFromDate { get; set; }
        public DateTime? ParamToDate { get; set; }
        public decimal? ParamNumeric { get; set; }
        public string ParamName { get; set; }
        public string ReportJsonData { get; set; }
    }
}
