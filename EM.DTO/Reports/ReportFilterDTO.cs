using System;
using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ReportFilterDTO
    {
        public int Id { get; set; }
        public string FilterType { get; set; } // enum
        public string FilterCode { get; set; }
        public string FilterName { get; set; }
        public int SortOrder { get; set; }
        public bool IsRange { get; set; }
        public string GridHeader { get; set; }
        public List<ReportFilterItemDTO> ReportFilterItems { get; set; }
        public List<DateTime> DateSpan { get; set; }

        public ReportFilterDTO()
        {
            ReportFilterItems = new List<ReportFilterItemDTO>();
            DateSpan = new List<DateTime>();
        }
    }
}
