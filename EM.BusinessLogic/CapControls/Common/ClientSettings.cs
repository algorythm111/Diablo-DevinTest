using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
//using CapControls.Common.Security;

namespace EM.BusinessLogic.CapControls.Common
{
	public class ClientSettings
	{
		private List<string> _clientServices;

		public int ClientID { get; set; }
		public string ClientName { get; set; }
		public bool HideEL { get; set; }
		public bool HideOL { get; set; }
		public bool HideWL { get; set; }
		public bool HideSL { get; set; }
		public bool HideCapTable { get; set; }
		public bool HideCrossCompanyRpt { get; set; }
		public string ClientUnitLabel { get; set; }
		public bool HideCDL { get; set; }
		public bool HideCertInfoTab { get; set; }
		public ClientTypes? ParentClientType { get; set; }
		public ClientTypes? ClientType { get; set; }
		public byte UnitDecimals { get; set; }
		public bool PercentOwnership { get; set; }
		public bool OptionSeriesExists { get; set; }
		public Guid ClientGuid { get; set; }

		public bool HasOptionSchedule { get; set; }
		public bool HasWarrantSchedule { get; set; }
		public bool HasCommonSchedule { get; set; }
		public bool HasSARsSchedule { get; set; }
		public bool HasSchedule { get; set; }
		public bool IsEquityEdgeClient { get; set; }
		public bool IsEASiClient { get; set; }
		public bool UsesInboundLogistics { get; set; }
		public bool ShowCapTableDateColumn { get; set; }

		public InstallLevelTypes ClientInstallRestriction { get; set; }
		public InstallLevelTypes ClientInstallLevel { get; set; }

		public List<string> ClientServices { get { return _clientServices; } }
		//public List<IPRestriction> LSTIPRestrictions { get; set; }
		public ClientCurrency ClientCurrencyInfo { get; set; }

		public ClientSettings(int curClientID, int capTableVersionId)
		{
			_clientServices = new List<string>();
			ClientID = curClientID;
			ClientInstallRestriction = InstallLevelTypes.Full;
			ClientInstallLevel = InstallLevelTypes.Full;
			LoadClientSettings(capTableVersionId);
		}

		private void LoadClientSettings(int capTableVersionId)
		{
			DataAccess data = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", ClientID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			using (DataSet results = data.ReturnDataset("spGetClientSettings", paramList))
			{
				if (results != null && results.Tables.Count > 0)
				{
					DataRow row = results.Tables[0].Rows[0];

					ClientGuid = new Guid(row["clientGuid"].ToString());
					ClientName = row["clientName"].ToString();
					ClientUnitLabel = (row["unitsOrSharesLabel"] == DBNull.Value) ? "Share" : row["unitsOrSharesLabel"].ToString();
					HideCertInfoTab = (row["HideCertInfoTab"] == DBNull.Value) ? true : (bool)row["HideCertInfoTab"];
					ClientType = (ClientTypes)row["clientTypeID"];
					if (row["parentClientTypeID"] != DBNull.Value)
						ParentClientType = (ClientTypes)row["parentClientTypeID"];
					UnitDecimals = (byte)row["unitDecimals"];
					PercentOwnership = Convert.ToBoolean(row["percentOwnership"]);
					OptionSeriesExists = Convert.ToBoolean(row["optionSeriesExists"]);

					HasOptionSchedule = Convert.ToBoolean(row["hasOptionSchedule"]);
					HasWarrantSchedule = Convert.ToBoolean(row["hasWarrantSchedule"]);
					HasCommonSchedule = Convert.ToBoolean(row["hasCommonSchedule"]);
					HasSARsSchedule = Convert.ToBoolean(row["hasSARsSchedule"]);
					HasSchedule = HasOptionSchedule || HasWarrantSchedule || HasCommonSchedule || HasSARsSchedule;
					int inboundLogisticsTypeID = (row["inboundLogisticsTypeID"] == DBNull.Value) ? 0 : Convert.ToInt16(row["inboundLogisticsTypeID"]);
					//if (inboundLogisticsTypeID == (int)InboundLogisticsType.EquityEdge)
					//{
					//	IsEquityEdgeClient = true;
					//}
					//else if (inboundLogisticsTypeID == (int)InboundLogisticsType.EASi)
					//{
						IsEASiClient = true;
					//}
					UsesInboundLogistics = inboundLogisticsTypeID > 0;

					if (!row.IsNull("installRestrictionLevelId") && ClientType == ClientTypes.InvestmentGroups)
						ClientInstallRestriction = (InstallLevelTypes)Convert.ToInt32(row["installRestrictionLevelId"], CultureInfo.InvariantCulture);
					if (!row.IsNull("installLevelId") && ClientType == ClientTypes.Companies)
						ClientInstallLevel = (InstallLevelTypes)Convert.ToInt32(row["installLevelId"], CultureInfo.InvariantCulture);
					if (!row.IsNull("showCapTableDateColumn"))
						ShowCapTableDateColumn = Convert.ToBoolean(row["showCapTableDateColumn"]);

					if (results.Tables[1].Rows.Count > 0)
					{
						DataRow rowDisplay = results.Tables[1].Rows[0];
						HideEL = Convert.ToBoolean(rowDisplay["hideEquityLedger"]);
						HideOL = Convert.ToBoolean(rowDisplay["hideOptionPlanLedger"]);
						HideWL = Convert.ToBoolean(rowDisplay["hideWarrantLedger"]);
						HideCapTable = Convert.ToBoolean(rowDisplay["hideCapTable"]);
						HideCDL = Convert.ToBoolean(rowDisplay["hideConDebt"]);
						HideSL = Convert.ToBoolean(rowDisplay["hideSAR"]);
						HideCrossCompanyRpt = Convert.ToBoolean(rowDisplay["hideCrossCompanyRpt"]);
					}

					foreach (DataRow serviceRow in results.Tables[2].Rows)
						_clientServices.Add(serviceRow["serviceMnemonic"].ToString());

					//IP Restriction per client					
					//LSTIPRestrictions = new List<IPRestriction>();
					//foreach (DataRow dr in results.Tables[3].Rows)
					//{
					//	LSTIPRestrictions.Add(new IPRestriction(dr));
					//}

					ClientCurrencyInfo = new ClientCurrency(row);
				}
			} //using DataSet
		} //LoadClientSettings
	} //class
} //namespace
