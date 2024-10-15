using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionCategoriesToUpdate
    {
        public long RestrictionId { get; set; }
        public bool IsCategory { get; set; }
        public bool? IsCategorySelected { get; set; }
        public bool IncludeAllSubCategories { get; set; }
        public bool IncludeAllReports { get; set; }
        public bool IsSubCategory { get; set; }
        public bool IsSubCategorySelected { get; set; }
        public decimal CategoryId { get; set; }
        public decimal SubCategoryId { get; set; }
        public decimal ReportId { get; set; }
        public bool IsReportSelected { get; set; }

    }
}
