using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    [Serializable]
    public class OutcomeOverEVParams : ICapReportParams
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
        [XmlIgnore] public bool InvalidCloseDate { get; set; }
        [XmlIgnore]
        public int CapTableVersionID { get; set; }
        public bool? IsWidget { get; set; }
        public String ReportTitle { get; set; }
        public int? ScenarioID { get; set; }
        public decimal? StartEV { get; set; }
        public decimal? EndEV { get; set; }
        public decimal? EVIncrement { get; set; }
        public DateTime? CloseDate { get; set; }
        [XmlIgnore] public bool? IncludeCB { get; set; }
        [XmlIgnore]
        public Guid? UserID { get; set; }
        [XmlIgnore]
        public bool? IsCollapsed { get; set; }

        public ReportModes? ReportMode { get; set; }
        public int? SelectedClientId { get; set; }
        public Guid? SelectedClientGuid { get; set; }

        public OutcomeOverEVParams()
        {
            InvalidCloseDate = false;
        }

        public void LoadParams()
        {
            // Load client information
            ClientInfo = new ClientInformation((int)ClientID);

            if ((ReportTitle == "") || (ReportTitle == null))
                ReportTitle = "Outcome Analysis Ranges";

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
            if ((ScenarioID == null) ||
                (StartEV == null) ||
                (EndEV == null) ||
                (EVIncrement == null))
                return false;

            if (ScenarioID != null)
            {
                InvalidCloseDate = false;
                //OutcomeScenario os = new OutcomeScenario((int)ClientID, ScenarioID, false);

                //if (os.CloseDate < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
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

            return true;
        }
        public int Height
        {
            get { return (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal ? 330 : 380); }
        }

        public int Width
        {
            get { return 470; }
        }

        #endregion


        #region ICapReportParams Members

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
