using System;
//TODO: This class might not be needed.  To revisit at the end of CapControls project
namespace EM.BusinessLogic.CapControls
{
    public class OutcomeAnalysisSelection
    {
        public int ClientID { get; set; }
        public int ScenarioID { get; set; }
        public Guid ScenarioGUID { get; set; }
        public string ScenarioDescription { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateCreatedDisplay { get; set; }
        public DateTime DateLastModified { get; set; }
        public DateTime DateLastModifiedDisplayed { get; set; }
        public int? AtachementGroupID { get; set; }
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
        public bool IsPrivate { get; set; }

        public OutcomeAnalysisSelection(int clientID, int scenarioID, Guid scenarioGUID, string scenarioDescription, DateTime dateCreated, DateTime dateCreatedDisplay, DateTime dateLastModified,
                                        DateTime dateLastModifiedDisplayed, int atachementGroupID, int totalAtt, string createdBy, string lastModifiedBy, string groupHeader, bool invalidCloseDate,
                                        bool invalidCarveOuts, bool usedByReports, decimal enterpriseValue, DateTime closeDate, DateTime closeDateDisplay, string hasProp, string hasOvr, bool isPrivate)
        {
            ClientID = clientID;
            ScenarioID = scenarioID;
            ScenarioGUID = scenarioGUID;
            ScenarioDescription = scenarioDescription;
            DateCreated = dateCreated;
            DateCreatedDisplay = dateCreatedDisplay;
            DateLastModified = dateLastModified;
            DateLastModifiedDisplayed = dateLastModifiedDisplayed;
            AtachementGroupID = atachementGroupID;
            TotalAtt = totalAtt;
            CreatedBy = createdBy;
            LastModifiedBy = lastModifiedBy;
            GroupHeader = groupHeader;
            InvalidCloseDate = invalidCloseDate;
            InvalidCarveOuts = invalidCarveOuts;
            UsedByReports = usedByReports;
            EnterpriseValue = enterpriseValue;
            CloseDate = closeDate;
            CloseDateDisplay = closeDateDisplay;
            HasProp = hasProp;
            HasOvr = hasOvr;
            IsPrivate = isPrivate;
        }
    }
}
