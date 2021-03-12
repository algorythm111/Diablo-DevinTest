using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
	[Serializable]
	public class MultiScenarioData
	{
		public int ScenarioID { get; set; }
		public Guid ScenarioGUID { get; set; }
		public List<string> SeriesList { get; set; }
		public List<Guid> OtherList { get; set; }
		public int SeriesCnt
		{
			get { return SeriesList.Count + OtherList.Count; }
		}
		public MultiScenarioData()
		{
		}
	}

	[Serializable]
	public class MultiOutcomeOverEVParams : ICapReportParams
	{
		private int? _clientId;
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

		[XmlIgnore]
		public int ReportID { get; set; }
		[XmlIgnore]
		public ClientInformation ClientInfo { get; set; }
		[XmlIgnore]
		public string ReportName { get; set; }
		[XmlIgnore]
		public bool InvalidCloseDate { get; set; }
		public bool? IsWidget { get; set; }
		[XmlIgnore]
		public bool? IsCollapsed { get; set; }
		public String ReportTitle { get; set; }
		public List<MultiScenarioData> ScenarioList { get; set; }
		public decimal? StartEV { get; set; }
		public decimal? EndEV { get; set; }
		public decimal? EVIncrement { get; set; }
		public DateTime? CloseDate { get; set; }
		public bool? IncludeCB { get; set; }
		[XmlIgnore]
		public Guid? UserID { get; set; }
		[XmlIgnore]
		public int WidgetId { get; set; }
		[XmlIgnore]
		public int CapTableVersionID { get; set; }
		public ReportModes? ReportMode { get; set; }
		public int? SelectedClientId { get; set; }
		public Guid? SelectedClientGuid { get; set; }

		public MultiOutcomeOverEVParams()
		{
			InvalidCloseDate = false;
			ScenarioList = new List<MultiScenarioData>();
		}
		public void LoadParams()
		{
			// Load client information
			if (ClientID != null)
				ClientInfo = new ClientInformation((int)ClientID);

			if ((ReportTitle == "") || (ReportTitle == null))
				ReportTitle = "Security Comparison";

			if (IncludeCB == null)
				IncludeCB = true;

			if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC)
				ReportHelper.ValidateVCCompany((ICapReportParams)this, CapControlsState.ClientId, CapControlsState.CurrentUser.UserGUID);

			// Remove empty guids
			List<MultiScenarioData> del = new List<MultiScenarioData>();

			if (ScenarioList != null)
			{
				foreach (MultiScenarioData msd in ScenarioList)
				{
					if (msd.ScenarioID < 1)
						del.Add(msd);
				}

				foreach (MultiScenarioData msd in del)
				{
					ScenarioList.Remove(msd);
				}
			}
		}
		private void HandleWidgetLoad()
		{
			if (!CheckValidation())
			{
				EndEV = 50000000;
				StartEV = 0;
				EVIncrement = ((decimal)EndEV - (decimal)StartEV) * ((decimal).01);

				MultiOutcomeOverEVData data = new MultiOutcomeOverEVData();
				DataTable dt = data.GetScenarios(this, (Guid)UserID);

				if (dt.Rows.Count > 0)
				{
					// Choose the first scenario

					OutcomeScenarioForReports os = new OutcomeScenarioForReports((int)ClientID,null/* new Guid(dt.Rows[0]["ScenarioGUID"].ToString())*/, false);
					MultiScenarioData msd = new MultiScenarioData();
					msd.ScenarioID = (int)os.ScenarioID;
					//msd.ScenarioGUID = os.ScenarioGUID.Value;

					// Load the series list
					dt = data.GetSeries((int)this.ClientID, msd.ScenarioGUID);

					// Add the series
					if (dt.Rows.Count > 0)
					{
						ScenarioList = new List<MultiScenarioData>();

						bool fnd = false;

						msd.SeriesList = new List<string>();
						foreach (DataRow row in dt.Rows)
						{
							SecurityIssueTypes sit = (SecurityIssueTypes)Convert.ToByte(row["securityIssueTypeID"]);

							if (sit == SecurityIssueTypes.Common || sit == SecurityIssueTypes.CommonUnits || sit == SecurityIssueTypes.PreferredStock || sit == SecurityIssueTypes.RestrictedStock)
							{
								fnd = true;
								msd.SeriesList.Add(row["securitySeriesID"].ToString());
							}
						}

						if (fnd)
							ScenarioList.Add(msd);
					}
				}
			}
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
			set
			{
				ClientID = value; ClientInfo = new ClientInformation((int)ClientID);
				if (IsWidget != null)
				{
					if ((bool)IsWidget)
					{
						ScenarioList.Clear();
						if (!CheckValidation())
						{
							HandleWidgetLoad();
						}
					}
				}
			}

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
			return CheckValidation(null);
		}
		public bool CheckValidation(AllClientData clientData = null)
		{
			InvalidCloseDate = false;

			if ((ScenarioList.Count < 1) ||
				(StartEV == null) ||
				(EndEV == null) ||
				(EVIncrement == null))
				return false;

			if (ScenarioList.Count > 0)
			{
				InvalidCloseDate = false;

				foreach (MultiScenarioData ms in ScenarioList)
				{
					OutcomeScenarioForReports os = null;

					if (ms.ScenarioID >= 0)
					{
						if (ms.ScenarioID == 0)
						{
							// Use the GUID
							//os = new OutcomeScenarioForReports((int)ClientID, ms.ScenarioGUID, false, clientData);
						}
						else
						{
							os = new OutcomeScenarioForReports((int)ClientID, ms.ScenarioID, false, clientData);
						}

						if (os.IsInvalidScenario)
							return false;
					}
				}
				if (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC)
				{
					ReportHelper.ValidateVCCompany((ICapReportParams)this, _clientId.Value, UserID.Value);
					return SelectedClientId.HasValue;
				}
				return true;
			}

			return true;
		}
		public int Height
		{
			get { return (ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.Normal ? 519 : 569); }
		}

		public int Width
		{
			get { return 700; }
		}

		#endregion


		#region ICapReportParams Members


		#endregion

		#region ICapReportParams Members


		Guid? ICapReportParams.AffiliateGUID
		{
			get
			{
				return null;
			}
			set
			{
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

		int ICapReportParams.WidgetID { get { return WidgetId; } set { WidgetId = value; } }
	}
}
