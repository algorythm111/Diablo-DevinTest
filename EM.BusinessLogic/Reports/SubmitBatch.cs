using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports.Validation;
using System.Collections.Generic;
using Datadog.Trace.Annotations;
using System.Configuration;
using System.IO;

namespace EM.BusinessLogic.Reports
{
    public class SubmitBatch
    {
        public int BatchReportId { get; set; }
        public string DestinationFolder { get; set; }
        public char DateRangeSelected { get; set; }
        public string EmailForNotification { get; set; }
        public int FiscalPeriod { get; set; }
        public bool NotifyOnCompletion{ get; set; }
        public string ReportDateSelection { get; set; }
        public List<ReportFilterItem> ReportDates { get; set; }

        [Trace]
        public ISaveResult Submit(IReportRepository reportRepository, ICompanyRepository companyRepository, int roleId, int userId, int companyId)
        {
            var reportFolder = ConfigurationManager.AppSettings["Int_Report_Folder"];
            var reportTypeFolder = ConfigurationManager.AppSettings["Batch_Report_SubFolder"].Trim();
            var clientCompanyId = companyRepository.GetCompanyClientId(companyId);
            this.DestinationFolder = Path.Combine(reportFolder, clientCompanyId,reportTypeFolder);

            var validator = new SubmitBatchValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return reportRepository.SubmitBatch(this, roleId, userId, companyId);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }
    }
}
