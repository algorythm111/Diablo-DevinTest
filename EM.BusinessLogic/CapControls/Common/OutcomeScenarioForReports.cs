using System;
using System.Data;
using System.Collections.Generic;
using Newtonsoft.Json;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Common.Auditing;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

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
		public Dictionary<string, ProposedSeries> ProposedSeriesList { get; set; } // The key is SecuritySeriesID
		//[JsonIgnore]
		//public Dictionary<int, SecuritySeriesOverride> SecuritySeriesOverrideList { get; set; }  // The key is SecuritySeriesID
		//[JsonIgnore]
		//public Dictionary<int, bool> SecuritySeriesOverrideCreatedList { get; set; } // the key is SecuritySeriesID, the value is if we created it (true) or modified it(false). We use the true/false to determine if we should delete the override when the cancel button is pressed.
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
			//SecuritySeriesOverrideList = new Dictionary<int, SecuritySeriesOverride>();
			//SecuritySeriesOverrideCreatedList = new Dictionary<int, bool>();

			if (ScenarioID != null || ScenarioGUID != null)
				LoadScenario();

			LoadCarveOut(WizardMode);
			LoadProposedSeries();
			//Ramya - Commenting this as overrides not supported in EM
			//LoadSecuritySeriesOverrides();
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

		//TODO: Ramya -  Think this method is not needed.  To clean up later
		[Transaction]
		public void SaveScenario(Guid curUserID, bool SaveAsNew)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			bool createScenario = (ScenarioID.GetValueOrDefault(0) == 0);

			paramList.Add("@nClientID", ClientID);

			if (ScenarioID != null)
			{
				paramList.Add("@nScenarioID", ScenarioID);
			}

			if (ScenarioGUID == null)
			{
				ScenarioGUID = Guid.NewGuid();
				paramList.Add("@gScenarioGUID", ScenarioGUID);
			}

			paramList.Add("@sDescription", Description);
			paramList.Add("@dtCloseDate", CloseDate);
			paramList.Add("@nEnterpriseValue", EnterpriseValue);
			paramList.Add("@gModUser", curUserID);
			paramList.Add("@nUserGroupID", UserGroupID);

			if (OverrideTotalAuthorizedShares)
			{
				paramList.Add("@nPOAuthorizedShares", PoAuthorizedShares);
			}

			OutcomeScenarioForReports osOLD = new OutcomeScenarioForReports();
			if (!createScenario)
			{
				osOLD = new OutcomeScenarioForReports(ClientID, ScenarioID, false);
			}

			ScenarioID = dt.ExecuteQuery("spEditClientOutcomeScenario", paramList, true);

			AddAuditHistory(osOLD, createScenario, curUserID, false, false);

			if (createScenario)
			{
				EventLogItem eventItem = new EventLogItem("OUTCOME_SCENARIO_ADD", ClientID, curUserID);
				eventItem.EventDetails.Add("SCENARIO_DESC", Description);
				eventItem.EventDetails.Add("CLOSE_DATE", CloseDate.ToShortDateString());
				eventItem.EventDetails.Add("ENTERPRISE_VALUE", EnterpriseValue.ToString());
				EventLogs.LogEvent(eventItem);
			}

			foreach (ProposedSeries ps in ProposedSeriesList.Values)
			{
				ps.ScenarioID = (int)ScenarioID;
				ps.Save(ClientID);
			}

			// Delete all the overrides
			dt = null;
			paramList = null;
			dt = new DataAccess();
			paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nScenarioID", ScenarioID);

			dt.ExecuteQuery("spDeleteOutcomeScenarioOverride", paramList, false);

			// Save each override
			//foreach (SecuritySeriesOverride sso in SecuritySeriesOverrideList.Values)
			//{
			//	sso.ScenarioID = (int)ScenarioID;
			//	sso.Save(ClientID);
			//}

			// Delete the overrides we created, but didn't use.
			//DeleteUnusedSecuritySeriesOverrides(false, SaveAsNew, CapTableVersion.DefaultVersion);
			//DeleteUnusedSecuritySeriesOverrides(false, SaveAsNew, 0);

			foreach (OutcomeScenarioCarveOut co in CarveOuts)
			{
				co.ScenarioID = (int)ScenarioID;

				// We save the "original" (not proposed or override) carve out, even if it's not visible.
				// We can't lose this record because it's used for validation.
				if (co.PercentCustom != null && (IsCarveOutVisible(co) || ((!co.IsProposed || (co.IsProposed && co.IsExisting)) && !co.IsOverride)))
				{
					co.Save();
				}
				else
				{
					co.Delete();
				}
			}
		}

		[Transaction]
		public void AddAuditHistory(OutcomeScenarioForReports osOLD, bool createScenario, Guid userID, bool deleted, bool execute)
		{
			AuditLog log = new AuditLog(ClientID, userID, AuditLogTypes.ModifyOutcomeScenario, AuditLogParentTypes.OutcomeScenario) { ParentObjectDescription = Description };
			if (deleted)
			{
				log.AuditTypeMnemonic = AuditLogTypes.DeleteOutcomeScenario;
			}
			else if (execute)
			{
				log.AuditTypeMnemonic = AuditLogTypes.ExecuteOutcomeScenario;
			}
			else if (createScenario)
			{
				log.AuditTypeMnemonic = AuditLogTypes.NewOutcomeScenario;
			}
			else
			{
				log.AuditTypeMnemonic = AuditLogTypes.ModifyOutcomeScenario;
			}
			AuditLogDetail detail = null;
			log.ParentObjectId = ScenarioID.HasValue?ScenarioID.ToString():"";

			detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OutcomeScenarioEnterpriseVal };
			detail.SetValues(createScenario ? new decimal?() : osOLD.EnterpriseValue, this.EnterpriseValue);
			log.AuditDetails.Add(detail);

			detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OutcomeScenarioExitDate };
			detail.SetValues(createScenario ? new DateTime?() : osOLD.CloseDate, this.CloseDate);
			log.AuditDetails.Add(detail);

			detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OutcomeScenarioName };
			detail.SetValues(createScenario ? String.Empty : osOLD.Description, this.Description);
			log.AuditDetails.Add(detail);

			AuditLogHelper.AddAuditLog(ClientID, userID, log);
		}
		//public void DeleteUnusedSecuritySeriesOverrides(bool isCancel, bool SaveAsNew, int capTableVersionId)
		//{
		//	// Build a list of override IDs that were used
		//	List<int> usedOverrides = new List<int>();
		//	foreach (SecuritySeriesOverride sso in SecuritySeriesOverrideList.Values)
		//	{
		//		if (sso.OverrideID != null)
		//		{
		//			usedOverrides.Add((int)sso.OverrideID);
		//		}
		//	}

		//	foreach (KeyValuePair<int, bool> p in SecuritySeriesOverrideCreatedList)
		//	{
		//		int overrideID = p.Key;
		//		bool isCreate = p.Value;

		//		// We remove everything we created on cancel,
		//		// We remvoe everything that isn't used when it's not cancel

		//		if ((isCancel && isCreate) || (!SaveAsNew && !isCancel && !usedOverrides.Contains(overrideID)) || (SaveAsNew && isCreate && !usedOverrides.Contains(overrideID)))
		//		{
		//			SecuritySeriesInformation.DeleteSecuritySeries(ClientID, overrideID, capTableVersionId);
		//		}
		//	}
		//}

		[Transaction]
		public void LoadScenario()
		{
			//var cos = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, CapTableVersion.DefaultVersion)
			//	.spGetClientOutcomeScenario(ScenarioID, ScenarioGUID);
			var cos = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, 0)
				.spGetClientOutcomeScenario(ScenarioID, ScenarioGUID);
			if (cos != null)
			{
				Description = cos.ScenarioDescription ?? "";
				EnterpriseValue = cos.EnterpriseValue;
				CloseDate = cos.CloseDate;
				//CreatedBy = cos.CreatedBy;
				//CreatedByUserName = cos.CreatedByUserName ?? "";
				IsCarveoutInvalid = cos.InvalidCarveOuts;
				//CreatedByInternalAdmin = cos.CreatedByInternalAdmin;
				//UserGroupID = cos.UserGroupID;
				//ScenarioGUID = cos.ScenarioGUID;
				ScenarioID = cos.ScenarioID;
				//PoAuthorizedShares = cos.PoAuthorizedShares;
				//OverrideTotalAuthorizedShares = cos.PoAuthorizedShares != null;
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

			//var cosco = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, CapTableVersion.DefaultVersion)
			//	.spGetClientOutcomeScenarioCarveOut(wizardMode, ScenarioID);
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

        //[Transaction]
        //public void CreateCarveOut(int securitySeriesID)
        //{
        //	DataAccess da = new DataAccess();
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@nClientID", ClientID);
        //	paramList.Add("@nSecuritySeriesID", securitySeriesID);

        //	// Load the carveouts from the database
        //	DataTable dt = da.ReturnRecordset("spGetCarveOutData", paramList);
        //	DataRow dr = dt.Rows[0];

        //	OutcomeScenarioCarveOut co = new OutcomeScenarioCarveOut(ClientID,
        //																ScenarioID,
        //																Convert.ToInt32(dr["carveOutID"]),
        //																null,
        //																dr["descCustom"].ToString(),
        //																dr["SecSeriesName"].ToString(),
        //																(dr["percentCustom"] != DBNull.Value) ? Convert.ToDecimal(dr["percentCustom"]) : (decimal?)null,
        //																(dr["fixedAmount"] != DBNull.Value) ? Convert.ToDecimal(dr["fixedAmount"]) : (decimal?)null,
        //																(dr["percentEV"] != DBNull.Value) ? Convert.ToDecimal(dr["percentEV"]) : (decimal?)null,
        //																Convert.ToBoolean(dr["isProposed"]), Convert.ToBoolean(dr["isExisting"]), Convert.ToBoolean(dr["isOverride"]),
        //																Convert.ToInt32(dr["securitySeriesID"]),
        //																															(CarveoutType)Convert.ToByte(dr["COType"]),
        //																(CarveoutVariesType)Convert.ToByte(dr["VariesType"]),
        //																ClientData);

        //	CarveOuts.Add(co);
        //}

        //[Transaction]
        //public void RefreshCarveOut(int securitySeriesID)
        //{
        //	DataAccess da = new DataAccess();
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@nClientID", ClientID);
        //	paramList.Add("@nSecuritySeriesID", securitySeriesID);

        //	// Load the carveouts from the database
        //	DataTable dt = da.ReturnRecordset("spGetCarveOutData", paramList);
        //	DataRow dr = dt.Rows[0];

        //	OutcomeScenarioCarveOut codb = new OutcomeScenarioCarveOut(ClientID,
        //																ScenarioID,
        //																Convert.ToInt32(dr["carveOutID"]),
        //																null,
        //																dr["descCustom"].ToString(),
        //																dr["SecSeriesName"].ToString(),
        //																(dr["percentCustom"] != DBNull.Value) ? Convert.ToDecimal(dr["percentCustom"]) : (decimal?)null,
        //																(dr["fixedAmount"] != DBNull.Value) ? Convert.ToDecimal(dr["fixedAmount"]) : (decimal?)null,
        //																(dr["percentEV"] != DBNull.Value) ? Convert.ToDecimal(dr["percentEV"]) : (decimal?)null,
        //																Convert.ToBoolean(dr["isProposed"]), Convert.ToBoolean(dr["isExisting"]), Convert.ToBoolean(dr["isOverride"]),
        //																Convert.ToInt32(dr["securitySeriesID"]),
        //																															(CarveoutType)Convert.ToByte(dr["COType"]),
        //																(CarveoutVariesType)Convert.ToByte(dr["VariesType"]),
        //																ClientData);


        //	OutcomeScenarioCarveOut co = GetCarveOutBySecuritySeriesID(securitySeriesID);

        //	// Update the actual carve out object
        //	co.SeriesName = codb.SeriesName;
        //	co.CustomAmount = codb.CustomAmount;
        //	co.Description = codb.Description;
        //	co.PercentCustom = codb.PercentCustom;
        //	co.PercentCustomDisplay = codb.PercentCustomDisplay;
        //	co.FixedAmount = codb.FixedAmount;
        //	co.PercentEV = codb.PercentEV;
        //	co.CODesc = codb.CODesc;
        //	co.TotalAdjustment = codb.TotalAdjustment;
        //	co.AllocationAmount = codb.AllocationAmount;
        //}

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

        //[Transaction]
        //public void LoadSecuritySeriesOverrides()
        //{
        //	// If we have items in the grid, we just want to "refresh"
        //	// their attributes (e.g., name). If we don't have items,
        //	// we want to populate the grid.
        //	//bool isRefresh = (SecuritySeriesOverrideList.Count > 0) ? true : false;

        //	List<SecuritySeriesOverride> objectsFromDB = new List<SecuritySeriesOverride>();

        //	//var oso = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, CapTableVersion.DefaultVersion)
        //	//	.spGetOutcomeScenarioOverrides(ScenarioID);
        //	var oso = new CapControls.DataProcedures.WfaProcData(ClientID, ClientData, 0)
        //		.spGetOutcomeScenarioOverrides(ScenarioID);

        //	oso.ForEach(item =>
        //	{
        //		int originalID = item.OrgSecID;
        //		string originalName = item.OrgName ?? "";
        //		string securityIssueTypeName = item.SecurityIssueTypeName ?? "";

        //		int? overrideID = null;
        //		string overrideName = null;

        //		if (item.OvrSecID != null)
        //		{
        //			overrideID = item.OvrSecID.Value;
        //			overrideName = item.OvrName ?? "";
        //		}

        //		int securitySeriesID = item.OrgSecID;
        //		SecurityIssueTypes securityType = item.SecurityIssueTypeID;

        //		Guid originalGUID = item.OrgSecGUID;
        //		Guid? overrideGUID = item.OvrSecGUID;

        //		SecuritySeriesOverride ps = new SecuritySeriesOverride
        //		{
        //			ScenarioID = ScenarioID,
        //			OriginalID = originalID,
        //			OriginalName = originalName,
        //			OverrideID = overrideID,
        //			SecurityIssueTypeName = securityIssueTypeName,
        //			SecuritySeriesID = securitySeriesID,
        //			SecurityType = securityType,
        //			OverrideName = overrideName,
        //			OriginalGUID = originalGUID,
        //			OverrideGUID = overrideGUID
        //		};
        //		objectsFromDB.Add(ps);
        //	});

        //	// Using the records from the database...
        //	//foreach (SecuritySeriesOverride sso in objectsFromDB)
        //	//{
        //	//	// Add the record to the grid if this is not a refresh
        //	//	// [AND] we're modifying an existing outcome scenario
        //	//	if (!isRefresh)
        //	//	{
        //	//		SecuritySeriesOverrideList.Add(sso.OriginalID, sso);
        //	//	}
        //	//	else if (isRefresh && SecuritySeriesOverrideList.ContainsKey(sso.OriginalID))
        //	//	{
        //	//		// Update the changeable attributes
        //	//		SecuritySeriesOverride item = SecuritySeriesOverrideList[sso.OriginalID];
        //	//	}
        //	//}
        //}

        //[Transaction]
        //public void DeleteScenario(ClientUser user)
        //{
        //	if (ScenarioID != null)
        //	{
        //		if (((IsPrivate) && ((user.UserGUID == CreatedBy) || (user.InternalAdmin))) || (!IsPrivate))
        //		{
        //			DataAccess dt = new DataAccess();
        //			Dictionary<string, object> paramList = new Dictionary<string, object>();
        //			paramList.Add("@nClientID", ClientID);
        //			paramList.Add("@nScenarioID", ScenarioID);
        //			paramList.Add("@gUserID", user.UserGUID);
        //			dt.ExecuteQuery("spDeleteClientOutcomeScenario", paramList, false);

        //			AddAuditHistory(this, true, user.UserGUID, true, false);
        //		}
        //	}
        //}

        //[Transaction]
        //public void UpdateCarveOut(int carveID, decimal? amount)
        //{
        //	foreach (OutcomeScenarioCarveOut co in CarveOuts)
        //	{
        //		if (co.CarveOutID == carveID)
        //		{
        //			co.CustomAmount = amount;
        //			break;
        //		}
        //	}
        //}

        [Transaction]
        public bool IsCarveOutVisible(OutcomeScenarioCarveOut co)
        {
            bool visible = true;

            // Don't show if it's an override that isn't set
            //if (visible && co.IsOverride)
            //{
            //	bool found = false;

            //	foreach (SecuritySeriesOverride sso in SecuritySeriesOverrideList.Values)
            //	{
            //		if (sso.OverrideID == co.SecuritySeriesID)
            //		{
            //			found = true;
            //		}
            //	}

            //	visible = found;
            //}

            // Don't show if it's a proposed that is marked for removal
            if (visible && (co.IsProposed && !co.IsExisting))
            {
                visible = !ProposedSeriesList[co.SecuritySeriesID].MarkedRemoved;
            }

            // Don't show if it's the original, but there's an override
            //if (visible && !co.IsOverride && (!co.IsProposed || (co.IsProposed && co.IsExisting)))
            //{
            //	visible = (SecuritySeriesOverrideList[co.SecuritySeriesID].OverrideID == null);
            //}

            return visible;
        }

        //[Transaction]
        //public List<OutcomeScenarioCarveOut> GetCarveOutGridDisplayList()
        //{
        //	List<OutcomeScenarioCarveOut> carveOutList = new List<OutcomeScenarioCarveOut>();

        //	foreach (OutcomeScenarioCarveOut co in CarveOuts)
        //	{
        //		if (IsCarveOutVisible(co) && co.PercentCustom != null)
        //		{
        //			carveOutList.Add(co);
        //		}
        //	}

        //	return carveOutList;
        //}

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
        //public List<SecuritySeriesOverride> GetSecuritySeriesOverrideDisplayList()
        //{
        //	List<SecuritySeriesOverride> displayList = new List<SecuritySeriesOverride>();

        //	foreach (SecuritySeriesOverride sso in SecuritySeriesOverrideList.Values)
        //	{
        //		displayList.Add(sso);
        //	}

        //	return displayList;
        //}
        //public int GetSecuritySeriesOverrideCount()
        //{
        //	int count = 0;

        //	foreach (SecuritySeriesOverride sso in SecuritySeriesOverrideList.Values)
        //	{
        //		if (sso.OverrideID != null)
        //		{
        //			count += 1;
        //		}

        //	}

        //	return count;
        //}

        //[Transaction]
        //public static List<OutcomeScenarioForReports> GetScenarioListByUser(int clientID, Guid userGUID)
        //{
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@nClientID", clientID);
        //	paramList.Add("@gUserID", userGUID);
        //	DataTable dtOutcomes = new DataAccess().ReturnRecordset("spGetClientOutcomeScenarios", paramList);

        //	List<OutcomeScenarioForReports> lstOutcomeScenario = new List<OutcomeScenarioForReports>();
        //	foreach (DataRow dr in dtOutcomes.Rows)
        //	{
        //		OutcomeScenarioForReports outcome = new OutcomeScenarioForReports();
        //		outcome.Description = dr["scenarioDescription"].ToString();
        //		outcome.ScenarioID = Convert.ToInt32(dr["scenarioID"]);
        //		outcome.EnterpriseValue = Convert.ToDecimal(dr["enterpriseValue"]);
        //		outcome.CloseDate = Convert.ToDateTime(dr["closeDate"]);
        //		outcome.HasProposed = dr["HasProp"].ToString() == "Yes";
        //		outcome.HasOverrides = dr["HasOvr"].ToString() == "Yes";
        //		lstOutcomeScenario.Add(outcome);
        //	}
        //	return lstOutcomeScenario;
        //}
    }
	
}
