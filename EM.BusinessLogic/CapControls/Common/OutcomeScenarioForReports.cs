using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;

namespace EM.BusinessLogic.CapControls.Common
{

    public class OutcomeScenarioForReports
	{
		public int? ScenarioID { get; set; }
		[JsonIgnore]
		public Guid? ScenarioGUID { get; set; }
		[JsonProperty(PropertyName = "ScenarioName")]
		public string Description { get; set; }
		[JsonProperty(PropertyName = "ExitDate")]
		public DateTime CloseDate { get; set; }
		public decimal EnterpriseValue { get; set; }
		[JsonIgnore]
		public Guid CreatedBy { get; set; }
		[JsonIgnore]
		public decimal CarveOutTotal { get; set; }
		[JsonIgnore]
		public List<OutcomeScenarioCarveOut> CarveOuts { get; set; }
		[JsonIgnore]
		public Dictionary<string, ProposedSeries> ProposedSeriesList { get; set; } 
		[JsonIgnore]
		public decimal? PoAuthorizedShares { get; set; }
		[JsonIgnore]
		public bool OverrideTotalAuthorizedShares { get; set; }
		[JsonIgnore]
		public string CreatedByUserName { get; set; }
		[JsonIgnore]
		public bool CreatedByInternalAdmin { get; set; }
		[JsonIgnore]
		public bool AllCOStatic { get; set; }
		[JsonIgnore]
		public int? UserGroupID { get; set; }
		[JsonIgnore]
		public bool IsPrivate { get { return UserGroupID == null; } }
		[JsonIgnore]
		public bool IsCarveoutInvalid { get; set; }
		[JsonIgnore]
		public bool IsInvalidScenario { get; set; }
		public bool HasProposed { get; set; }
		public bool HasOverrides { get; set; }

		// Local variables
		[JsonIgnore]
		public int ClientID { get; set; }
		[JsonIgnore]
		public AllClientData ClientData { get; set; }
		public OutcomeScenarioForReports()
		{
			IsInvalidScenario = false;
		}
		public OutcomeScenarioForReports(int curClientID, int? curScenarioID, bool WizardMode, AllClientData clientData = null)
		{
			IsInvalidScenario = false;
			ClientID = curClientID;
			ScenarioID = curScenarioID;
			ClientData = SetClientData(curClientID, clientData);
			Initialize(WizardMode);
		}

		[Trace]
		private AllClientData SetClientData(int clientId, AllClientData clientData)
		{			
			char piuFilterValue = clientData.includePIUFilterValue;
			if (clientData.ScenarioId == null && clientData.exitDateForReport == DateTime.MinValue)
				clientData = new AllClientData(clientId, clientData.capControlsRepository);
			clientData.includePIUFilterValue = piuFilterValue;
			clientData.PullData(this.GetType());
			return clientData;
		}

		// For shared constructor code
		[Trace]
		private void Initialize(bool WizardMode)
		{
			CarveOuts = new List<OutcomeScenarioCarveOut>();
			ProposedSeriesList = new Dictionary<string, ProposedSeries>();
			if (ScenarioID != null || ScenarioGUID != null)
				LoadScenario();
			LoadCarveOut(WizardMode);
			LoadProposedSeries();			
		}

		[Transaction]
		public decimal GetCarveoutTotalAmount()
		{
			decimal val = 0;
			foreach (OutcomeScenarioCarveOut co in CarveOuts)
			{
				val += co.TotalAdjustment;
			}

			return val;
		}		

		[Transaction]
		public void LoadScenario()
		{
			var cos = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, 0)
				.spGetClientOutcomeScenario(ScenarioID, ScenarioGUID);
			if (cos != null)
			{
				Description = cos.ScenarioDescription ?? "";
				EnterpriseValue = cos.EnterpriseValue;
				CloseDate = cos.CloseDate;				
				IsCarveoutInvalid = cos.InvalidCarveOuts;
				ScenarioID = cos.ScenarioID;
			}
			else
			{
				IsInvalidScenario = true;
			}
		}

		[Transaction]
		public void LoadCarveOut(bool wizardMode)
		{
			bool isRefresh = (CarveOuts.Count > 0);
			AllCOStatic = true;
			var cosco = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, 0)
				.spGetClientOutcomeScenarioCarveOut(wizardMode, ScenarioID);

			OutcomeScenarioCarveOut os;

			cosco.ForEach(co =>
			{
				OutcomeScenarioCarveOut codb = new OutcomeScenarioCarveOut(ClientID, ScenarioID,
																		  co.CarveOutID,
																		  co.Amount,
																		  co.DescCustom ?? "",
																		  co.SecDesc ?? "",
																		  co.PercentCustom,
																		  co.FixedAmount,
																		  co.PercentEV,
																		  co.IsProposed, co.IsExisting, co.IsOverride,
																		  co.SecuritySeriesID, (CarveoutType)co.COType,
																		  (CarveoutVariesType)co.VariesType,
																		  ClientData);
				if ((codb.COType == CarveoutType.PercentEVDE && codb.COVType != CarveoutVariesType.EnterpriseValue)
				  || (codb.COType == CarveoutType.PercentEVDEAcross && codb.COVType != CarveoutVariesType.EnterpriseValue))
				{
					if (AllCOStatic)
						AllCOStatic = false;
				}

				// Add
				if (!isRefresh)
				{
					os = codb;
					CarveOuts.Add(codb);
				}
				// Update with any changes saved to the database
				else
				{
					OutcomeScenarioCarveOut updateCO = GetCarveOutBySecuritySeriesID(codb.SecuritySeriesID);

					updateCO.SeriesName = codb.SeriesName;
					updateCO.CustomAmount = codb.CustomAmount;
					updateCO.Description = codb.Description;
					updateCO.PercentCustom = codb.PercentCustom;
					updateCO.PercentCustomDisplay = codb.PercentCustomDisplay;
					updateCO.FixedAmount = codb.FixedAmount;
					updateCO.PercentEV = codb.PercentEV;
					updateCO.CODesc = codb.CODesc;
					updateCO.TotalAdjustment = codb.TotalAdjustment;
					updateCO.AllocationAmount = codb.AllocationAmount;
					os = updateCO;
				}
			});
		}

		[Transaction]
		public OutcomeScenarioCarveOut GetCarveOutBySecuritySeriesID(string securitySeriesID)
		{
			OutcomeScenarioCarveOut ret = null;

			foreach (OutcomeScenarioCarveOut co in CarveOuts)
			{
				if (co.SecuritySeriesID == securitySeriesID)
				{
					ret = co;
					break;
				}
			}

			return ret;
		}       

        [Transaction]
        public void LoadProposedSeries()
        {
            // If we have items in the grid, we just want to "refresh"
            // their attributes (e.g., name). If we don't have items,
            // we want to populate the grid.
            bool isRefresh = (ProposedSeriesList.Count > 0) ? true : false;

            List<ProposedSeries> seriesFromDB = new List<ProposedSeries>();

            // Get the list of proposed series.
            if (ScenarioID != null)
            {
                //var oss = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, CapTableVersion.DefaultVersion)
                //	.spGetOutcomeScenarioSeries(ScenarioID.Value);
                var oss = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, 0)
                    .spGetOutcomeScenarioSeries(ScenarioID.Value);

                oss.ForEach(item =>
                {
                    ProposedSeries ps = new ProposedSeries(
                        item.Name ?? "",
                        item.SecurityIssueTypeName ?? "",
                        item.SecuritySeriesID,
                        item.SecurityIssueTypeID,
                        item.IsExisting,
                        item.SecuritySeriesGUID);
                    seriesFromDB.Add(ps);
                });
            }
            else
            {
                DataAccess da = new DataAccess();
                DataTable dt;
                Dictionary<string, object> paramList = new Dictionary<string, object>();
                paramList.Add("@nClientID", ClientID);
                dt = da.ReturnRecordset("spGetProposedSeries", paramList);

                foreach (DataRow row in dt.Rows)
                {
                    ProposedSeries ps = new ProposedSeries(row["name"].ToString(), row["securityIssueTypeName"].ToString(), row["securitySeriesID"].ToString(), (SecurityIssueTypes)System.Enum.Parse(typeof(SecurityIssueTypes), row["securityIssueTypeID"].ToString()), Convert.ToBoolean(row["isExisting"]), new Guid(row["securitySeriesGUID"].ToString()));
                    seriesFromDB.Add(ps);
                }
            }

            // Using the records from the database...
            foreach (ProposedSeries ps in seriesFromDB)
            {
                // Add the record to the grid if this is not a refresh
                // [AND] we're modifying an existing outcome scenario
                if (!isRefresh && ScenarioID != null)
                {
                    ProposedSeriesList.Add(ps.SecuritySeriesID, ps);
                }
                else if (isRefresh && ProposedSeriesList.ContainsKey(ps.SecuritySeriesID))
                {
                    ProposedSeriesList[ps.SecuritySeriesID].SeriesName = ps.SeriesName;
                }
            }
        }
		
        [Transaction]
        public List<ProposedSeries> GetProposedSeriesDisplayList()
        {
            List<ProposedSeries> displayList = new List<ProposedSeries>();

            foreach (ProposedSeries ps in ProposedSeriesList.Values)
            {
                if (!ps.MarkedRemoved && !ps.IsExisting)
                {
                    displayList.Add(ps);
                }
            }

            return displayList;
        }        
    }	
}
