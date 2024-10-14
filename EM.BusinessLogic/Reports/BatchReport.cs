using System;
using System.Collections.Generic;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Reports.Validation;
using EM.BusinessLogic.DomainServices;
using NewRelic.Api.Agent;
using System.Configuration;
using System.IO;

namespace EM.BusinessLogic.Reports
{
    public class BatchReport : BaseEntity
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string BatchName { get; set; }
        public string DestinationFolder { get; set; }

        public bool AppendJobNumberInName { get; set; }
        public bool PrefixClientCompanyIdInName { get; set; }
        public bool IncludeFiscalPeriodInName { get; set; }
        public bool IncludePlanFasParameterReport { get; set; }
        public bool IncludeDateInName { get; set; }
        public bool FtpReport { get; set; }
        public bool SuppressReportParametersOnCSV { get; set; }
        public bool HasSchedule { get; set; }

        public bool RunBatchOnce { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }

        public FtpProfile FtpProfile { get; set; }
        public BatchReportSchedule Schedule { get; set; }
        /// <summary>
        /// Collection of reports with associated processing order index
        /// </summary>
        public List<BatchReportEntry> Reports { get; set; }

        //Below 1 property added by Shravan 28-Nov-18
        public List<BatchReportJob> Jobs { get; set; }

        public BatchReport()
        {
            Reports = new List<BatchReportEntry>();
            FtpProfile = new FtpProfile();
            Schedule = new BatchReportSchedule();
            Jobs = new List<BatchReportJob>();
        }

        [Transaction]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public ISaveResult Save(IReportRepository reportRepository, ICompanyRepository companyRepository, int companyId, int roleId)
        {
            if(this.CompanyId == 0)
                this.CompanyId = companyId;

            if (this.RoleId == 0)
                this.RoleId = roleId;

            var reportFolder = ConfigurationManager.AppSettings["Int_Report_Folder"];
            var reportTypeFolder = ConfigurationManager.AppSettings["Batch_Report_SubFolder"].Trim();
            var clientCompanyId = companyRepository.GetCompanyClientId(companyId);
            this.DestinationFolder = Path.Combine(reportFolder, clientCompanyId,reportTypeFolder);

            var validator = new BatchReportValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return reportRepository.PersistBatchReport(this);
            }
            
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }
    }
}
