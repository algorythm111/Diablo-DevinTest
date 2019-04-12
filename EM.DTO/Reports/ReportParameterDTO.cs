using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class ReportParameterDTO
    {
        public string ParamCode { get; set; }
        public int? ParamId { get; set; }
        public string ParamValue { get; set; }
        public DateTime? ParamFromDate { get; set; }
        public DateTime? ParamToDate { get; set; }
        public decimal? ParamNumeric { get; set; }
        public string ParamName { get; set; }
    }
}
