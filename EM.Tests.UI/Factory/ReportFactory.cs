using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Factory
{
    public static class ReportFactory
    {
        public static BatchReport CreateBatchReport(int CompanyId, string CompanyName, string BatchName = null)
        {
            return new BatchReport()
            {
                BatchName = BatchName ?? StaticRandom.GetString(),
                CompanyId = CompanyId,
                CompanyName = CompanyName,
                DestinationFolder = @"D:\SecureFTP\DiabloAuto",
            };
        }

        public static SubmitBatch CreateSubmitBatch(BatchReport batchReport, int fiscalPeriod, string emailForNotification = "")
        {
            return new SubmitBatch()
            {
                BatchReportId = batchReport.Id,
                DestinationFolder = batchReport.DestinationFolder,
                EmailForNotification = emailForNotification,
                FiscalPeriod = fiscalPeriod,
                NotifyOnCompletion = !string.IsNullOrWhiteSpace(emailForNotification),
                ReportDateSelection = "Fiscal Period",
                ReportDates = new List<ReportFilterItem>(),
            };
        }

        public static SubmitBatch CreateSubmitBatch(BatchReport batchReport, DateTime from, DateTime to, DateRange dateRange, string emailForNotification = "")
        {
            return new SubmitBatch()
            {
                BatchReportId = batchReport.Id,
                DateRangeSelected = (char)dateRange,
                DestinationFolder = batchReport.DestinationFolder,
                EmailForNotification = emailForNotification,
                NotifyOnCompletion = !string.IsNullOrWhiteSpace(emailForNotification),
                ReportDateSelection = "Custom Range",
                ReportDates = new List<ReportFilterItem>()
                {
                    new ReportFilterItem(){ Value = from.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") },
                    new ReportFilterItem(){ Value = to.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") },
                },
            };
        }
    }
}
