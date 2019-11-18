using EM.DTO.Equityholders;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    public class ReportResultDTO
    {
        public bool Successful => Errors.Count == 0;
        public IList<string> Errors { get; set; }
        public IList<string> Warnings { get; set; }
        public IList<string> Messages { get; set; }
        public int RecordsChanged { get; set; }
        public List<int> CreatedIds { get; set; }

        public string StringData { get; set; }
        public string ReportData { get; set; }
        public DataSet DataSetFromJSON { get; set; }
        public ReportDTO Report { get; set; }
        public List<ReportParameterDTO> ReportParameters { get; set; }
        public List<ReportColumnInformationDTO> ColumnInformation { get; set; }
        public EquityholderStatementHeaderDTO HeaderInfo { get; set; }
        public InteractiveDataDTO InteractiveData { get; set; }
        public FormReportDTO FormReport { get; set; }
    
        /// <summary>
        /// Is used for the Report Header
        /// </summary>
        public string SelectedParameters { get; set; }

        //below property added by Shravan to grab time to check performance
        public System.DateTime StartTime { get; set; }
        public System.DateTime EndTime { get; set; }
    }


}
