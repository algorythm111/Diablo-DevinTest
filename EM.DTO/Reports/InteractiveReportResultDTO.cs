using EM.DTO.Equityholders;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    
    //Added by Shravan 7-Oct-2018
    //To pass json data to the web page for rendering interactive report
    public class InteractiveReportResultDTO
    {
        public bool Successful => Errors.Count == 0;
        public IList<string> Errors { get; set; }
        public IList<string> Warnings { get; set; }
        public IList<string> Messages { get; set; }
        public string StringData { get; set; }
        public string ReportData { get; set; }
        public InteractiveReportDTO Report { get; set; }
        public List<ReportColumnInformationDTO> ColumnInformation { get; set; }
        public InteractiveReportResultDTO()
        {
            Errors =  new List<string>();
            Warnings = new List<string>();
            Messages = new List<string>();
        }
    }

}
