using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports.Validation;
using System.Collections.Generic;
using NewRelic.Api.Agent;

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

        [Transaction]
        public ISaveResult Submit(IReportRepository reportRepository, int roleId, int userId, int companyId)
        {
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
