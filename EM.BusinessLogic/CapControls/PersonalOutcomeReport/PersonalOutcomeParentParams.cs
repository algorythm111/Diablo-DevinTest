using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.BusinessLogic.CapControls.Enum;
using System.Xml.Serialization;


namespace EM.BusinessLogic.CapControls
{
    [Serializable]
    public class PersonalOutcomeParentParams : ICapReportParams
    {
        private int? _clientId;
        [XmlIgnore]
        public int? ClientID
        {
            get
            {
                if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC && SelectedClientId.HasValue)
                    return SelectedClientId;
                else
                    return _clientId;
            }
            set { _clientId = value; }
        }
        [XmlIgnore] public int ReportID { get; set; }
        [XmlIgnore] public ClientInformation ClientInfo { get; set; }
        [XmlIgnore] public string ReportName { get; set; }
        [XmlIgnore] public bool InvalidCarveout { get; set; }
        [XmlIgnore] public bool InvalidCloseDate { get; set; }
        public bool? IsWidget { get; set; }
        public String ReportTitle { get; set; }
        public int? ScenarioID { get; set; }
        public int? AffiliateID { get; set; }
        public List<int> AffiliateList { get; set; }
        public bool? ShowAll { get; set; }
        public bool? ShowControl { get; set; }
        public bool? ShowIndividual { get; set; }
        public bool? ShowControlDetail { get; set; }
        [XmlIgnore]
        public bool? IsCollapsed { get; set; }
        [XmlIgnore]
        public Guid? UserID { get; set; }
        [XmlIgnore]
        public int CapTableVersionID { get; set; }
        public ReportModes? ReportMode { get; set; }
        public int? SelectedClientId { get; set; }
        public Guid? SelectedClientGuid { get; set; }

        public PersonalOutcomeParentParams()
        {
            InvalidCarveout = false;
            AffiliateList = new List<int>();
        }
        public void LoadParams()
        {
            InvalidCarveout = false;

            // Load client information
            ClientInfo = new ClientInformation((int)ClientID);

            if ((ReportTitle == "") || (ReportTitle == null))
                ReportTitle = "Personal Outcome";

            if (ShowAll == null)
                ShowAll = true;
            if (ShowControl == null)
                ShowControl = false;
            if (ShowIndividual == null)
                ShowIndividual = true;
            if (ShowControlDetail == null)
                ShowControlDetail = true;

            if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC)
                ReportHelper.ValidateVCCompany((ICapReportParams)this, CapControlsState.ClientId, CapControlsState.CurrentUser.UserGUID);
        }
        public int SaveParams(bool asNew)
        {
            string xml = SerializerHelper.SerializeAnObject(this);

            DataAccess dt = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();

            paramList.Clear();
            paramList.Add("@nReportID", ReportID);
            paramList.Add("@bSaveNew", asNew);
            paramList.Add("@sXml", xml);

            ReportID = dt.ExecuteQuery("spEditReportParams", paramList, true);

            return ReportID;
        }
        #region ICapReportParams Members

        int? ICapReportParams.ClientID
        {
            set { ClientID = value; }
            get { return ClientID; }
        }

        int ICapReportParams.ReportID
        {
            set { ReportID = value; }
            get { return ReportID; }
        }

        string ICapReportParams.ReportName
        {
            get { return ReportName; }
            set { ReportName = value; }
        }

        void ICapReportParams.LoadParams()
        {
            LoadParams();
        }

        public bool CheckValidation()
        {
            if (AffiliateID == null && AffiliateList.Count == 0)
                return false;

            if (ScenarioID != null)
            {
                InvalidCarveout = false;
                InvalidCloseDate = false;
                OutcomeScenarioForReports os = new OutcomeScenarioForReports((int)ClientID, ScenarioID, false);

                foreach (OutcomeScenarioCarveOut oco in os.CarveOuts)
                {
                    if ((oco.PercentCustom != null) && (oco.CustomAmount == null))
                    {
                        InvalidCarveout = true;
                        return false;
                    }
                }

                //if (os.CloseDate < Convert.ToDateTime (DateTime.Now.ToShortDateString()))
                //{
                //    InvalidCloseDate = true;
                //    return false;
                //}

                if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal)
                    return true;
                else
                {
                    ReportHelper.ValidateVCCompany((ICapReportParams)this, _clientId.Value, UserID.Value);
                    return SelectedClientId.HasValue;
                }
            }

            return false;
        }
        public int Height
        {
            get { return (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal ? 470 : 520); }
        }

        public int Width
        {
            get { return 440; }
        }

        #endregion

        #region ICapReportParams Members


        Guid? ICapReportParams.AffiliateGUID
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        #endregion
        bool? ICapReportParams.IsWidget
        {
            get { return IsWidget; }
            set { IsWidget = value; }
        }
        Guid? ICapReportParams.UserID
        {
            get { return UserID; }
            set { UserID = value; }
        }
        int ICapReportParams.WidgetID { get { throw new NotImplementedException(); } set { throw new NotImplementedException(); } }
    }
}
