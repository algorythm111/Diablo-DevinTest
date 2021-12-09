using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class BatchReportTypesDTO
    {
        public bool CreateCSV { get; set; }
        public bool CreateCCSV { get; set; }
        public bool CreatePDF { get; set; }
        public bool CreateXLSX { get; set; }
        public bool CreateXXLSX { get; set; }
        public bool CreateHTML { get; set; }
        public bool CreateTSV { get; set; }
    }
}
