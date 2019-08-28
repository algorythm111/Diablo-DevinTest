using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    //Added by Shravan 05-Dec-18 for pooling report 
    public class ReportPoolingtFilterDTO
    {
        public int BatchId { get; set; }
        public string ReportCode { get; set; }
        public string ReportType { get; set; }
    }

}
