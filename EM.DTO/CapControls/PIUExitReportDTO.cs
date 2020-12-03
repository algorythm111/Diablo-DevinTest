using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class PIUExitReportDTO
    {
        public List<string> ColumnHeaders = new List<string>();
        public List<PIUExitDataRowDTO> ReportData = new List<PIUExitDataRowDTO>();
        public Dictionary<string, double> ColumnTotals = new Dictionary<string, double>();
    }
}
