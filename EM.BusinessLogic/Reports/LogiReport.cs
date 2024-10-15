using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Reports.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Reports
{
    public class LogiReport
    {
        public int ReportId { get; set; }
        public string ReportCode { get; set; }
        public string LogiReportId { get; set; }
        public string Category { get; set; }
        public int? CategoryId { get; set; }
        public string SubCategory { get; set; }
        public int? SubCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string StoredProcedureName { get; set; }
        public string TempTable { get; set; }
        public bool CompanySpecific { get; set; }
        public int? CompanyId { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsSystemGenerated { get; set; }
        public bool IsAdhocReport { get; set; }
        public bool IsCustomizable { get; set; }

        public RoleEnum Role { get; set; }
        public int UserId { get; set; }
        public string CreatedBy { get; set; } = String.Empty;
        public string SessionId { get; set; }
        public string LogiBaseUrl { get; set; }
        public int LogiTokenTimeout { get; set; }

        public LogiReport(){}
        public LogiReport(int roleId, int userId, string reportCode, int companyId)
        {
            CompanyId = companyId;
            ReportCode = reportCode;
            Role = (RoleEnum)roleId;
            UserId = userId;
        }

        public bool IsValid { get; set; }
        [Trace]
        public ValidationResult Validate()
        {
            var validator = new LogiReportValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
