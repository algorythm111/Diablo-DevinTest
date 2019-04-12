using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Reports.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Reports
{
    public class FormReport
    {
        public string ReportCode { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string CurrencySymbol { get; set; }
        public DateTime ExerciseFromDate { get; set; }
        public DateTime ExerciseToDate { get; set; }
        public bool IsSOA { get; set; }
        public bool IsESPP { get; set; }
        public List<FormReportGraph> FormReportGraphs {get; set; }

        public FormReport()
        {
            FormReportGraphs = new List<FormReportGraph>();
        }
    }
}
