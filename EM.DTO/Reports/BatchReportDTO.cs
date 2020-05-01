using EM.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class BatchReportDTO
    {
        public int Id { get; set; }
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
        public FtpProfileDTO FtpProfile { get; set; }
        public BatchReportScheduleDTO Schedule { get; set; }

        public List<BatchReportEntryDTO> Reports { get; set; }

        public BatchReportDTO()
        {
            Reports = new List<BatchReportEntryDTO>();
            FtpProfile = new FtpProfileDTO();
            Schedule = new BatchReportScheduleDTO();
        }
    }
}
