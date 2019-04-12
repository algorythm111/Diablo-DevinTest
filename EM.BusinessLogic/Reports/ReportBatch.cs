using System.Collections.Generic;
using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Reports
{
    /// <summary>
    /// DEPRECATED FOR BATCHREPORT
    /// </summary>
    public class ReportBatch
    {
        //public int ReportBatchId { get; set; }
        //public int CompanyId { get; set; }
        //public string BatchName { get; set; }
        //public string DestinationFolder { get; set; }
        //public bool RunBatchOnce { get; set; }
        //public bool AppendJobNBR { get; set; }
        //public bool PrefixClientCompanyId { get; set; }
        //public bool IncludeFiscalPeriodFlag { get; set; }
        //public bool IncludeDateFlag { get; set; }
        //public RoleEnum Role { get; set; }
        //public int UserId { get; set; }
        public List<ReportBatchEntry> ReportBatchEntries { get; set; }
    }
}
