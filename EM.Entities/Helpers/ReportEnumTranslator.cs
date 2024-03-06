using System;
using EM.BusinessLogic.Reports.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class ReportEnumTranslator
    {
        [Transaction]
        public ReportSource TranslateReportSource(int code)
        {
            if (code == 0) return ReportSource.Other;
            if (code == 1) return ReportSource.Standard;
            if (code == 2) return ReportSource.ReportBuilder;
            if (code == 3) return ReportSource.UserDefined;
            throw new ArgumentException("Cannot translate " + code + " to a ReportSource enum");
        }

        [Transaction]
        public ReportSource TranslateReportSource(string code)
        {
            if (code == "Other") return ReportSource.Other;
            if (code == "Standard for Report Builder") return ReportSource.Standard;
            if (code == "Data source for Report Builder") return ReportSource.ReportBuilder;
            if (code == "User Defined Report") return ReportSource.UserDefined;
            throw new ArgumentException("Cannot translate " + code + " to a ReportSource enum");
        }

        [Transaction]
        public int TranslateReportSource(ReportSource code)
        {
            if (code == ReportSource.Other) return 0;
            if (code == ReportSource.Standard) return 1;
            if (code == ReportSource.ReportBuilder) return 2;
            if (code == ReportSource.UserDefined) return 3;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public FilterType TranslateFilterType(string code)
        {
            if (code.ToUpper().Trim() == "TEXTBOXFILTER") return FilterType.Text;
            if (code.ToUpper().Trim() == "DROPDOWNFILTER") return FilterType.DropDown;
            if (code.ToUpper().Trim() == "LISTBOXFILTER") return FilterType.CheckboxDropDown;
            if (code.ToUpper().Trim() == "CHECKBOXFILTER") return FilterType.Checkbox;
            if (code.ToUpper().Trim() == "CHECKBOXLISTFILTER") return FilterType.CheckboxDropDown;
            if (code.ToUpper().Trim() == "RADIOBUTTONLISTFILTER") return FilterType.RadioList;
            if (code.ToUpper().Trim() == "DATERANGEFILTER") return FilterType.DateRange;
            if (code.ToUpper().Trim() == "DATERANGEWITHCALENDERFILTER") return FilterType.DateRange;
            if (code.ToUpper().Trim() == "SEARCHANDADDLISTBOXFILTER") return FilterType.SearchAndAdd;
            if (code.ToUpper().Trim() == "DATEPICKERFILTER") return FilterType.DatePicker;
            throw new ArgumentException("Cannot translate " + code + " to a FilterType enum");
        }
    }
}
