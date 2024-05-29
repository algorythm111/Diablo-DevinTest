using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionCategoriesToUpdate
    {
        public decimal RestrictionId { get; set; }
        public bool IsCategory { get; set; }
        public bool? IsCategorySelected { get; set; }
        public bool IncludeAllSubCategories { get; set; }
        public bool IncludeAllReports { get; set; }
        public bool IsSubCategory { get; set; }
        public bool IsSubCategorySelected { get; set; }
        public decimal CategoryId { get; set; }
        public decimal SubCategoryId { get; set; }
        public string ReportCode { get; set; }
        public bool IsReportSelected { get; set; }

    }
}
