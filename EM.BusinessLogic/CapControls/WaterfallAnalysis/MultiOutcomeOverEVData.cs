using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.DataProcedures;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
	public class MultiOutcomeOverEVData
	{
		public List<OutcomeOverEVData> Results { get; set; }
		public bool CacheAnalyticsProc { get; set; }

		public MultiOutcomeOverEVData() { }
		public MultiOutcomeOverEVData(MultiOutcomeOverEVParams prms, bool calcPersonalOutcome = false, bool showControl = false, bool cacheAnalyticsProc = false, decimal[] enterpriseValues = null, AllClientData clientData = null)
		{
			// Build Required data tables
			CacheAnalyticsProc = cacheAnalyticsProc;

			if (clientData == null)
				clientData = new AllClientData(prms.ClientID.Value, 0/* CapTableVersion.DefaultVersion*/);
			clientData.PullData(this.GetType());

			if (prms.CheckValidation(clientData))
				GetData(prms, calcPersonalOutcome, showControl, enterpriseValues, clientData);
		}
		private void GetData(MultiOutcomeOverEVParams prms, bool calcPersonalOutcome, bool showControl, decimal[] enterpriseValues, AllClientData clientData = null)
		{
			Results = new List<OutcomeOverEVData>();
			ManualResetEvent[] events = new ManualResetEvent[prms.ScenarioList.Count];

			SiteExceptionDetail exceptionDetail = new Common.SiteExceptionDetail(HttpContext.Current);
			for (int i = 0; i < prms.ScenarioList.Count; i++)
			{
				OutcomeOverEVParams popPrms = new OutcomeOverEVParams();
				popPrms.ClientID = prms.ClientID;
				popPrms.StartEV = prms.StartEV;
				popPrms.EndEV = prms.EndEV;
				popPrms.CloseDate = prms.CloseDate;
				popPrms.EVIncrement = prms.EVIncrement;
				popPrms.ScenarioID = prms.ScenarioList[i].ScenarioID;
				popPrms.IncludeCB = prms.IncludeCB;
				popPrms.IsWidget = prms.IsWidget;
				popPrms.ReportMode = prms.ReportMode;
				popPrms.SelectedClientId = prms.SelectedClientId;
				popPrms.SelectedClientGuid = prms.SelectedClientGuid;

				events[i] = new ManualResetEvent(false);
				OutcomeOverEVData pd = new OutcomeOverEVData(events[i], i) { CacheAnalyticsProc = CacheAnalyticsProc };
				pd.MS = prms.ScenarioList[i];
				Results.Add(pd);
				pd.tParams = popPrms;
				pd.ScenarioName = "Scenario " + (i + 1).ToString();
				pd.ExceptionDetail = exceptionDetail;
				pd.ThreadRunner(calcPersonalOutcome, showControl, enterpriseValues, clientData);
			}
		}
		public DataTable GetScenarios(MultiOutcomeOverEVParams prms, Guid userID)
		{
			DataAccess da = new DataAccess();

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", prms.ClientID);
			paramList.Add("@gUserID", userID);
			return da.ReturnRecordset("spGetClientOutcomeScenarios", paramList);
		}
		public DataTable GetSeries(int clientID, Guid scenID)
		{
			return PreferredSeriesMultiEVProcData.ToDataTable(new PreferredSeriesMultiEVProcData(clientID).spGetPreferredSeriesMultiEV(scenID));
		}
	}
}
