using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
	[Serializable()]
	public class InvestorOver
	{
		public int AffiliateID { get; set; }
		public string InvestorName { get; set; }
		public int InvestorGroupID { get; set; }
		public string InvestorGroup { get; set; }
		public int InvestorSubgroupID { get; set; }
		public string InvestorSubgroup { get; set; }
		public string InvestorTaxID { get; set; }
		public bool MarkedForDelete { get; set; }

		public InvestorOver(string curName, string curGroup, string curTaxID, int curAffiliateID, int curGroupID, string curSubgroup, int curSubGroupId)
		{
			AffiliateID = curAffiliateID;
			InvestorGroup = curGroup;
			InvestorName = curName;
			InvestorTaxID = curTaxID;
			InvestorGroupID = curGroupID;
			InvestorSubgroup = curSubgroup;
			InvestorSubgroupID = curSubGroupId;
		}
		public InvestorOver(DataRow row)
		{
			if (row == null)
				throw new ArgumentNullException("row");

			InvestorName = row["InvestorName"].ToString();
			AffiliateID = Convert.ToInt32(row["affiliateID"]);
			InvestorGroup = row["InvestorGroup"].ToString();
			InvestorGroupID = Convert.ToInt32(row["investorGroupID"]);
			InvestorSubgroup = row["InvestorSubGroup"].ToString();
			InvestorSubgroupID = Convert.ToInt32(row["investorSubGroupID"]);
			InvestorTaxID = row["TaxID"].ToString();
		}
	}
	[Serializable()]
	public class InvestorInformation
	{
		#region Properties
		public List<InvestorOver> InvOver { get; set; }
		public Dictionary<int, InvestorOver> Investors { get; set; }
		public int ClientID { get; set; }
		public int? AffiliateID { get; set; }
		public string InvestorFirstName { get; set; }
		public string InvestorMiddleName { get; set; }
		public string InvestorLastName { get; set; }
		public string InvestorSuffix { get; set; }
		public string InvestorName { get; set; }
		public string InvestorLegalName { get; set; }
		public int InvestorSubgroup { get; set; }
		public string InvestorSSN { get; set; }
		public byte TaxTypeID { get; set; }
		public int? AddressID { get; set; }
		public string CompanyName { get; set; }
		public string CompanyContact { get; set; }
		public string Street1 { get; set; }
		public string Street2 { get; set; }
		public string City { get; set; }
		public byte State { get; set; }
		public string ZipCode { get; set; }
		public string ZipCode4 { get; set; }
		public string Country { get; set; }
		public string HomePhone1 { get; set; }
		public string HomePhone2 { get; set; }
		public string WorkPhone { get; set; }
		public string WorkExt { get; set; }
		public string MobilePhone { get; set; }
		public string Fax { get; set; }
		public string Email { get; set; }
		public string SecondaryEmail { get; set; }
		public bool IsEmployee { get; set; }
		public bool IsFormerEmployee { get; set; }
		public string EmployeeTitle { get; set; }
		public DateTime? EmployeeHireDate { get; set; }
		public int EmployeeGroup { get; set; }
		public bool IsControlling { get; set; }
		public bool IsControlled { get; set; }
		public string ControllingName { get; set; }
		public bool IsChild { get; set; }
		public bool ParentAssociatesContactInfo { get; set; }
		public string InvestorID { get; set; }
		public string Notes { get; set; }
		public int? ControllingPartyAffiliateID { get; set; }
		public int? InvestorGroup { get; set; }
		public bool IsPlaceholder { get; set; }
		public Guid AffiliateGUID { get; set; }
		public string ExternalKey { get; set; }

		#endregion

		public InvestorInformation()
		{
			InvOver = new List<InvestorOver>();
			Investors = new Dictionary<int, InvestorOver>();
			IsControlled = false;
			IsChild = false;
		}

		[Transaction]
		public void Load(Guid affiliateGUID, int capTableVersionId)
		{
			Load(null, affiliateGUID, capTableVersionId);
		}

		[Transaction]
		public void Load(int? curInvestorID, Guid? affiliateGUID, int capTableVersionId)
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nAffiliateID", curInvestorID);
			paramList.Add("@gAffiliateGUID", affiliateGUID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			DataTable dt = da.ReturnRecordset("spGetInvestorInformation", paramList);

			if (dt.Rows.Count > 0)
			{
				BuildFromDataRow(dt.Rows[0]);
			}

			// Load over
			paramList.Clear();
			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nAffiliateID", AffiliateID);

			dt = da.ReturnRecordset("spGetControlledParties", paramList);

			if (dt.Rows.Count > 0)
			{
				foreach (DataRow row in dt.Rows)
				{
					InvOver.Add(new InvestorOver(row));
				}
				IsControlling = true;
			}
			else
				IsControlling = false;
		}

		[Transaction]
		public void Save(Guid userId, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			bool createInvestor = (AffiliateID.GetValueOrDefault(0) == 0);

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@naffiliateID", AffiliateID);

			if (!String.IsNullOrEmpty(InvestorFirstName))
				paramList.Add("@sFirstName", InvestorFirstName);

			if (!String.IsNullOrEmpty(InvestorLastName))
				paramList.Add("@sLastName", InvestorLastName);

			if (!String.IsNullOrEmpty(InvestorMiddleName))
				paramList.Add("@sMiddleName", InvestorMiddleName);

			if (!String.IsNullOrEmpty(InvestorSuffix))
				paramList.Add("@sSuffix", InvestorSuffix);

			if (!String.IsNullOrEmpty(InvestorLegalName))
				paramList.Add("@sEntityName", InvestorLegalName);

			if (!String.IsNullOrEmpty(ExternalKey))
				paramList.Add("@sExternalKey", ExternalKey);

			if (!String.IsNullOrEmpty(InvestorSSN))
			{
				paramList.Add("@sTaxID", InvestorSSN);
				paramList.Add("@nTaxIDType", TaxTypeID);
			}

			if (InvestorGroup.GetValueOrDefault(0) > 0)
				paramList.Add("@nAffiliateGroupID", InvestorGroup.Value);

			if (InvestorSubgroup > 0)
				paramList.Add("@nAffiliateSubgroupID", InvestorSubgroup);

			if (IsEmployee)
			{
				paramList.Add("@dtHireDate", EmployeeHireDate);
				paramList.Add("@nEmploymentGroupID", EmployeeGroup);

				if (EmployeeTitle != "")
					paramList.Add("@sTitle", EmployeeTitle);
			}
			if (CompanyName != "")
				paramList.Add("@sCompanyName", CompanyName);

			if (CompanyContact != "")
				paramList.Add("@sCompanyContact", CompanyContact);

			if (Street1 != "")
				paramList.Add("@sStreet1", Street1);

			if (Street2 != "")
				paramList.Add("@sStreet2", Street2);

			if (City != "")
				paramList.Add("@sCity", City);

			paramList.Add("@nStateID", State);

			if (ZipCode != "")
			{
				paramList.Add("@sPostalCode", ZipCode);
				if (ZipCode4 != "")
					paramList.Add("@sPostalCodeAddOn", ZipCode4);
			}

			if (Country != "")
				paramList.Add("@sCountry", Country);

			if (HomePhone1 != "")
				paramList.Add("@sPrimaryHomeNumber", HomePhone1);

			if (HomePhone2 != "")
				paramList.Add("@sSecondaryHomeNumber", HomePhone2);

			if (WorkPhone != "")
				paramList.Add("@sWorkNumber", WorkPhone);
			if (WorkExt != "")
				paramList.Add("@sWorkNumberExt", WorkExt);
			if (Fax != "")
				paramList.Add("@sFaxNumber", Fax);
			if (MobilePhone != "")
				paramList.Add("@sMobileNumber", MobilePhone);
			if (Email != "")
				paramList.Add("@sEMailAddress", Email);

			if (SecondaryEmail != "")
				paramList.Add("@sSecondaryEMailAddress", SecondaryEmail);

			paramList.Add("@nAddressID", AddressID);

			if (InvestorID != "")
				paramList.Add("@sInvestorID", InvestorID);

			if (Notes != "")
				paramList.Add("@sNotes", Notes);

			if (IsEmployee)
				paramList.Add("@bIsEmployee", IsEmployee);

			paramList.Add("@bIsPlaceholder", IsPlaceholder);
			paramList.Add("@capTableVersionId", capTableVersionId);

			AffiliateID = dt.ExecuteQuery("spEditInvestorInformation", paramList, true);

			// Save Overs
			paramList.Clear();
			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nAffiliateID", AffiliateID);
			dt.ExecuteQuery("spDeleteControlledParties", paramList, false);

			if (IsControlling)
			{
				foreach (InvestorOver io in InvOver)
				{
					if (!io.MarkedForDelete)
					{
						paramList.Clear();
						paramList.Add("@nClientID", ClientID);
						paramList.Add("@nAffiliateID", AffiliateID);
						paramList.Add("@nControlledPartyID", io.AffiliateID);
						paramList.Add("@capTableVersionId", capTableVersionId);

						dt.ExecuteQuery("spEditControlledParties", paramList, false);
					}
				}
			}

			if (createInvestor)
			{
				EventLogItem eventItem = new EventLogItem("INVESTOR_ADD", ClientID, userId);
				string name = string.Empty;
				if (!string.IsNullOrEmpty(InvestorLegalName))
					eventItem.EventDetails.Add("CLIENT_AFF_NAME", InvestorLegalName);
				else
					eventItem.EventDetails.Add("CLIENT_AFF_NAME", InvestorLastName + ", " + InvestorFirstName);
				EventLogs.LogEvent(eventItem);
			}
		}

		[Transaction]
		public void Delete(int clientID, int affiliateID, Guid guidUser, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientID);
			paramList.Add("@nAffiliateID", affiliateID);
			paramList.Add("@gUserID", guidUser);
			paramList.Add("@capTableVersionId", capTableVersionId);
			dt.ExecuteQuery("spDeleteInvestorInformation", paramList, false);
		}

		[Transaction]
		public void LoadInvestors(int capTableVersionId)
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", ClientID);
			paramList.Add("@capTableVersionId", capTableVersionId);
			DataTable dt = da.ReturnRecordset("spGetInvestorInformation", paramList);

			Investors.Clear();

			foreach (DataRow row in dt.Rows)
			{
				Investors.Add(Convert.ToInt32(row["affiliateID"]),
								new InvestorOver(row["InvestorName"].ToString(),
													row["AffiliateGroupName"].ToString(),
													row["string_TaxID"].ToString(),
													Convert.ToInt32(row["affiliateID"]),
													Convert.ToInt32(row["investorGroupID"]),
													row["AffiliateSubGroupName"].ToString(),
													Convert.ToInt32(row["affiliateSubgroupID"])));
			}
		}

		[Transaction]
		public void AddOver(int curAffiliateID, InvestorOver investor)
		{
			foreach (InvestorOver curOver in InvOver)
			{
				if (curOver.AffiliateID == curAffiliateID)
					return;
			}

			if (curAffiliateID != AffiliateID)
			{
				InvOver.Add(new InvestorOver(investor.InvestorName, investor.InvestorGroup, investor.InvestorTaxID,
					curAffiliateID, investor.InvestorGroupID, investor.InvestorSubgroup, investor.InvestorSubgroupID));
			}
		}

		[Transaction]
		public void DeleteOver(int affiliateID)
		{
			foreach (InvestorOver curOver in InvOver)
			{
				if (curOver.AffiliateID == affiliateID)
				{
					curOver.MarkedForDelete = true;
					break;
				}
			}
		}

		[Transaction]
		public List<InvestorOver> GetDisplayList()
		{
			List<InvestorOver> curList = new List<InvestorOver>();

			for (int i = 0; i < InvOver.Count; i++)
			{
				if (!InvOver[i].MarkedForDelete)
				{
					curList.Add(InvOver[i]);
				}
			}

			return curList;
		}

		[Transaction]
		public static bool IsInvestorIDUnique(int clientID, string investorID, int? affiliateID, int capTableVersionId)
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", clientID);
			paramList.Add("@sInvestorID", investorID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			if (affiliateID != null)
			{
				paramList.Add("@nAffiliateID", affiliateID);
			}

			return Convert.ToBoolean(da.ExecuteQuery("spCheckDuplicateInvestorID", paramList, true));
		}

		[Transaction]
		public static int GetPlaceholderInvestorId(int clientId, int capTableVersionId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			paramList.Add("@capTableVersionId", capTableVersionId);
			return (new DataAccess()).ExecuteQuery("spGetClientPlaceholderInvestorId", paramList, true);
		} //GetPlaceholderInvestorId

		[Transaction]
		public static int GetAffiliateClientId(Guid affiliateGuid)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@gAffiliateGuid", affiliateGuid);
			return (new DataAccess()).ExecuteQuery("spGetAffiliateClientId", paramList, true);
		} //GetAffiliateClientId

		[Transaction]
		public static int GetEmploymentGroupForEquityEdge(int clientID)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientID);
			return (new DataAccess()).ExecuteQuery("spGetEquityEdgeEmploymentGroup", paramList, true);
		}

		[Transaction]
		public static string GetAffiliateName(int clientId, int affiliateId)
		{
			if (clientId == 0 || affiliateId == 0)
				return string.Empty;

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			paramList.Add("@nAffiliateID", affiliateId);
			using (DataTable dt = (new DataAccess()).ReturnRecordset("spGetInvestorName", paramList))
			{
				if (dt != null && dt.Rows.Count > 0 && !dt.Rows[0].IsNull("InvestorName"))
					return dt.Rows[0]["InvestorName"].ToString();
				else
					return string.Empty;
			} //using DataTable
		} //GetAffiliateName

		/// <summary>
		/// Returns the affiliate that matches by name (entity name Or first name and last name) for a given
		/// client.  If more than 1 affiliate is found, no data will be returned.
		/// </summary>
		/// <returns></returns>
		[Transaction]
		public static int? GetAffiliateIdByName(int clientId, string entityName, string firstName, string lastName, int capTableVersionId)
		{
			Dictionary<string, object> paramList = BuildParentInvestorCheckParams(clientId, entityName, firstName, lastName, capTableVersionId);

			int id = (new DataAccess()).ExecuteQuery("spGetInvestorIdByName", paramList, true);
			if (id == 0)
				return null;
			else
				return id;
		} //GetAffiliateIdByName

		[Transaction]
		public static int GetInvestorCreateFlag(int clientId, int childClientId, string entityName, string firstName, string lastName, int capTableVersionId)
		{
			Dictionary<string, object> paramList = BuildParentInvestorCheckParams(clientId, entityName, firstName, lastName, capTableVersionId);
			paramList.Add("@nChildClientID", childClientId);

			return (new DataAccess()).ExecuteQuery("spGetParentInvestorCreateFlag", paramList, true);
		}

		[Trace]
		private static Dictionary<string, object> BuildParentInvestorCheckParams(int clientId, string entityName, string firstName, string lastName, int capTableVersionId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			paramList.Add("@capTableVersionId", capTableVersionId);

			if (!string.IsNullOrEmpty(entityName))
				paramList.Add("@sEntityName", entityName.Trim());
			else
			{
				paramList.Add("@sFirstName", firstName.Trim());
				paramList.Add("@sLastName", lastName.Trim());
			}
			return paramList;
		} //BuildParentInvestorCheckParams

		[Transaction]
		public void BuildFromDataRow(DataRow row)
		{
			AffiliateGUID = new Guid(row["affiliateGUID"].ToString());
			AffiliateID = Convert.ToInt32(row["affiliateID"]);

			InvestorFirstName = row["firstName"].ToString();
			InvestorLastName = row["lastName"].ToString();
			InvestorMiddleName = row["middleName"].ToString();
			InvestorSuffix = row["suffix"].ToString();
			InvestorLegalName = row["entityName"].ToString();

			InvestorSSN = row["taxID"].ToString();
			if (row["taxIDType"] != DBNull.Value)
				TaxTypeID = Convert.ToByte(row["taxIDType"]);

			InvestorSubgroup = Convert.ToInt32(row["investorGroupID"]);

			IsEmployee = (row["isEmployee"].ToString().ToLower() != "yes") ? false : true;

			//IsFormerEmployee is not available from investor import, so the column will not
			//be present in the table.  If that is the case, former employee is determined by the
			//same logic from spGetInvestorInformation - hireDate is not null and is <= the
			//current date.
			if (DataAccess.IsColumnAvailable(row, "isFormerEmployee", false))
			{
				IsFormerEmployee = (row["isFormerEmployee"].ToString().ToLower() == "yes") ? true : false;
			}
			else
			{
				IsFormerEmployee = (row["hireDate"] != DBNull.Value && Convert.ToDateTime(row["hireDate"]) <= DateTime.Now);
			}

			if (IsEmployee || IsFormerEmployee)
			{
				EmployeeHireDate = (row["hireDate"] != DBNull.Value) ? (DateTime?)Convert.ToDateTime(row["hireDate"]) : null;
				EmployeeGroup = Convert.ToInt32(row["employmentGroupID"]);
				EmployeeTitle = (row["title"] != DBNull.Value) ? row["title"].ToString() : "";
			}

			if (row["companyName"] != DBNull.Value)
				CompanyName = row["companyName"].ToString();

			if (row["companyContact"] != DBNull.Value)
				CompanyContact = row["companyContact"].ToString();

			Street1 = row["street1"].ToString();

			if (row["street2"] != DBNull.Value)
				Street2 = row["street2"].ToString();

			City = row["city"].ToString();

			if (row["stateID"] != DBNull.Value)
				State = (byte)row["stateID"];
			ZipCode = row["postalCodeOnly"].ToString();
			ZipCode4 = row["postalCodeAddOn"].ToString();
			Country = row["country"].ToString();

			if (row["workNumber"] != DBNull.Value)
				WorkPhone = row["workNumber"].ToString();

			if (!row.IsNull("workNumberExt"))
				WorkExt = row["workNumberExt"].ToString();

			if (row["faxNumber"] != DBNull.Value)
				Fax = row["faxNumber"].ToString();

			if (row["mobileNumber"] != DBNull.Value)
				MobilePhone = row["mobileNumber"].ToString();

			if (row["primaryHomePhone"] != DBNull.Value)
				HomePhone1 = row["primaryHomePhone"].ToString();

			if (row["secondaryHomePhone"] != DBNull.Value)
				HomePhone2 = row["secondaryHomePhone"].ToString();

			if (row["PrimaryEMail"] != DBNull.Value)
				Email = row["PrimaryEMail"].ToString();

			if (row["secondaryEmailAddress"] != DBNull.Value)
				SecondaryEmail = row["secondaryEmailAddress"].ToString();

			if (row["addressID"] != DBNull.Value)
				AddressID = Convert.ToInt32(row["addressID"]);

			InvestorName = row["InvestorName"].ToString();

			IsControlled = Convert.ToBoolean(row["isControlled"]);

			if (IsControlled)
				ControllingName = row["controllingName"].ToString();

			IsChild = Convert.ToBoolean(row["isChild"]);
			ParentAssociatesContactInfo = Convert.ToBoolean(row["parentAssociatesContactInfo"]);

			if (row["investorID"] != DBNull.Value)
				InvestorID = row["investorID"].ToString();

			Notes = row["notes"].ToString();

			if (row["ControllingPartyAffiliateID"] != DBNull.Value)
				ControllingPartyAffiliateID = Convert.ToInt32(row["ControllingPartyAffiliateID"]);

			if (!row.IsNull("affiliateGroupID"))
				InvestorGroup = Convert.ToInt32(row["affiliateGroupID"], CultureInfo.InvariantCulture);

			if (!row.IsNull("isPlaceholder"))
				IsPlaceholder = Convert.ToBoolean(row["isPlaceholder"], CultureInfo.InvariantCulture);
		}
	}

	// This object is used to return the result of a WebMethod call from the Modify Investor screen (AddModifyInv.aspx.cs)
	public class ControlledPartyInvestorInformation
	{
		public string CompanyName { get; set; }
		public string CompanyContact { get; set; }
		public string Street1 { get; set; }
		public string Street2 { get; set; }
		public string City { get; set; }
		public byte State { get; set; }
		public string ZipCode { get; set; }
		public string ZipCode4 { get; set; }
		public string Country { get; set; }
		public string HomePhone1 { get; set; }
		public string HomePhone2 { get; set; }
		public string WorkPhone { get; set; }
		public string WorkExt { get; set; }
		public string MobilePhone { get; set; }
		public string Fax { get; set; }
		public string Email { get; set; }
		public string SecondaryEmail { get; set; }

		[Transaction]
		public void LoadInformation(int clientID, int controlledPartyAffiliateID, int capTableVersionId)
		{
			InvestorInformation ii = new InvestorInformation();
			ii.ClientID = clientID;
			ii.Load(controlledPartyAffiliateID, null, capTableVersionId);

			CompanyName = ii.CompanyName;
			CompanyContact = ii.CompanyContact;
			Street1 = ii.Street1;
			Street2 = ii.Street2;
			City = ii.City;
			State = ii.State;
			ZipCode = ii.ZipCode;
			ZipCode4 = ii.ZipCode4;
			Country = ii.Country;
			HomePhone1 = ii.HomePhone1;
			HomePhone2 = ii.HomePhone2;
			WorkPhone = ii.WorkPhone;
			WorkExt = ii.WorkExt;
			MobilePhone = ii.MobilePhone;
			Fax = ii.Fax;
			Email = ii.Email;
			SecondaryEmail = ii.SecondaryEmail;
		}
	}
}
