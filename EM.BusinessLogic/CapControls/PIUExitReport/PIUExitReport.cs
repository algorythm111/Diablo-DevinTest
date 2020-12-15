using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.BusinessLogic.com.netsuite.webservices;

namespace EM.BusinessLogic.CapControls
{
    public class PIUExitReport
    {
        public List<string> ColumnHeaders = new List<string>();
        public List<PIUExitDataRow> ReportData = new List<PIUExitDataRow>();
        public Dictionary<string,double> ColumnTotals = new Dictionary<string, double>();
    }
}
