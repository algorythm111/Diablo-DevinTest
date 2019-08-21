using EM.DTO.Equityholders;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    
    //Added by Shravan 16-Oct-2018
    //To generate computed column as an output
    public class ComputedColumnResultDTO
    {
        public string ReportData { get; set; }
        public ReportColumnInformationDTO ColumnInformation { get; set; }
        public bool HasError { get; set; }
        public string Error { get; set; }
    }

}
