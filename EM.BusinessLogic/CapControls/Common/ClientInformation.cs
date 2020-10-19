using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Globalization;
using EM.BusinessLogic.CapControls.Common.Auditing;
//using CapControls.Common.InboundLogistics.EquityEdge;
//using CapControls.Common.InboundLogistics.Common;
//using CapControls.Common.Security;

namespace EM.BusinessLogic.CapControls.Common
{
	public enum ClientTypes : byte
	{ Companies = 1, AccountingFirms = 3, InvestmentGroups = 2, LegalFirms = 4, ModelingTool = 5 };

	public enum InstallLevelTypes
	{
		Summary = 1,
		Full = 2
	}

	//public enum InboundLogisticsType
	//{
	//	EquityEdge = 1,
	//	EASi = 2
	//}

	public enum ClientStatusTypes
	{
		Active = 1,
		Inactive = 2
	}

	[Serializable]
	public class ClientInformation
	{
		private List<ClientApplicationService> _clientServices;
		public int ClientID { get; set; }
		public int? ParentClientID { get; set; }
		public int? SuperClientID { get; set; }
		public ClientTypes ClientTypeID { get; set; }
		public string ClientName { get; set; }
		public string ClientLegalName { get; set; }
		public short ClientStatusID { get; set; }
		public ClientStatusTypes ClientStatus
		{
			get { return (ClientStatusTypes)ClientStatusID; }
		}
		public string Street1 { get; set; }
		public string Street2 { get; set; }
		public string City { get; set; }
		public byte State { get; set; }
		public string Zip { get; set; }
		public string Zip4 { get; set; }
		public string Country { get; set; }
		public short AddressTypeID { get; set; }
		public string Jurisdiction { get; set; }
		public string Ein { get; set; }
		public DateTime DateFormed { get; set; }
		public short LegalTypeID { get; set; }
		public bool Track144StartDate { get; set; }
		public byte UnitDecimals { get; set; }
		public bool isPercentOwnership { get; set; }
		public string ClientLogo { get; set; }
		public string CopyrightText { get; set; }
		public Guid ClientGuid { get; set; }

		public List<ClientApplicationService> ClientServices { get { return _clientServices; } }
		public bool ApplyServicesToCompanies { get; set; }
		public decimal TotalOptionsAuthorized { get; set; }
		public InstallLevelTypes? ClientInstallRestriction { get; set; }
		public InstallLevelTypes? ClientInstallLevel { get; set; }
		public string BusinessDescription { get; set; }
		public Guid CreatedByGUID { get; set; }
		public string CreatedBy { get; set; }
		public bool CreatedByIsInternal { get; set; }
		public List<ClientService> LSTClientServices { get; set; }
//		public bool IsEquityEdgeClient { get; set; }
		public bool IsEASi { get; set; }
//		private EquityEdgeClientSettings _EquityEdgeClientSettings = new EquityEdgeClientSettings();
//		public EquityEdgeClientSettings EquityEdgeClientSettings { get { return _EquityEdgeClientSettings; } set { _EquityEdgeClientSettings = value; } }
//		public InboundLogisticsType InboundLogisticsType { get; set; }
		//private IBLCredentials _IBLCredentials = new IBLCredentials();
		//public IBLCredentials IBLCredentials { get { return _IBLCredentials; } set { _IBLCredentials = value; } }
		//private IBLCredentials _OBLCredentials = new IBLCredentials();
		//public IBLCredentials OBLCredentials { get { return _OBLCredentials; } set { _OBLCredentials = value; } }
		private ClientBillingInformation _BillingInformation = new ClientBillingInformation();
		public ClientBillingInformation BillingInformation { get { return _BillingInformation; } set { _BillingInformation = value; } }
		//private ClientPasswordProfile _PasswordProfile = new ClientPasswordProfile();
		//public ClientPasswordProfile PasswordProfile { get { return _PasswordProfile; } set { _PasswordProfile = value; } }
		public DateTime? CapTableLastUpdate { get; set; }
		public bool IsPortCo { get; set; }
		public DateTime? RebillOverrideDate { get; set; }
		public bool ParentAssociatesContactInfo { get; set; }
		public string ExternalID { get; set; }
		public string Notes { get; set; }
		public ClientCurrency ClientCurrencyInfo { get; set; }
		// Used by telerik grid binding - do not remove
		public int CurrencyId { get { return ClientCurrencyInfo == null ? 0 : ClientCurrencyInfo.Id; } }
		public List<ClientCurrency> ListCompanyCurrencies { get; set; }

		public ClientInformation()
		{
			_clientServices = new List<ClientApplicationService>();
			LSTClientServices = new List<ClientService>();
		}
		public ClientInformation(int curClientID)
		{
			_clientServices = new List<ClientApplicationService>();
			ClientID = curClientID;
			LoadInformation(null, 0);
		}
		public ClientInformation(int curClientID, int parentID)
		{
			_clientServices = new List<ClientApplicationService>();
			ClientID = curClientID;
			LoadInformation(null, parentID);
		}
		public ClientInformation(Guid clientGuid)
		{
			_clientServices = new List<ClientApplicationService>();
			LoadInformation(clientGuid, 0);
		}
		public ClientInformation(Guid clientGuid, int parentID)
		{
			_clientServices = new List<ClientApplicationService>();
			LoadInformation(clientGuid, parentID);
		}
		private int addressID;
		public int AddressID
		{
			get { return addressID; }
			set { addressID = value; }
		}
		private void LoadInformation(Guid? clientGuid, int parentID)
		{
			TotalOptionsAuthorized = 0;
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			if (clientGuid == null)
				paramList.Add("@nClientID", ClientID);
			else
				paramList.Add("@gClientGuid", clientGuid);

			if (parentID > 0)
			{
				paramList.Add("@nParentID", parentID);
			}

			using (DataSet dsResults = (new DataAccess()).ReturnDataset("spGetClientInformation", paramList))
			{
				if (dsResults.Tables.Count > 0)
				{
					using (DataTable curClient = dsResults.Tables[0])
					{
						if (curClient != null && curClient.Rows.Count > 0)
						{
							DataRow row = curClient.Rows[0];
							ClientID = Convert.ToInt32(row["clientID"]);
							ClientGuid = new Guid(row["clientGuid"].ToString());
							ClientTypeID = (ClientTypes)Convert.ToInt16(row["clientTypeID"]);
							ClientName = row["clientName"].ToString();
							ClientLegalName = row["legalName"].ToString();
							ClientStatusID = Convert.ToInt16(row["clientStatusID"]);
							Street1 = (row["street1"] == DBNull.Value) ? "" : row["street1"].ToString();
							Street2 = (row["street2"] == DBNull.Value) ? "" : row["street2"].ToString();
							City = (row["city"] == DBNull.Value) ? "" : row["city"].ToString();
							State = (row["stateID"] == DBNull.Value) ? (byte)0 : (byte)(row["stateID"]);
							Zip = (row["postalCode"] == DBNull.Value) ? "" : row["postalCode"].ToString();
							Zip4 = (row["postalCodeAddOn"] == DBNull.Value) ? "" : row["postalCodeAddOn"].ToString();
							Country = (row["country"] == DBNull.Value) ? "" : row["country"].ToString();
							AddressTypeID = (row["addressTypeID"] == DBNull.Value) ? Convert.ToInt16(1) : Convert.ToInt16(row["addressTypeID"]);
							Jurisdiction = (row["jurisdiction"] == DBNull.Value) ? "" : row["jurisdiction"].ToString();
							Ein = (row["EIN"] == DBNull.Value) ? "" : row["EIN"].ToString();
							UnitDecimals = (row["unitDecimals"] == DBNull.Value) ? (byte)0.0 : Convert.ToByte(row["unitDecimals"]);
							isPercentOwnership = row["percentOwnership"] == DBNull.Value ? false : Convert.ToBoolean(row["percentOwnership"]);

							if (row["dateFormed"] != DBNull.Value)
								DateFormed = Convert.ToDateTime(row["dateFormed"]);

							LegalTypeID = (row["legalTypeID"] == DBNull.Value) ? Convert.ToInt16(1) : Convert.ToInt16(row["legalTypeID"]); ;
							Track144StartDate = row["track144StartDate"] == DBNull.Value ? false : Convert.ToBoolean(row["track144StartDate"]);
							addressID = (row["addressID"] == DBNull.Value) ? 0 : Convert.ToInt32(row["addressID"]);

							if (row["logoPath"] != DBNull.Value)
								ClientLogo = row["logoPath"].ToString();

							if (row["copyrightText"] != DBNull.Value)
								CopyrightText = row["copyrightText"].ToString();

							if (!row.IsNull("totalOptionsAuthorized"))
								TotalOptionsAuthorized = Convert.ToDecimal(row["totalOptionsAuthorized"]);

							if (!row.IsNull("businessDesc"))
								BusinessDescription = row["businessDesc"].ToString();

							if (ClientTypeID == ClientTypes.InvestmentGroups)
							{
								if (!row.IsNull("installRestrictionLevelId"))
									ClientInstallRestriction = (InstallLevelTypes)Convert.ToInt32(row["installRestrictionLevelId"], CultureInfo.InvariantCulture);
							}
							else
							{
								if (!row.IsNull("installLevelId"))
									ClientInstallLevel = (InstallLevelTypes)Convert.ToInt32(row["installLevelId"], CultureInfo.InvariantCulture);
							}
							//int inboundLogisticsTypeID = Convert.ToInt32((row["InboundLogisticsTypeID"] == DBNull.Value) ? 0 : row["InboundLogisticsTypeID"]);
							//InboundLogisticsType = (InboundLogisticsType)Enum.Parse(typeof(InboundLogisticsType), inboundLogisticsTypeID.ToString());
//							if (InboundLogisticsType == InboundLogisticsType.EquityEdge)
							//{
							//	IsEquityEdgeClient = true;
							//}
							//else if (InboundLogisticsType == InboundLogisticsType.EASi)
							//{
							//	IsEASi = true;
							//}

							LoadBillingInformation(row);
							//if (InboundLogisticsType == InboundLogisticsType.EquityEdge)
							//{
							//	LoadEquityEdge();
							//}
							//if (ClientTypeID == ClientTypes.InvestmentGroups)
							//{
							//	LoadWebServiceAccount(this.IBLCredentials, AccountType.VCDefault);
							//	LoadWebServiceAccount(this.OBLCredentials, AccountType.OutboundLogistics);
							//}
							//else if (InboundLogisticsType == InboundLogisticsType.EASi)
							//{
							//	LoadWebServiceAccount(this.IBLCredentials, AccountType.InboundLogistics);
							//}

							CreatedBy = (row["CreatedBy"] == DBNull.Value) ? String.Empty : row["CreatedBy"].ToString();
							CreatedByIsInternal = row["CreatedByIsInternal"] == DBNull.Value ? false : Convert.ToBoolean(row["CreatedByIsInternal"]);

							if (!row.IsNull("capTableLastUpdate"))
								CapTableLastUpdate = Convert.ToDateTime(row["capTableLastUpdate"]);

							//LoadPasswordProfile(row);

							if (DataAccess.IsColumnAvailable(row, "rebillOverrideDate", true))
								RebillOverrideDate = Convert.ToDateTime(row["rebillOverrideDate"].ToString());

							if (DataAccess.IsColumnAvailable(row, "externalID", true))
								ExternalID = row["externalID"].ToString();

							if (DataAccess.IsColumnAvailable(row, "misc1", true))
								Notes = row["misc1"].ToString();

							ParentAssociatesContactInfo = !row.IsNull("AssociatedParentClientGUID");

							ClientCurrencyInfo = new ClientCurrency(row);
						}
					}
				} //using DataSet
			}
		}
		private void SetupIsBillable(DataRow row, string columnName)
		{
			bool? isBillableClientNullable = null;
			if (row[columnName] != DBNull.Value)
			{
				isBillableClientNullable = Convert.ToBoolean(row[columnName]);
			}
			BillingInformation.IsBillableClient = isBillableClientNullable;
		}

		private void LoadBillingInformation(DataRow row)
		{
			BillingInformation.CompanyTypeID = (row["CompanyTypeID1"] == DBNull.Value) ? Convert.ToInt32(0) : Convert.ToInt16(row["CompanyTypeID1"]);
			BillingInformation.ServiceTypeID = (row["ServiceTypeID1"] == DBNull.Value) ? Convert.ToInt32(0) : Convert.ToInt16(row["ServiceTypeID1"]);
			bool? isBillableClientNullable = null;
			if (row["IsBillableClient1"] != DBNull.Value)
			{
				isBillableClientNullable = Convert.ToBoolean(row["IsBillableClient1"]);
			}
			BillingInformation.IsBillableClient = isBillableClientNullable;
		}
		//private void LoadPasswordProfile(DataRow row)
		//{
		//	PasswordProfile.PopulateObject(row);
		//}

		//private void LoadEquityEdge()
		//{
		//	this.EquityEdgeClientSettings = new EquityEdgeClientSettings(ClientID);
		//}
		//private void LoadWebServiceAccount(IBLCredentials credentials, AccountType accountType)
		//{
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();
		//	paramList.Add("@nClientID", ClientID);
		//	paramList.Add("@nAccountTypeID", (int)accountType);

		//	using (DataTable dtIBLSettings = new DataAccess().ReturnRecordset("spGetIBLClientSettings", paramList))
		//	{
		//		if (dtIBLSettings != null && dtIBLSettings.Rows.Count == 1)
		//		{
		//			DataRow row = dtIBLSettings.Rows[0];
		//			credentials.ClientKey = row["ClientKey"].ToString();
		//			credentials.UserName = row["UserName"].ToString();
		//			credentials.Password = row["Password"].ToString();
		//			credentials.Salt = row["Salt"].ToString();
		//		}
		//	}
		//}

		//public void SaveClientInformation()
		//{
		//	DataAccess dt = new DataAccess();
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();

		//	if (ClientID != 0)
		//		paramList.Add("@nClientID", ClientID);

		//	if (addressID != 0)
		//		paramList.Add("@nAddressID", addressID);

		//	paramList.Add("@sClientName", ClientName);
		//	paramList.Add("@sClientLegalName", ClientLegalName);
		//	paramList.Add("@nClientStatusID", ClientStatusID);
		//	paramList.Add("@nClientTypeID", ClientTypeID);

		//	if (ClientTypeID == ClientTypes.Companies)
		//	{
		//		paramList.Add("@sJurisdiction", Jurisdiction);
		//		paramList.Add("@sEIN", Ein);

		//		if (DateFormed.Year != 1)
		//			paramList.Add("@dtDateFormed", DateFormed);

		//		paramList.Add("@nLegalType", LegalTypeID);
		//		paramList.Add("@bTrack144StartDate", Track144StartDate);
		//	}

		//	if (Street1 != "")
		//		paramList.Add("@sStreet1", Street1);
		//	if (Street2 != "")
		//		paramList.Add("@sStreet2", Street2);
		//	if (City != "")
		//		paramList.Add("@sCity", City);

		//	paramList.Add("@nStateID", State);

		//	if (Zip != "")
		//		paramList.Add("@sPostalCode", Zip);
		//	if (Zip4 != "")
		//		paramList.Add("@sPostalCodeAddOn", Zip4);
		//	if (Country != "")
		//		paramList.Add("@sCountry", Country);

		//	paramList.Add("@nAddressType", AddressTypeID);
		//	paramList.Add("@nUnitDecimals", UnitDecimals);
		//	paramList.Add("@bPercentOwnership", isPercentOwnership);
		//	paramList.Add("@sCopyrightText", CopyrightText);

		//	if (SuperClientID != null)
		//		paramList.Add("@nSuperClientID", SuperClientID);

		//	if (ClientTypeID == ClientTypes.Companies)
		//	{
		//		if (ClientInstallLevel.HasValue)
		//			paramList.Add("@nInstallLevelId", (int)ClientInstallLevel.Value);
		//	}

		//	// If the client is an investment group and there are defaults set, include those in the param list
		//	if (ClientTypeID == ClientTypes.InvestmentGroups)
		//	{
		//		if (ClientInstallRestriction.HasValue)
		//			paramList.Add("@nInstallRestrictionId", (int)ClientInstallRestriction.Value);

		//		if (ListCompanyCurrencies != null)
		//		{
		//			paramList.Add("@xListCompanyCurrencies", CapWebHelper.GenericListToXml(ListCompanyCurrencies, "client", "currency"));
		//		}
		//	}

		//	if (ClientCurrencyInfo != null)
		//		paramList.Add("@nCurrencyId", ClientCurrencyInfo.Id);

		//	paramList.Add("@sBusinessDesc", BusinessDescription);

		//	paramList.Add("@nInboundLogisticsTypeID", (int)InboundLogisticsType);
		//	paramList.Add("@bIsBillableClient", BillingInformation.IsBillableClient);
		//	paramList.Add("@nServiceTypeID", BillingInformation.ServiceTypeID);
		//	paramList.Add("@nCompanyTypeID", BillingInformation.CompanyTypeID);
		//	if (RebillOverrideDate.HasValue)
		//	{
		//		paramList.Add("@dtRebillOverride", RebillOverrideDate);
		//	}
		//	paramList.Add("@gCreatedByGUID", CreatedByGUID);
		//	paramList.Add("@bCreatedByIsInternal", CreatedByIsInternal);
		//	paramList.Add("@sExternalID", ExternalID);
		//	paramList.Add("@sMisc1", Notes);

		//	var returnDataSet = dt.ReturnDataset("spEditClientInformation", paramList);
		//	ClientID = Convert.ToInt32(returnDataSet.Tables[0].Rows[0]["ClientID"]);
		//	//If there is more than one table and the second table has rows this means that there are user accounts that need
		//	//to be reset and have the new user email sent to them
		//	//if (returnDataSet.Tables.Count > 1 && returnDataSet.Tables[1].Rows.Count > 0)
		//	//{
		//	//	SendNewUserEmails(dt, returnDataSet.Tables[1], ClientName, ClientID);
		//	//}

		//} //SaveClientInformation

		//private void SendNewUserEmails(DataAccess da, DataTable dtClientUsers, string clientName, int clientID)
		//{
		//	foreach (DataRow dr in dtClientUsers.Rows)
		//	{
		//		ClientUser clientUser = new ClientUser()
		//		{
		//			UserName = dr["UserName"].ToString(),
		//			UserGUID = new Guid(dr["UserGUID"].ToString()),
		//			FirstName = dr["FirstName"].ToString(),
		//			LastName = dr["LastName"].ToString(),
		//			EmailAddress = dr["Email"].ToString(),
		//			ClientID = clientID
		//		};

		//		AccountMaintenance.ResendNewUserEmail(clientUser, clientName, CapControlsState.CurrentUser, false, true);
		//	}
		//}

		private string GetStringFromClientServicesList(List<string> lstClientServices)
		{
			string servicesString = String.Empty;
			foreach (string serviceName in lstClientServices)
			{
				servicesString += serviceName + "; ";
			}
			if (!String.IsNullOrEmpty(servicesString))
			{
				servicesString.Substring(0, servicesString.Length - 3);
			}
			return servicesString;
		}

        private void LogClientServicesAudit(List<string> lstClientServicesRemoved, List<string> lstClientServicesBillableRemoved, Guid userId, string clientName, int clientID)
        {
            try
            {
                AuditLog log = new AuditLog(clientID, userId, AuditLogTypes.ModifyClientServices, AuditLogParentTypes.Client) { ParentObjectId = clientID, ParentObjectDescription = clientName };

                if (lstClientServicesRemoved != null && lstClientServicesRemoved.Count > 0)
                {
                    AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ClientServicesRemoved };
                    detail.SetValues(null, GetStringFromClientServicesList(lstClientServicesRemoved));
                    log.AuditDetails.Add(detail);
                }
                if (lstClientServicesBillableRemoved != null && lstClientServicesBillableRemoved.Count > 0)
                {
                    AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ClientServicesBillableRemoved };
                    detail.SetValues(null, GetStringFromClientServicesList(lstClientServicesBillableRemoved));
                    log.AuditDetails.Add(detail);
                }

                if (log.AuditDetails.Count > 0)
                {
                    AuditLogHelper.AddAuditLog(log.ClientId, userId, log);
                }
            }
            catch (Exception ex)
            {
                CapWebHelper.SendExceptionEmail(ex);
            }
        }

        //public void UpdateClientServices(List<int> lstActiveServices, List<int> lstBillableServices, string fullName, string userID, string parentName, bool isPortCo)
        //{
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@nClientID", ClientID);
        //	paramList.Add("@bIsPortCo", IsPortCo);
        //	paramList.Add("@xServices", CapWebHelper.GenericListToXml(ClientServices, "services", "service"));
        //	if (ApplyServicesToCompanies && LSTClientServices != null)
        //	{
        //		paramList.Add("@bApplyToChildren", true);
        //		List<ClientService> lstClientServicesAdd = new List<ClientService>();
        //		foreach (ClientService csAdd in LSTClientServices.Where(cs => cs.Action == ServiceAction.Add))
        //		{
        //			lstClientServicesAdd.Add(csAdd);
        //		}

        //		List<ClientService> lstClientServicesRemove = new List<ClientService>();
        //		foreach (ClientService csRemove in LSTClientServices.Where(cs => cs.Action == ServiceAction.Remove))
        //		{
        //			lstClientServicesRemove.Add(csRemove);
        //		}
        //		if (lstClientServicesRemove.Count > 0)
        //		{
        //			//Get list of NON-OFFABLE services					
        //			List<ClientApplicationService> lstCASNotOffable = ClientServices.Where(cs => !cs.Offable).ToList();

        //			//Build list of Services that are being removed that are not OFFABLE
        //			List<ClientService> lstClientServicesRemoveNotOffable = lstClientServicesRemove.Where(csr => lstCASNotOffable.Select(co => co.ServiceID).Contains(csr.ServiceID)).ToList();

        //			if (lstClientServicesRemoveNotOffable.Count > 0)
        //			{
        //				foreach (var group in lstClientServicesRemoveNotOffable.GroupBy(csr => csr.ClientID))
        //				{
        //					List<ClientService> lstTemp = new List<ClientService>();
        //					foreach (var groupedItem in group)
        //					{
        //						lstTemp.Add(groupedItem);
        //					}
        //					int portCoClientID = group.Key;
        //					LogClientServicesAudit(lstTemp.Select(cs1 => cs1.ServiceName).ToList(), null, CreatedByGUID, ClientName, portCoClientID);
        //				}
        //			}
        //		}

        //		paramList.Add("@xChildrenServiceListAdd", CapWebHelper.GenericListToXml(lstClientServicesAdd, "children", "client"));
        //		paramList.Add("@xChildrenServiceListRemove", CapWebHelper.GenericListToXml(lstClientServicesRemove, "children", "client"));
        //	}

        //	List<ClientApplicationService> lstBillableServicesTurnedOff = new List<ClientApplicationService>();
        //	if (lstBillableServices != null)
        //	{
        //		lstBillableServicesTurnedOff = ClientServices.Where(cs => !cs.Billable && lstBillableServices.Contains(cs.ServiceID)).ToList();
        //	}

        //	List<ClientApplicationService> lstDeactivatedClientServices = ClientServices.Where(cas1 => !cas1.Active &&
        //																							   lstActiveServices.Contains(cas1.ServiceID) &&
        //																							   !cas1.Offable)
        //																				.ToList();
        //	LogClientServicesAudit(lstDeactivatedClientServices.Select(cs1 => cs1.ServiceName).ToList(), lstBillableServicesTurnedOff.Select(cs1 => cs1.ServiceName).ToList(), CreatedByGUID, ClientName, ClientID);

        //	(new DataAccess()).ExecuteQuery("spUpdateClientServices", paramList, false);
        //} //UpdateClientServices

        public static int GetClientId(Guid clientGuid)
		{
			if (clientGuid.Equals(Guid.Empty))
				throw new ArgumentException("clientGuid cannot be empty", "clientGuid");

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@clientGuid", clientGuid);

			DataAccess da = new DataAccess();
			return da.ExecuteQuery("spGetClientIdFromUniqueIdentifier", paramList, true);
		} //GetClientId

		public static Guid GetClientGuid(int clientId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);

			DataAccess da = new DataAccess();
			using (DataTable results = da.ReturnRecordset("spGetClientGuidFromId", paramList))
			{
				return new Guid(results.Rows[0]["clientGuid"].ToString());
			} //using DataTable
		} //GetClientGuid

		public static InstallLevelTypes GetClientInstallLevel(int clientId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			DataAccess da = new DataAccess();
			return (InstallLevelTypes)da.ExecuteQuery("spGetClientInstallLevel", paramList, true);
        } //GetClientInstallLevel

        /// <summary>
        /// Updates the cap table last update date for a client and logs the information
        /// </summary>
        /// <param name = "userId" ></ param >

        /// < param name="clientId"></param>
        /// <param name = "lastUpdateDate" ></ param >

        public static void UpdateCapTableLastUpdate(Guid userId, int clientId, DateTime lastUpdateDate)
        {
            ClientInformation ci = new ClientInformation(clientId);

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@dtCapTableLastUpdate", lastUpdateDate);
            (new DataAccess()).ExecuteQuery("spUpdateCapTableLastUpdate", paramList, false);

            AuditLog log = new AuditLog(clientId, userId, AuditLogTypes.ModifyClient, AuditLogParentTypes.Client) { ParentObjectId = clientId, ParentObjectDescription = ci.ClientName };

            AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CapTableLastUpdate };
            detail.SetValues(ci.CapTableLastUpdate, lastUpdateDate);
            log.AuditDetails.Add(detail);

            AuditLogHelper.AddAuditLog(log.ClientId, userId, log);
        } //UpdateCapTableLastUpdate

        public static bool CanUserAccessCompany(int parentClientId, Guid userId, int childClientId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nParentClientID", parentClientId);
			paramList.Add("@gUserID", userId);
			paramList.Add("@nChildClientID", childClientId);
			return (new DataAccess().ExecuteQuery("spCanUserAccessCompany", paramList, true) == 1);
		} //CanUserAccessCompany

		public static List<ClientInformation> GetCompanyListFromParent(int parentClientID, bool includeInactive, Guid? userGUID)
		{
			List<ClientInformation> lstClientInformation = new List<ClientInformation>();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nParentClientID", parentClientID);
			paramList.Add("@bIncludeInactive", includeInactive);
			paramList.Add("@gUserID", userGUID);
			paramList.Add("@capTableVersionId", 0);
			//paramList.Add("@capTableVersionId", CapTableVersion.DefaultVersion);
			DataTable results = (new DataAccess()).ReturnRecordset("spGetCompanyList", paramList);
			foreach (DataRow dr in results.Rows)
			{
				ClientInformation clientInformation = new ClientInformation();
				clientInformation.ClientCurrencyInfo = new ClientCurrency(dr);
				if (DataAccess.IsColumnAvailable(dr, "externalID", true))
					clientInformation.ExternalID = dr["externalID"].ToString();
				if (DataAccess.IsColumnAvailable(dr, "misc1", true))
					clientInformation.Notes = dr["misc1"].ToString();
				clientInformation.ClientName = dr["name"].ToString();
				clientInformation.ClientGuid = new Guid(dr["clientGuid"].ToString());
				clientInformation.ClientID = Convert.ToInt32(dr["childClientID"]);
				lstClientInformation.Add(clientInformation);
			}
			return lstClientInformation;
		}

        public static AuditLog BuildAuditLog(ClientInformation oldClient, ClientInformation newClient, Guid userId, bool forCreate)
        {
            AuditLog log = null;
            try
            {
                int clientId = newClient.ClientID;

                log = new AuditLog(clientId, userId, (forCreate ? AuditLogTypes.NewClient : AuditLogTypes.ModifyClient), AuditLogParentTypes.Client) { ParentObjectId = clientId, ParentObjectDescription = newClient.ClientName };

                AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ClientName };
                detail.SetValues((oldClient == null ? string.Empty : oldClient.ClientName), newClient.ClientName);
                log.AuditDetails.Add(detail);

                if (oldClient != null)
                {
                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ClientStatusField };
                    detail.SetValues(oldClient.ClientStatus.ToString(), newClient.ClientStatus.ToString());
                    log.AuditDetails.Add(detail);
                }
            }
            catch (Exception ex)
            {
                CapWebHelper.SendExceptionEmail(ex);
            }
            return log;
        }
    }
}
