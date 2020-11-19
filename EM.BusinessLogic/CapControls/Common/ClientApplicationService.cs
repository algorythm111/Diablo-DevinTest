
using System;
using System.Collections.Generic;
using System.Data;
using NewRelic.Api.Agent;

//TODO:  This class might not be needed
namespace EM.BusinessLogic.CapControls.Common
{
	[Serializable()]
	public class ClientApplicationService
	{
		public int ServiceID { get; set; }
		public string ServiceName { get; set; }
		public string ServiceMnemonic { get; set; }
		public int? ParentServiceID { get; set; }
		public bool Billable { get; set; }
		public bool Offable { get; set; }
		public DateTime? OnDate { get; set; }
		public DateTime? OffDate { get; set; }
		public bool Active { get; set; }
		public int? PortCoCount { get; set; }
		public ClientInformation Client { get; set; }
		public bool IsTrueBillable { get; set; }

		public ClientApplicationService() { }

		public ClientApplicationService(DataRow dataRow)
		{
			if (DataAccess.IsColumnAvailable(dataRow, "ServiceID", true))
				ServiceID = Convert.ToInt32(dataRow["ServiceID"].ToString());
			if (DataAccess.IsColumnAvailable(dataRow, "ParentServiceID", true))
				ParentServiceID = Convert.ToInt32(dataRow["ParentServiceID"].ToString());
			if (DataAccess.IsColumnAvailable(dataRow, "ServiceName", true))
				ServiceName = dataRow["ServiceName"].ToString();
			if (DataAccess.IsColumnAvailable(dataRow, "ServiceMnemonic", true))
				ServiceMnemonic = dataRow["ServiceMnemonic"].ToString();
			if (DataAccess.IsColumnAvailable(dataRow, "OnDate", true))
				OnDate = Convert.ToDateTime(dataRow["OnDate"]);
			if (DataAccess.IsColumnAvailable(dataRow, "OffDate", true))
				OffDate = Convert.ToDateTime(dataRow["OffDate"]);
			if (DataAccess.IsColumnAvailable(dataRow, "Billable", true))
				Billable = (bool)dataRow["Billable"];
			if (DataAccess.IsColumnAvailable(dataRow, "Offable", true))
				Offable = (bool)dataRow["Offable"];
			if (DataAccess.IsColumnAvailable(dataRow, "Active", true))
				Active = (bool)dataRow["Active"];
			if (DataAccess.IsColumnAvailable(dataRow, "PortCoCount", true))
				PortCoCount = Convert.ToInt32(dataRow["PortCoCount"]);
			if (Client == null)
				Client = new ClientInformation();
			if (DataAccess.IsColumnAvailable(dataRow, "parentClientID", true))
				Client.ParentClientID = Convert.ToInt32(dataRow["parentClientID"]);
			if (DataAccess.IsColumnAvailable(dataRow, "clientID", true))
				Client.ClientID = Convert.ToInt32(dataRow["clientID"]);
			if (DataAccess.IsColumnAvailable(dataRow, "isBillableClient", true))
				Client.BillingInformation.IsBillableClient = (bool)dataRow["isBillableClient"];
			if (DataAccess.IsColumnAvailable(dataRow, "clientStatusID", true))
				Client.ClientStatusID = Convert.ToInt16(dataRow["clientStatusID"]);
			if (DataAccess.IsColumnAvailable(dataRow, "rebillOverrideDate", true))
				Client.RebillOverrideDate = Convert.ToDateTime(dataRow["rebillOverrideDate"]);

			if (OnDate.HasValue &&
				!OffDate.HasValue &&
				Billable &&
				Client.BillingInformation.IsBillableClient.HasValue &&
				Client.BillingInformation.IsBillableClient.Value &&
				Client.ClientStatusID == 1)
			{
				IsTrueBillable = true;
			}
		}

		[Trace]
		private static List<ClientApplicationService> GetApplicationServices(int clientID, int? parentClientID, Guid? parentClientGUID, ClientTypes clientType)
		{
			List<ClientApplicationService> lstCAS = new List<ClientApplicationService>();
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			if (clientID > 0)
			{
				paramList.Add("@nClientID", clientID);
			}
			paramList.Add("@nClientTypeID", (int)clientType);
			if (parentClientID.HasValue && !CapWebHelper.IsAdminClient(parentClientID.Value))
			{
				paramList.Add("@nParentClientID", parentClientID.Value);
			}
			if (parentClientGUID.HasValue)
			{
				paramList.Add("@nParentClientGUID", parentClientGUID.Value);
			}
			DataTable dtResults = da.ReturnRecordset("spGetApplicationServices", paramList);
			foreach (DataRow dr in dtResults.Rows)
			{
				ClientApplicationService cas = new ClientApplicationService(dr);
				lstCAS.Add(cas);
			}
			return lstCAS;
		}

		[Transaction]
		public static List<ClientApplicationService> GetApplicationServices(int clientID, Guid parentClientGUID, ClientTypes clientType)
		{
			return GetApplicationServices(clientID, null, parentClientGUID, clientType);
		}

		[Transaction]
		public static List<ClientApplicationService> GetApplicationServices(int clientID, int? parentClientID, ClientTypes clientType)
		{
			return GetApplicationServices(clientID, parentClientID, null, clientType);
		}

		[Transaction]
		public static List<ClientApplicationService> GetApplicationServiceListForExport()
		{
			List<ClientApplicationService> lstCAS = new List<ClientApplicationService>();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			DataTable dtResults = new DataAccess().ReturnRecordset("spGetApplicationServiceListForExport", paramList);
			foreach (DataRow dr in dtResults.Rows)
			{
				ClientApplicationService cas = new ClientApplicationService(dr);
				lstCAS.Add(cas);
			}
			return lstCAS;
		}

		[Transaction]
		public static List<ClientApplicationService> GetClientApplicationServicesAll()
		{
			List<ClientApplicationService> lstCAS = new List<ClientApplicationService>();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			DataTable dtResults = new DataAccess().ReturnRecordset("spGetClientApplicationServicesAll", paramList);
			foreach (DataRow dr in dtResults.Rows)
			{
				ClientApplicationService cas = new ClientApplicationService(dr);
				lstCAS.Add(cas);
			}
			return lstCAS;
		}

		[Transaction]
		public bool IsRebill(DateTime dtBillingDate)
		{
			if (IsInitialBill(dtBillingDate))
			{
				return false;
			}
			else
			{
				if (Client.RebillOverrideDate.HasValue && Client.RebillOverrideDate.Value.Month == dtBillingDate.Month && dtBillingDate.Year >= Client.RebillOverrideDate.Value.Year)
				{
					return true;
				}
				else if (!Client.RebillOverrideDate.HasValue && OnDate.Value.Month == dtBillingDate.Month && dtBillingDate.Year > OnDate.Value.Year)
				{
					return true;
				}
				else
				{
					return false;
				}
			}
		}

		[Transaction]
		public bool IsInitialBill(DateTime dtBillingDate)
		{
			return OnDate.Value.Month == dtBillingDate.Month && OnDate.Value.Year == dtBillingDate.Year;
		}
	}
}