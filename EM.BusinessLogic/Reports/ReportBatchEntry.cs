using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Reports
{
    /// <summary>
    /// DEPRECATED IN FAVOR OF BATCHREPORTENTRY
    /// </summary>
    public class ReportBatchEntry
    {
        //public int ReportBatchId { get; set; }
        //public int ReportBatchEntryID { get; set; }
        ///public Report Report { get; set; }

        [Trace]
        public void CreateBatchEntry()
        {
            //var sql = "pkg_ems_batch_reporting.create_batch_entry";
            //var outputParams = new { ReportBatchId, Report.ReportCode, Report.ProcessingOrder, Report.IsCsv ? "Y" : "N", Report.IsPdf ? "Y" : "N", Report.IsSummary ? "Y" : "N", Report.PdfFilename, Report.CSVFileName, ReportBatchEntryID };
            //ReportBatchEntryID = outputParams("OUTREPORTBATCHENTRYID");
        }
    }
}
