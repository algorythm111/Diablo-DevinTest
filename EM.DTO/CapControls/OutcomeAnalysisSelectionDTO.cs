using System;

namespace EM.DTO.CapControls
{
    public class OutcomeAnalysisSelectionDTO
    {
        public int ClientID { get; set; }
        public int ScenarioID { get; set; }
        public Guid ScenarioGUID { get; set; }
        public string ScenarioDescription { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateCreatedDisplay { get; set; }
        public DateTime DateLastModified { get; set; }
        public DateTime DateLastModifiedDisplayed { get; set; }
        public int AtachementGroupID { get; set; }
        public int TotalAtt { get; set; }
        public string CreatedBy{ get; set; }
        public string LastModifiedBy { get; set; }
        public string GroupHeader { get; set; }
        public bool InvalidCloseDate { get; set; }
        public bool InvalidCarveOuts { get; set; }
        public bool UsedByReports { get; set; }
        public decimal EnterpriseValue { get; set; }
        public DateTime CloseDate { get; set; }
        public DateTime CloseDateDisplay { get; set; }
        public string HasProp { get; set; }
        public string HasOvr { get; set; }
        public bool isPrivate { get; set; }
    }
}
