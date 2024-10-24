using System;
using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class FilterConfigurationDTO
    {
        public string Type { get; set; }
        public object Filter { get; set; }
        public object SiteID { get; set; }
        public string Format { get; set; }
        public string HeaderFooter { get; set; }
        public string Schedule { get; set; }
        public string HolidayProcessing { get; set; }
        public int? ConnectorCompanyFileId { get; set; }
        public string FileName { get; set; }
        public string FileTypeName { get; set; }
        public string FileTypeDiplayName { get; set; }
        public string ScheduleType { get; set; }
        public string ScheduleDay { get; set; }
        public string UseDateRangeLookback { get; set; }
        public string FileID { get; set; }
        public string StartDateTime { get; set; }
        public string LookBackDateTime { get; set; }
        public string FileStartRange { get; set; }
        public string FileEndRange { get; set; }
        public List<FilterConfigurationDTO> Filters { get; set; }
        public List<string> AllowedSiteIds { get; set; }
        public FilterConfigurationDTO DefaultFilter { get; set; }
        public FilterConfigurationDTO DefaultConfiguration { get; set; }
    }
}
