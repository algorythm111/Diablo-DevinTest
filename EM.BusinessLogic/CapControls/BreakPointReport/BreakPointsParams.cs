using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Interfaces;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls
{
    [Serializable]
    public class BreakPointsParams: ICapReportParams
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
        public String ReportTitle { get; set; }
		[XmlIgnore]
		public int CapTableVersionID { get; set; }
		public bool? IsWidget { get; set; }
		public DateTime? ExitDate { get; set; }
        [XmlIgnore]
        public bool? IsCollapsed { get; set; }
        [XmlIgnore]
        public Guid? UserID { get; set; }
		//public VW3Filter DetailFilter { get; set; }
		//public VW3Sort DetailSort { get; set; }

		public ReportModes? ReportMode { get; set; }
		public int? SelectedClientId { get; set; }
		public Guid? SelectedClientGuid { get; set; }

        public BreakPointsParams ()
        {
        }

        [Transaction]
        public void LoadParams()
        {
            // Load client information
            ClientInfo = new ClientInformation((int)ClientID);

            if ((ReportTitle == "") || (ReportTitle == null))
                ReportTitle = "Breakpoint Analyzer";

			if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC)
				ReportHelper.ValidateVCCompany((ICapReportParams)this, CapControlsState.ClientId, CapControlsState.CurrentUser.UserGUID);
        }

        [Transaction]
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

        [Trace]
        void ICapReportParams.LoadParams()
        {
            LoadParams();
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

        [Transaction]
        public bool CheckValidation()
        {
			if (ExitDate == null)
				return false;

			if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal)
				return true;
			else
			{
				ReportHelper.ValidateVCCompany((ICapReportParams)this, _clientId.Value, UserID.Value);
				return SelectedClientId.HasValue;
			}
        }

        #endregion

        #region ICapReportParams Members


        public int Height
        {
			get { return (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal ? 320 : 370); }
        }

        public int Width
        {
            get { return 420; }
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
