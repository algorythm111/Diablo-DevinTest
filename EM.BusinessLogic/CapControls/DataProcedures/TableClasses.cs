using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.ClientData
{
	public class SeriesIssueInclusionDatesTable
	{
		public string IssueID { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public SeriesIssueStatus SeriesIssueStatusID { get; set; }
		public decimal UnitsExercised { get; set; }

		[Transaction]
		public SeriesIssueInclusionDatesTable Clone()
		{
			return new SeriesIssueInclusionDatesTable()
			{
				IssueID = this.IssueID,
				StartDate = this.StartDate,
				EndDate = this.EndDate,
				SeriesIssueStatusID = this.SeriesIssueStatusID,
				UnitsExercised = this.UnitsExercised
			};
		}

		[Transaction]
		public override string ToString()
		{
			string d9 = Utility.DecimalFormat(9);
			string format = Utility.BuildFormatString(5, new SpecialFormat(4, d9));
			return string.Format(format, IssueID, StartDate, EndDate, (int)SeriesIssueStatusID, UnitsExercised);
		}
	}
	public class CallProvisionTable
	{
		public string SecuritySeriesID { get; set; }   // 0
		public bool IsMandatoryCall { get; set; }   // 1
		public decimal CallPrice { get; set; }  // 2

		[Transaction]
		public static CallProvisionTable FromDataRow(DataRow row)
		{
			return new CallProvisionTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				IsMandatoryCall = DataAccess.IfDbNull<bool>(row["isMandatoryCall"]),
				CallPrice = DataAccess.IfDbNull<decimal>(row["callPrice"])
			};
		}

		[Transaction]
		public CallProvisionTable Clone()
		{
			return new CallProvisionTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				IsMandatoryCall = this.IsMandatoryCall,
				CallPrice = this.CallPrice
			};
		}

		[Transaction]
		public static List<CallProvisionTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => CallProvisionTable.FromDataRow(r)).ToList();
		}

		[Transaction]
		public static DataTable ToTable(List<CallProvisionTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("isMandatoryCall", typeof(bool));
			table.Columns.Add("callPrice", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.IsMandatoryCall, l.CallPrice));
			return table;
		}

		[Transaction]
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 2 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(3, formatList);
			return string.Format(format,
				SecuritySeriesID, IsMandatoryCall, CallPrice);
		}
	}
	public class CarveOutAllocationTable
	{
		public string SecuritySeriesID { get; set; }   // 0
		public int AllocationID { get; set; }   // 1
		public int AffiliateID { get; set; }    // 2
		public decimal Allocation { get; set; } // 3

		[Transaction]
		public static CarveOutAllocationTable FromDataRow(DataRow row)
		{
			return new CarveOutAllocationTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				AllocationID = DataAccess.IfDbNull<int>(row["allocationID"]),
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				Allocation = DataAccess.IfDbNull<decimal>(row["allocation"])
			};
		}

		[Transaction]
		public CarveOutAllocationTable Clone()
		{
			return new CarveOutAllocationTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				AllocationID = this.AllocationID,
				AffiliateID = this.AffiliateID,
				Allocation = this.Allocation
			};
		}

		[Transaction]
		public static List<CarveOutAllocationTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => CarveOutAllocationTable.FromDataRow(r)).ToList();
		}

		[Transaction]
		public static DataTable ToTable(List<CarveOutAllocationTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("allocationID", typeof(int));
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("allocation", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.AllocationID, l.AffiliateID, l.Allocation));
			return table;
		}

		[Transaction]
		public override string ToString()
		{

			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 3 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(4, formatList);
			return string.Format(format,
				SecuritySeriesID, AllocationID, AffiliateID, Allocation);
		}
	}
	public class CarveoutRangesTable
	{
		public string SecuritySeriesID { get; set; }   // 0
													   //public short Ordinal { get; set; }  // 1
		public decimal StartV { get; set; } // 2
		public decimal COValue { get; set; }    // 3
		public decimal? EndV { get; set; }  // 4

		[Transaction]
		public static CarveoutRangesTable FromDataRow(DataRow row)
		{
			return new CarveoutRangesTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				//Ordinal = DataAccess.IfDbNull<short>(row["ordinal"]),
				StartV = DataAccess.IfDbNull<decimal>(row["StartV"]),
				COValue = DataAccess.IfDbNull<decimal>(row["COValue"]),
				EndV = DataAccess.IfDbNull<decimal?>(row["EndV"])
			};
		}

		[Transaction]
		public CarveoutRangesTable Clone()
		{
			return new CarveoutRangesTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				//Ordinal = this.Ordinal,
				StartV = this.StartV,
				COValue = this.COValue,
				EndV = this.EndV
			};
		}

		[Transaction]
		public static List<CarveoutRangesTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => CarveoutRangesTable.FromDataRow(r)).ToList();
		}

		[Transaction]
		public static DataTable ToTable(List<CarveoutRangesTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			//table.Columns.Add("ordinal", typeof(short));
			table.Columns.Add("StartV", typeof(decimal));
			table.Columns.Add("COValue", typeof(decimal));
			table.Columns.Add("EndV", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID/*, l.Ordinal*/, l.StartV, l.COValue, l.EndV));
			return table;
		}

		[Transaction]
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 2, 3, 4 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(5, formatList);
			return string.Format(format,
				SecuritySeriesID/*, Ordinal*/, StartV, COValue, EndV);
		}
	}
	public class CertificateIssueTable
	{
		public string IssueID { get; set; }
		public string TaxID { get; set; }
		public string LegalName { get; set; }
		public decimal? CostBasis { get; set; }
		public bool IsRestricted { get; set; }
		public DateTime? OriginalIssueDate { get; set; }
        public string AwardType { get; set; }

        [Transaction]
		public CertificateIssueTable Clone()
		{
			return new CertificateIssueTable()
			{
				IssueID = this.IssueID,
				TaxID = this.TaxID,
				LegalName = this.LegalName,
				CostBasis = this.CostBasis,
				IsRestricted = this.IsRestricted,
				OriginalIssueDate = this.OriginalIssueDate,
				AwardType = this.AwardType
			};
		}

		[Transaction]
		public static CertificateIssueTable FromDataRow(DataRow row)
		{
			return new CertificateIssueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				TaxID = DataAccess.IfDbNull<string>(row["taxID"]),
				LegalName = DataAccess.IfDbNull<string>(row["legalName"]),
				CostBasis = DataAccess.IfDbNull<decimal?>(row["costBasis"]),
				IsRestricted = DataAccess.IfDbNull<bool>(row["isRestricted"]),
				OriginalIssueDate = DataAccess.IfDbNull<DateTime?>(row["originalIssueDate"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"]),
			};
		}

		[Transaction]
		public static List<CertificateIssueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => CertificateIssueTable.FromDataRow(r)).ToList();
		}

		[Transaction]
		public static DataTable ToTable(List<CertificateIssueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("taxID", typeof(string));
			table.Columns.Add("legalName", typeof(string));
			table.Columns.Add("costBasis", typeof(decimal));
			table.Columns.Add("isRestricted", typeof(bool));
			table.Columns.Add("originalIssueDate", typeof(DateTime));
			table.Columns.Add("awardType", typeof(string));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.TaxID, l.LegalName, l.CostBasis, l.IsRestricted, l.OriginalIssueDate, l.AwardType));
			return table;
		}

		[Transaction]
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(6, new SpecialFormat(3, d12));
			return string.Format(format, IssueID, TaxID, LegalName, CostBasis, IsRestricted, OriginalIssueDate, AwardType);
		}
	}
	public class ClientTable
	{
		public string Name { get; set; }
		public string LegalName { get; set; }
		//public DateTime Since { get; set; }
		//public int ClientStatusID { get; set; }
		//public byte ClientTypeID { get; set; }
		//public string Jurisdiction { get; set; }
		//public string EIN { get; set; }
		//public DateTime? DateFormed { get; set; }
		public byte LegalTypeID { get; set; }
		public decimal TotalOptionsAuthorized { get; set; }
		//public string CompanyContact { get; set; }
		//public Guid ClientGuid { get; set; }
		public bool TrackAuthorizedOverTime { get; set; }
		//public byte? InstallRestrictionLevelId { get; set; }
		//public byte? InstallLevelId { get; set; }
		//public Guid? CreatedBy { get; set; }
		//public bool? CreatedByIsInternal { get; set; }
		//public int? InboundLogisticsTypeID { get; set; }
		//public DateTime? CapTableLastUpdate { get; set; }
		//public DateTime? InactiveDate { get; set; }
		//public DateTime? RebillOverrideDate { get; set; }

		[Transaction]
		public static ClientTable FromDataRow(DataRow row)
		{
			return new ClientTable()
			{
				Name = DataAccess.IfDbNull<string>(row["name"]),
				LegalName = DataAccess.IfDbNull<string>(row["legalName"]),
				//Since = DataAccess.IfDbNull<DateTime>(row["since"]),
				//ClientStatusID = DataAccess.IfDbNull<int>(row["ClientStatusID"]),
				//ClientTypeID = DataAccess.IfDbNull<byte>(row["clientTypeID"]),
				//Jurisdiction = DataAccess.IfDbNull<string>(row["jurisdiction"]),
				//EIN = DataAccess.IfDbNull<string>(row["EIN"]),
				//DateFormed = DataAccess.IfDbNull<DateTime?>(row["dateFormed"]),
				LegalTypeID = DataAccess.IfDbNull<byte>(row["legalTypeID"]),
				TotalOptionsAuthorized = DataAccess.IfDbNull<decimal>(row["totalOptionsAuthorized"]),
				//CompanyContact = DataAccess.IfDbNull<string>(row["companyContact"]),
				//ClientGuid = DataAccess.IfDbNull<Guid>(row["clientGuid"]),
				TrackAuthorizedOverTime = DataAccess.IfDbNull<bool>(row["trackAuthorizedOverTime"]),
				//InstallRestrictionLevelId = DataAccess.IfDbNull<byte?>(row["installRestrictionLevelId"]),
				//InstallLevelId = DataAccess.IfDbNull<byte?>(row["installLevelId"]),
				//CreatedBy = DataAccess.IfDbNull<Guid?>(row["createdBy"]),
				//CreatedByIsInternal = DataAccess.IfDbNull<bool?>(row["createdByIsInternal"]),
				//InboundLogisticsTypeID = DataAccess.IfDbNull<int?>(row["inboundLogisticsTypeID"]),
				//CapTableLastUpdate = DataAccess.IfDbNull<DateTime?>(row["capTableLastUpdate"]),
				//InactiveDate = DataAccess.IfDbNull<DateTime?>(row["inactiveDate"]),
				//RebillOverrideDate = DataAccess.IfDbNull<DateTime?>(row["rebillOverrideDate"])
			};
		}

		[Transaction]
		public static List<ClientTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientTable.FromDataRow(r)).ToList();
		}

		[Transaction]
		public static DataTable ToTable(List<ClientTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("name", typeof(string));
			table.Columns.Add("legalName", typeof(string));
			//table.Columns.Add("since", typeof(DateTime));
			//table.Columns.Add("ClientStatusID", typeof(int));
			//table.Columns.Add("clientTypeID", typeof(byte));
			//table.Columns.Add("jurisdiction", typeof(string));
			//table.Columns.Add("EIN", typeof(string));
			//table.Columns.Add("dateFormed", typeof(DateTime));
			table.Columns.Add("legalTypeID", typeof(byte));
			table.Columns.Add("totalOptionsAuthorized", typeof(decimal));
			//table.Columns.Add("companyContact", typeof(string));
			//table.Columns.Add("clientGuid", typeof(Guid));
			table.Columns.Add("trackAuthorizedOverTime", typeof(bool));
			//table.Columns.Add("installRestrictionLevelId", typeof(byte));
			//table.Columns.Add("installLevelId", typeof(byte));
			//table.Columns.Add("createdBy", typeof(Guid));
			//table.Columns.Add("createdByIsInternal", typeof(bool));
			//table.Columns.Add("inboundLogisticsTypeID", typeof(int));
			//table.Columns.Add("capTableLastUpdate", typeof(DateTime));
			//table.Columns.Add("inactiveDate", typeof(DateTime));
			//table.Columns.Add("rebillOverrideDate", typeof(DateTime));
			list.ForEach(l => table.Rows.Add(l.Name, l.LegalName, /*l.Since, l.ClientStatusID, l.ClientTypeID, l.Jurisdiction, l.EIN, l.DateFormed,*/ l.LegalTypeID, l.TotalOptionsAuthorized,/* l.CompanyContact, l.ClientGuid,*/ l.TrackAuthorizedOverTime/*, l.InstallRestrictionLevelId, l.InstallLevelId, l.CreatedBy,l.CreatedByIsInternal, l.InboundLogisticsTypeID, l.CapTableLastUpdate, l.InactiveDate, l.RebillOverrideDate*/ ));
			return table;
		}
	}
	public class ClientAffiliateTable
	{
		public int AffiliateID { get; set; }
		public DateTime Created { get; set; }
		public string TaxIdentification { get; set; }
		public int AffiliateSubgroupID { get; set; }
		public byte? TaxIDType { get; set; }
		public string FirstName { get; set; }
		public string MiddleName { get; set; }
		public string LastName { get; set; }
		public string EntityName { get; set; }
		public string Suffix { get; set; }
		public Guid? AttachmentGroupID { get; set; }
		public string InvestorID { get; set; }
		public Guid AffiliateGUID { get; set; }
		public string Notes { get; set; }
		public int? AffiliateGroupID { get; set; }
		public bool IsPlaceholder { get; set; }
		public string ExternalKey { get; set; }

		[Transaction]
		public static ClientAffiliateTable FromDataRow(DataRow row)
		{
			return new ClientAffiliateTable()
			{
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				Created = DataAccess.IfDbNull<DateTime>(row["created"]),
				TaxIdentification = DataAccess.IfDbNull<string>(row["taxIdentification"]),
				AffiliateSubgroupID = DataAccess.IfDbNull<int>(row["affiliateSubgroupID"]),
				TaxIDType = DataAccess.IfDbNull<byte?>(row["taxIDType"]),
				FirstName = DataAccess.IfDbNull<string>(row["firstName"]),
				MiddleName = DataAccess.IfDbNull<string>(row["middleName"]),
				LastName = DataAccess.IfDbNull<string>(row["lastName"]),
				EntityName = DataAccess.IfDbNull<string>(row["entityName"]),
				Suffix = DataAccess.IfDbNull<string>(row["suffix"]),
				AttachmentGroupID = DataAccess.IfDbNull<Guid?>(row["AttachmentGroupID"]),
				InvestorID = DataAccess.IfDbNull<string>(row["investorID"]),
				AffiliateGUID = DataAccess.IfDbNull<Guid>(row["affiliateGUID"]),
				Notes = DataAccess.IfDbNull<string>(row["notes"]),
				AffiliateGroupID = DataAccess.IfDbNull<int?>(row["affiliateGroupID"]),
				IsPlaceholder = DataAccess.IfDbNull<bool>(row["isPlaceholder"]),
				ExternalKey = DataAccess.IfDbNull<string>(row["ExternalKey"])
			};
		}
		public static List<ClientAffiliateTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientAffiliateTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientAffiliateTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("created", typeof(DateTime));
			table.Columns.Add("taxIdentification", typeof(string));
			table.Columns.Add("affiliateSubgroupID", typeof(int));
			table.Columns.Add("taxIDType", typeof(byte));
			table.Columns.Add("firstName", typeof(string));
			table.Columns.Add("middleName", typeof(string));
			table.Columns.Add("lastName", typeof(string));
			table.Columns.Add("entityName", typeof(string));
			table.Columns.Add("suffix", typeof(string));
			table.Columns.Add("AttachmentGroupID", typeof(Guid));
			table.Columns.Add("investorID", typeof(string));
			table.Columns.Add("affiliateGUID", typeof(Guid));
			table.Columns.Add("notes", typeof(string));
			table.Columns.Add("affiliateGroupID", typeof(int));
			table.Columns.Add("isPlaceholder", typeof(bool));
			table.Columns.Add("ExternalKey", typeof(string));
			list.ForEach(l => table.Rows.Add(l.AffiliateID, l.Created, l.TaxIdentification, l.AffiliateSubgroupID, l.TaxIDType, l.FirstName, l.MiddleName, l.LastName, l.EntityName, l.Suffix, l.AttachmentGroupID, l.InvestorID, l.AffiliateGUID, l.Notes, l.AffiliateGroupID, l.IsPlaceholder, l.ExternalKey));
			return table;
		}
	}
	public class ClientAttachmentsTable
	{
		public Guid AttachmentGroupID { get; set; }
		public static ClientAttachmentsTable FromDataRow(DataRow row)
		{
			return new ClientAttachmentsTable()
			{
				AttachmentGroupID = (Guid)row["AttachmentGroupID"]
			};
		}
		public ClientAttachmentsTable Clone()
		{
			return new ClientAttachmentsTable()
			{
				AttachmentGroupID = this.AttachmentGroupID
			};
		}
		public static List<ClientAttachmentsTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientAttachmentsTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientAttachmentsTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("AttachmentGroupID", typeof(Guid));
			list.ForEach(l => table.Rows.Add(l.AttachmentGroupID));
			return table;
		}
	}
	public class ClientAffiliateControllingPartyTable
	{
		public int AffiliateID { get; set; }
		public int ControlledPartyAffiliateID { get; set; }
		public static ClientAffiliateControllingPartyTable FromDataRow(DataRow row)
		{
			return new ClientAffiliateControllingPartyTable()
			{
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				ControlledPartyAffiliateID = DataAccess.IfDbNull<int>(row["controlledPartyAffiliateID"])
			};
		}
		public ClientAffiliateControllingPartyTable Clone()
		{
			return new ClientAffiliateControllingPartyTable()
			{
				AffiliateID = this.AffiliateID,
				ControlledPartyAffiliateID = this.ControlledPartyAffiliateID
			};
		}
		public static List<ClientAffiliateControllingPartyTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientAffiliateControllingPartyTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientAffiliateControllingPartyTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("controlledPartyAffiliateID", typeof(int));
			list.ForEach(l => table.Rows.Add(l.AffiliateID, l.ControlledPartyAffiliateID));
			return table;
		}
	}
	public class ClientAffiliateGroupTable
	{
		public int AffiliateGroupID { get; set; }
		public string Name { get; set; }
		public int Ordinal { get; set; }
		public byte GroupLevel { get; set; }
		public static ClientAffiliateGroupTable FromDataRow(DataRow row)
		{
			return new ClientAffiliateGroupTable()
			{
				AffiliateGroupID = DataAccess.IfDbNull<int>(row["affiliateGroupID"]),
				Name = DataAccess.IfDbNull<string>(row["name"]),
				Ordinal = DataAccess.IfDbNull<int>(row["ordinal"]),
				GroupLevel = DataAccess.IfDbNull<byte>(row["groupLevel"])
			};
		}
		public ClientAffiliateGroupTable Clone()
		{
			return new ClientAffiliateGroupTable()
			{
				AffiliateGroupID = this.AffiliateGroupID,
				Name = this.Name,
				Ordinal = this.Ordinal,
				GroupLevel = this.GroupLevel
			};
		}
		public static List<ClientAffiliateGroupTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientAffiliateGroupTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientAffiliateGroupTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("affiliateGroupID", typeof(int));
			table.Columns.Add("name", typeof(string));
			table.Columns.Add("ordinal", typeof(int));
			table.Columns.Add("groupLevel", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.AffiliateGroupID, l.Name, l.Ordinal, l.GroupLevel));
			return table;
		}
	}
	public class ClientAuthorizedSharesOverTimeTable
	{
		public DateTime AsOfDate { get; set; }
		public decimal OptionsAuthorized { get; set; }
		public string ReasonDescription { get; set; }
		public Guid UserId { get; set; }
		public DateTime ModifiedDate { get; set; }
		public static ClientAuthorizedSharesOverTimeTable FromDataRow(DataRow row)
		{
			return new ClientAuthorizedSharesOverTimeTable()
			{
				AsOfDate = DataAccess.IfDbNull<DateTime>(row["asOfDate"]),
				OptionsAuthorized = DataAccess.IfDbNull<decimal>(row["optionsAuthorized"]),
				ReasonDescription = DataAccess.IfDbNull<string>(row["reasonDescription"]),
				UserId = DataAccess.IfDbNull<Guid>(row["userId"]),
				ModifiedDate = DataAccess.IfDbNull<DateTime>(row["modifiedDate"])
			};
		}
		public ClientAuthorizedSharesOverTimeTable Clone()
		{
			return new ClientAuthorizedSharesOverTimeTable()
			{
				AsOfDate = this.AsOfDate,
				OptionsAuthorized = this.OptionsAuthorized,
				ReasonDescription = this.ReasonDescription,
				UserId = this.UserId,
				ModifiedDate = this.ModifiedDate
			};
		}
		public static List<ClientAuthorizedSharesOverTimeTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientAuthorizedSharesOverTimeTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientAuthorizedSharesOverTimeTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("asOfDate", typeof(DateTime));
			table.Columns.Add("optionsAuthorized", typeof(decimal));
			table.Columns.Add("reasonDescription", typeof(string));
			table.Columns.Add("userId", typeof(Guid));
			table.Columns.Add("modifiedDate", typeof(DateTime));
			list.ForEach(l => table.Rows.Add(l.AsOfDate, l.OptionsAuthorized, l.ReasonDescription, l.UserId, l.ModifiedDate));
			return table;
		}
	}
	public class ClientConfigurationTable
	{
		public bool SortBylastName { get; set; }
		public bool DisplayLastNameFirst { get; set; }
		public byte UnitDecimals { get; set; }
		public bool PercentOwnership { get; set; }
		public string CopyrightText { get; set; }
		public bool ShowCrossCompanyRpt { get; set; }
		public byte FinancialFrequencyId { get; set; }
		public string SiteSkin { get; set; }
		public bool? AllowSiteSkinUpdate { get; set; }
		public bool Track144StartDate { get; set; }
		public string BusinessDesc { get; set; }
		public static ClientConfigurationTable FromDataRow(DataRow row)
		{
			return new ClientConfigurationTable()
			{
				SortBylastName = DataAccess.IfDbNull<bool>(row["sortBylastName"]),
				DisplayLastNameFirst = DataAccess.IfDbNull<bool>(row["displayLastNameFirst"]),
				UnitDecimals = DataAccess.IfDbNull<byte>(row["unitDecimals"]),
				PercentOwnership = DataAccess.IfDbNull<bool>(row["percentOwnership"]),
				CopyrightText = DataAccess.IfDbNull<string>(row["copyrightText"]),
				ShowCrossCompanyRpt = DataAccess.IfDbNull<bool>(row["showCrossCompanyRpt"]),
				FinancialFrequencyId = DataAccess.IfDbNull<byte>(row["financialFrequencyId"]),
				SiteSkin = DataAccess.IfDbNull<string>(row["siteSkin"]),
				AllowSiteSkinUpdate = DataAccess.IfDbNull<bool?>(row["allowSiteSkinUpdate"]),
				Track144StartDate = DataAccess.IfDbNull<bool>(row["track144StartDate"]),
				BusinessDesc = DataAccess.IfDbNull<string>(row["businessDesc"])
			};
		}
		public static List<ClientConfigurationTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientConfigurationTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientConfigurationTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("sortBylastName", typeof(bool));
			table.Columns.Add("displayLastNameFirst", typeof(bool));
			table.Columns.Add("unitDecimals", typeof(byte));
			table.Columns.Add("percentOwnership", typeof(bool));
			table.Columns.Add("copyrightText", typeof(string));
			table.Columns.Add("showCrossCompanyRpt", typeof(bool));
			table.Columns.Add("financialFrequencyId", typeof(byte));
			table.Columns.Add("siteSkin", typeof(string));
			table.Columns.Add("allowSiteSkinUpdate", typeof(bool));
			table.Columns.Add("track144StartDate", typeof(bool));
			table.Columns.Add("businessDesc", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SortBylastName, l.DisplayLastNameFirst, l.UnitDecimals, l.PercentOwnership, l.CopyrightText, l.ShowCrossCompanyRpt, l.FinancialFrequencyId, l.SiteSkin, l.AllowSiteSkinUpdate, l.Track144StartDate, l.BusinessDesc));
			return table;
		}
	}
	public class ClientOutcomeScenarioTable
	{
		public int ScenarioID { get; set; }
		public string ScenarioDescription { get; set; }
		//public Guid CreatedBy { get; set; }
		//public DateTime DateCreated { get; set; }
		//public Guid LastModifiedBy { get; set; }
		//public DateTime DateLastModified { get; set; }
		public decimal EnterpriseValue { get; set; }
		public DateTime CloseDate { get; set; }
		//public Guid? AttachmentGroupID { get; set; }
		//public decimal? PoAuthorizedShares { get; set; }
		//public Guid ScenarioGUID { get; set; }
		//public int? UserGroupID { get; set; }
		public static ClientOutcomeScenarioTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				ScenarioDescription = DataAccess.IfDbNull<string>(row["scenarioDescription"]),
				//CreatedBy = DataAccess.IfDbNull<Guid>(row["createdBy"]),
				//DateCreated = DataAccess.IfDbNull<DateTime>(row["dateCreated"]),
				//LastModifiedBy = DataAccess.IfDbNull<Guid>(row["lastModifiedBy"]),
				//DateLastModified = DataAccess.IfDbNull<DateTime>(row["dateLastModified"]),
				EnterpriseValue = DataAccess.IfDbNull<decimal>(row["enterpriseValue"]),
				CloseDate = DataAccess.IfDbNull<DateTime>(row["closeDate"]),
				//AttachmentGroupID = DataAccess.IfDbNull<Guid?>(row["AttachmentGroupID"]),
				//PoAuthorizedShares = DataAccess.IfDbNull<decimal?>(row["poAuthorizedShares"]),
				//ScenarioGUID = DataAccess.IfDbNull<Guid>(row["scenarioGUID"]),
				//UserGroupID = DataAccess.IfDbNull<int?>(row["userGroupID"])
			};
		}
		public ClientOutcomeScenarioTable Clone()
		{
			return new ClientOutcomeScenarioTable()
			{
				ScenarioID = this.ScenarioID,
				ScenarioDescription = this.ScenarioDescription,
				//CreatedBy = this.CreatedBy,
				//DateCreated = this.DateCreated,
				//LastModifiedBy = this.LastModifiedBy,
				//DateLastModified = this.DateLastModified,
				EnterpriseValue = this.EnterpriseValue,
				CloseDate = this.CloseDate,
				//AttachmentGroupID = this.AttachmentGroupID,
				//PoAuthorizedShares = this.PoAuthorizedShares,
				//ScenarioGUID = this.ScenarioGUID,
				//UserGroupID = this.UserGroupID
			};
		}
		public static List<ClientOutcomeScenarioTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("scenarioDescription", typeof(string));
			//table.Columns.Add("createdBy", typeof(Guid));
			//table.Columns.Add("dateCreated", typeof(DateTime));
			//table.Columns.Add("lastModifiedBy", typeof(Guid));
			//table.Columns.Add("dateLastModified", typeof(DateTime));
			table.Columns.Add("enterpriseValue", typeof(decimal));
			table.Columns.Add("closeDate", typeof(DateTime));
			//table.Columns.Add("AttachmentGroupID", typeof(Guid));
			//table.Columns.Add("poAuthorizedShares", typeof(decimal));
			//table.Columns.Add("scenarioGUID", typeof(Guid));
			//table.Columns.Add("userGroupID", typeof(int));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.ScenarioDescription, /*l.CreatedBy, l.DateCreated, l.LastModifiedBy, l.DateLastModified,*/ l.EnterpriseValue, l.CloseDate/*, l.AttachmentGroupID, l.PoAuthorizedShares, l.ScenarioGUID, l.UserGroupID*/));
			return table;
		}
	}
	public class ClientOutcomeScenarioOverrideTable
	{
		public int ScenarioID { get; set; }
		public string OrgSecuritySeriesID { get; set; }
		public string OvrSecuritySeriesID { get; set; }
		public static ClientOutcomeScenarioOverrideTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioOverrideTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				OrgSecuritySeriesID = DataAccess.IfDbNull<string>(row["orgSecuritySeriesID"]),
				OvrSecuritySeriesID = DataAccess.IfDbNull<string>(row["ovrSecuritySeriesID"])
			};
		}
		public static List<ClientOutcomeScenarioOverrideTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioOverrideTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioOverrideTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("orgSecuritySeriesID", typeof(int));
			table.Columns.Add("ovrSecuritySeriesID", typeof(int));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.OrgSecuritySeriesID, l.OvrSecuritySeriesID));
			return table;
		}
	}
	public class ClientOutcomeScenarioScheduleTable
	{
		public int ScenarioID { get; set; }
		public string OvrSecuritySeriesID { get; set; }
		public string OvrScheduleID { get; set; }
		public string OrgSecuritySeriesID { get; set; }
		public string OrgScheduleID { get; set; }
		public bool Ignore { get; set; }
		public static ClientOutcomeScenarioScheduleTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioScheduleTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				OvrSecuritySeriesID = DataAccess.IfDbNull<string>(row["ovrSecuritySeriesID"]),
				OvrScheduleID = DataAccess.IfDbNull<string>(row["ovrScheduleID"]),
				OrgSecuritySeriesID = DataAccess.IfDbNull<string>(row["orgSecuritySeriesID"]),
				OrgScheduleID = DataAccess.IfDbNull<string>(row["orgScheduleID"]),
				Ignore = DataAccess.IfDbNull<bool>(row["ignore"])
			};
		}
		public static List<ClientOutcomeScenarioScheduleTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioScheduleTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioScheduleTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("ovrSecuritySeriesID", typeof(int));
			table.Columns.Add("ovrScheduleID", typeof(int));
			table.Columns.Add("orgSecuritySeriesID", typeof(int));
			table.Columns.Add("orgScheduleID", typeof(int));
			table.Columns.Add("ignore", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.OvrSecuritySeriesID, l.OvrScheduleID, l.OrgSecuritySeriesID, l.OrgScheduleID, l.Ignore));
			return table;
		}
	}
	public class ClientOutcomeScenarioSeriesTable
	{
		public int ScenarioID { get; set; }
		public string SecuritySeriesID { get; set; }
		public static ClientOutcomeScenarioSeriesTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioSeriesTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"])
			};
		}
		public static List<ClientOutcomeScenarioSeriesTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioSeriesTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioSeriesTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("securitySeriesID", typeof(string));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.SecuritySeriesID));
			return table;
		}
	}
	public class ClientScenarioAdjustmentsTable
	{
		public int ScenarioID { get; set; }
		public int AdjustmentID { get; set; }
		public string AdjustmentDescription { get; set; }
		public decimal Amount { get; set; }
		public bool IsPositive { get; set; }
		public static ClientScenarioAdjustmentsTable FromDataRow(DataRow row)
		{
			return new ClientScenarioAdjustmentsTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				AdjustmentID = DataAccess.IfDbNull<int>(row["adjustmentID"]),
				AdjustmentDescription = DataAccess.IfDbNull<string>(row["AdjustmentDescription"]),
				Amount = DataAccess.IfDbNull<decimal>(row["amount"]),
				IsPositive = DataAccess.IfDbNull<bool>(row["isPositive"])
			};
		}
		public static List<ClientScenarioAdjustmentsTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientScenarioAdjustmentsTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientScenarioAdjustmentsTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("adjustmentID", typeof(int));
			table.Columns.Add("AdjustmentDescription", typeof(string));
			table.Columns.Add("amount", typeof(decimal));
			table.Columns.Add("isPositive", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.AdjustmentID, l.AdjustmentDescription, l.Amount, l.IsPositive));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			var d12List = new int[] { 3 }
				.Select(id => new SpecialFormat(id, d12)).ToArray();
			string format = Utility.BuildFormatString(5, d12List);
			return string.Format(format, ScenarioID, AdjustmentID, AdjustmentDescription, Amount, IsPositive);
		}
	}

	//TODO:  Ramya - I commented the code in AllClientData that populates this table.  After testing if this is not needed, remove the below code referencing ClientUserTable
	public class ClientUserTable
	{
		public Guid UserID { get; set; }    // 0
		public bool AnonymizeData { get; set; } // 1
		public bool LoginComplete { get; set; } // 2
		public int RoleID { get; set; } // 3
		public Guid? CreatedBy { get; set; }    // 4
												//public string FirstName { get; set; }   // 5
												//public string LastName { get; set; }    // 6
		public bool InternalAdmin { get; set; } // 7
		public bool TrialUser { get; set; } // 9
		public bool? RestrictCompanies { get; set; }    // 10
		public static ClientUserTable FromDataRow(DataRow row)
		{
			return new ClientUserTable()
			{
				UserID = DataAccess.IfDbNull<Guid>(row["userID"]),
				AnonymizeData = DataAccess.IfDbNull<bool>(row["anonymizeData"]),
				LoginComplete = DataAccess.IfDbNull<bool>(row["LoginComplete"]),
				RoleID = DataAccess.IfDbNull<int>(row["RoleID"]),
				CreatedBy = DataAccess.IfDbNull<Guid?>(row["CreatedBy"]),
				//FirstName = DataAccess.IfDbNull<string>(row["firstName"]),
				//LastName = DataAccess.IfDbNull<string>(row["lastName"]),
				InternalAdmin = DataAccess.IfDbNull<bool>(row["internalAdmin"]),
				TrialUser = DataAccess.IfDbNull<bool>(row["trialUser"]),
				RestrictCompanies = DataAccess.IfDbNull<bool?>(row["restrictCompanies"])
			};
		}

		public ClientUserTable Clone()
		{
			return new ClientUserTable()
			{
				UserID = this.UserID,
				AnonymizeData = this.AnonymizeData,
				LoginComplete = this.LoginComplete,
				RoleID = this.RoleID,
				CreatedBy = this.CreatedBy,
				//FirstName = this.FirstName,
				//LastName = this.LastName,
				InternalAdmin = this.InternalAdmin,
				TrialUser = this.TrialUser,
				RestrictCompanies = this.RestrictCompanies
			};
		}
		public static List<ClientUserTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientUserTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientUserTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("userID", typeof(Guid));
			table.Columns.Add("anonymizeData", typeof(bool));
			table.Columns.Add("LoginComplete", typeof(bool));
			table.Columns.Add("RoleID", typeof(int));
			table.Columns.Add("CreatedBy", typeof(Guid));
			table.Columns.Add("firstName", typeof(string));
			table.Columns.Add("lastName", typeof(string));
			table.Columns.Add("internalAdmin", typeof(bool));
			table.Columns.Add("trialUser", typeof(bool));
			table.Columns.Add("restrictCompanies", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.UserID, l.AnonymizeData, l.LoginComplete, l.RoleID, l.CreatedBy, /*l.FirstName, l.LastName,*/ l.InternalAdmin, l.TrialUser, l.RestrictCompanies));
			return table;
		}
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(12);
			return string.Format(format,
				UserID, AnonymizeData, LoginComplete, RoleID, CreatedBy, /*FirstName, LastName, */InternalAdmin, TrialUser, RestrictCompanies);
		}
	}
	public class DebtTable
	{
		public string SecuritySeriesID { get; set; }
		public byte PaymentTypeID { get; set; }
		public byte CalcTypeID { get; set; }
		public decimal Principal { get; set; }
		public byte? FrequencyID { get; set; }
		public bool IsAmortized { get; set; }
		public string ConvertSeriesID { get; set; }
		public decimal? ConvertPPS { get; set; }
		public decimal? ConvertDiscount { get; set; }
		public bool? ConvertInterestCT { get; set; }
		public DateTime DefaultCommencementDate { get; set; }
		public byte DaysInYear { get; set; }
		public string DebtType { get; set; }
		public DebtTable Clone()
		{
			return new DebtTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				PaymentTypeID = this.PaymentTypeID,
				CalcTypeID = this.CalcTypeID,
				Principal = this.Principal,
				FrequencyID = this.FrequencyID,
				IsAmortized = this.IsAmortized,
				ConvertSeriesID = this.ConvertSeriesID,
				ConvertPPS = this.ConvertPPS,
				ConvertDiscount = this.ConvertDiscount,
				ConvertInterestCT = this.ConvertInterestCT,
				DefaultCommencementDate = this.DefaultCommencementDate,
				DaysInYear = this.DaysInYear,
				DebtType = this.DebtType
			};
		}
		public static DebtTable FromDataRow(DataRow row)
		{
			return new DebtTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				PaymentTypeID = DataAccess.IfDbNull<byte>(row["paymentTypeID"]),
				CalcTypeID = DataAccess.IfDbNull<byte>(row["calcTypeID"]),
				Principal = DataAccess.IfDbNull<decimal>(row["principal"]),
				FrequencyID = DataAccess.IfDbNull<byte?>(row["frequencyID"]),
				IsAmortized = DataAccess.IfDbNull<bool>(row["isAmortized"]),
				ConvertSeriesID = DataAccess.IfDbNull<string>(row["ConvertSeriesID"]),
				ConvertPPS = DataAccess.IfDbNull<decimal?>(row["ConvertPPS"]),
				ConvertDiscount = DataAccess.IfDbNull<decimal?>(row["ConvertDiscount"]),
				ConvertInterestCT = DataAccess.IfDbNull<bool?>(row["ConvertInterestCT"]),
				DefaultCommencementDate = DataAccess.IfDbNull<DateTime>(row["defaultCommencementDate"]),
				DaysInYear = DataAccess.IfDbNull<byte>(row["daysInYear"]),
				DebtType = DataAccess.IfDbNull<string>(row["debtType"])
			};
		}
		public static List<DebtTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => DebtTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<DebtTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("paymentTypeID", typeof(byte));
			table.Columns.Add("calcTypeID", typeof(byte));
			table.Columns.Add("principal", typeof(decimal));
			table.Columns.Add("frequencyID", typeof(byte));
			table.Columns.Add("isAmortized", typeof(bool));
			table.Columns.Add("ConvertSeriesID", typeof(int));
			table.Columns.Add("ConvertPPS", typeof(decimal));
			table.Columns.Add("ConvertDiscount", typeof(decimal));
			table.Columns.Add("ConvertInterestCT", typeof(bool));
			table.Columns.Add("defaultCommencementDate", typeof(DateTime));
			table.Columns.Add("daysInYear", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.PaymentTypeID, l.CalcTypeID, l.Principal, l.FrequencyID, l.IsAmortized, l.ConvertSeriesID, l.ConvertPPS, l.ConvertDiscount, l.ConvertInterestCT, l.DefaultCommencementDate, l.DaysInYear));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			var d12List = new int[] { 3, 7, 8 }
				.Select(id => new SpecialFormat(id, d12)).ToArray();
			string format = Utility.BuildFormatString(12, d12List);
			return string.Format(format,
				SecuritySeriesID, PaymentTypeID, CalcTypeID, Principal, FrequencyID, IsAmortized, ConvertSeriesID, ConvertPPS,
				ConvertDiscount, ConvertInterestCT, DefaultCommencementDate, DaysInYear);
		}
	}
	public class DebtIssueTable
	{
		public string IssueID { get; set; }
		public decimal? DebtIssued { get; set; }
		public string LegalName { get; set; }
		public DebtIssueTable Clone()
		{
			return new DebtIssueTable()
			{
				IssueID = this.IssueID,
				DebtIssued = this.DebtIssued,
				LegalName = this.LegalName
			};
		}
		public static DebtIssueTable FromDataRow(DataRow row)
		{
			return new DebtIssueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				DebtIssued = DataAccess.IfDbNull<decimal?>(row["debtIssued"]),
				LegalName = DataAccess.IfDbNull<string>(row["legalName"])
			};
		}
		public static List<DebtIssueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => DebtIssueTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<DebtIssueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("debtIssued", typeof(decimal));
			table.Columns.Add("legalName", typeof(string));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.DebtIssued, l.LegalName));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(3, new SpecialFormat(1, d12));
			return string.Format(format, IssueID, DebtIssued, LegalName);
		}
	}
	public class EmployeeTable
	{
		public int AffiliateID { get; set; }
		public int EmployeeNumber { get; set; }
		public string Title { get; set; }
		public string Position { get; set; }
		public DateTime? HireDate { get; set; }
		public DateTime? TerminationDate { get; set; }
		public int? TerminationID { get; set; }
		public int EmploymentGroupID { get; set; }
		public static EmployeeTable FromDataRow(DataRow row)
		{
			return new EmployeeTable()
			{
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				EmployeeNumber = DataAccess.IfDbNull<int>(row["employeeNumber"]),
				Title = DataAccess.IfDbNull<string>(row["title"]),
				Position = DataAccess.IfDbNull<string>(row["position"]),
				HireDate = DataAccess.IfDbNull<DateTime?>(row["hireDate"]),
				TerminationDate = DataAccess.IfDbNull<DateTime?>(row["terminationDate"]),
				TerminationID = DataAccess.IfDbNull<int?>(row["terminationID"]),
				EmploymentGroupID = DataAccess.IfDbNull<int>(row["employmentGroupID"])
			};
		}
		public static List<EmployeeTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => EmployeeTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<EmployeeTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("employeeNumber", typeof(int));
			table.Columns.Add("title", typeof(string));
			table.Columns.Add("position", typeof(string));
			table.Columns.Add("hireDate", typeof(DateTime));
			table.Columns.Add("terminationDate", typeof(DateTime));
			table.Columns.Add("terminationID", typeof(int));
			table.Columns.Add("employmentGroupID", typeof(int));
			list.ForEach(l => table.Rows.Add(l.AffiliateID, l.EmployeeNumber, l.Title, l.Position, l.HireDate, l.TerminationDate, l.TerminationID, l.EmploymentGroupID));
			return table;
		}
	}
	public class ExerciseTransferLedgerTable
	{
		public string OldIssueID { get; set; }
		public string TransactionID { get; set; }
		public string NewIssueID { get; set; }
		public decimal UnitsExercised { get; set; }
		public string ExternalKey { get; set; }
        public string AwardType { get; set; }
        public static ExerciseTransferLedgerTable FromDataRow(DataRow row)
		{
			return new ExerciseTransferLedgerTable()
			{
				OldIssueID = DataAccess.IfDbNull<string>(row["oldIssueID"]),
				TransactionID = DataAccess.IfDbNull<string>(row["transactionID"]),
				NewIssueID = DataAccess.IfDbNull<string>(row["newIssueID"]),
				UnitsExercised = DataAccess.IfDbNull<decimal>(row["unitsExercised"]),
				ExternalKey = DataAccess.IfDbNull<string>(row["externalKey"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])
			};
		}
		public static List<ExerciseTransferLedgerTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ExerciseTransferLedgerTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ExerciseTransferLedgerTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("oldIssueID", typeof(string));
			table.Columns.Add("transactionID", typeof(string));
			table.Columns.Add("newIssueID", typeof(int));
			table.Columns.Add("unitsExercised", typeof(decimal));
			table.Columns.Add("externalKey", typeof(string));
			table.Columns.Add("awardType", typeof(string));
			list.ForEach(l => table.Rows.Add(l.OldIssueID, l.TransactionID, l.NewIssueID, l.UnitsExercised, l.ExternalKey, l.AwardType));
			return table;
		}
	}
	public class GrantIssueTable
	{
		public string IssueID { get; set; }
		public DateTime? ExpirationDate { get; set; }
		public DateTime? TerminationDate { get; set; }
		public decimal? ExercisePrice { get; set; }
		public byte? OptionGrantTypeID { get; set; }
		public string AwardType { get; set; }
		public decimal? VestTriggerMultiple { get; set; }
		public decimal? PIUGrantPrice { get; set; }
		public GrantIssueTable Clone()
		{
			return new GrantIssueTable()
			{
				IssueID = this.IssueID,
				ExpirationDate = this.ExpirationDate,
				TerminationDate = this.TerminationDate,
				ExercisePrice = this.ExercisePrice,
				OptionGrantTypeID = this.OptionGrantTypeID,
				AwardType = this.AwardType,
				VestTriggerMultiple = this.VestTriggerMultiple,
				PIUGrantPrice = this.PIUGrantPrice
			};
		}
		public static GrantIssueTable FromDataRow(DataRow row)
		{
			return new GrantIssueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				ExpirationDate = DataAccess.IfDbNull<DateTime?>(row["expirationDate"]),
				ExercisePrice = DataAccess.IfDbNull<decimal?>(row["exercisePrice"]),
				TerminationDate = DataAccess.IfDbNull<DateTime?>(row["terminationDate"]),
				OptionGrantTypeID = DataAccess.IfDbNull<byte?>(row["optionGrantTypeID"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"]),
				VestTriggerMultiple = DataAccess.IfDbNull<decimal?>(row["vestTriggerMultiple"]),
				PIUGrantPrice = DataAccess.IfDbNull<decimal?>(row["piuGrantPrice"])
			};
		}
		public static List<GrantIssueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => GrantIssueTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<GrantIssueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("expirationDate", typeof(DateTime));
			table.Columns.Add("exercisePrice", typeof(decimal));
			table.Columns.Add("terminationDate", typeof(DateTime));
			table.Columns.Add("optionGrantTypeID", typeof(byte));
			table.Columns.Add("awardType", typeof(string));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.ExpirationDate, l.ExercisePrice, l.TerminationDate, l.OptionGrantTypeID, l.AwardType));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(5, new SpecialFormat(2, d12));
			return string.Format(format, IssueID, ExpirationDate, TerminationDate, ExercisePrice, OptionGrantTypeID, AwardType);
		}
	}
	public class MembershipUsersTable
	{
		public Guid ApplicationId { get; set; } // 0
		public Guid UserId { get; set; }    // 1
		public string UserName { get; set; }    // 2
		public string MobileAlias { get; set; } // 3
		public bool IsAnonymous { get; set; }   // 4
		public DateTime LastActivityDate { get; set; }  // 5
		public static MembershipUsersTable FromDataRow(DataRow row)
		{
			return new MembershipUsersTable()
			{
				ApplicationId = DataAccess.IfDbNull<Guid>(row["ApplicationId"]),
				UserId = DataAccess.IfDbNull<Guid>(row["UserId"]),
				UserName = DataAccess.IfDbNull<string>(row["UserName"]),
				MobileAlias = DataAccess.IfDbNull<string>(row["MobileAlias"]),
				IsAnonymous = DataAccess.IfDbNull<bool>(row["IsAnonymous"]),
				LastActivityDate = DataAccess.IfDbNull<DateTime>(row["LastActivityDate"])
			};
		}
		public MembershipUsersTable Clone()
		{
			return new MembershipUsersTable()
			{
				ApplicationId = this.ApplicationId,
				UserId = this.UserId,
				UserName = this.UserName,
				MobileAlias = this.MobileAlias,
				IsAnonymous = this.IsAnonymous,
				LastActivityDate = this.LastActivityDate
			};
		}
		public static List<MembershipUsersTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => MembershipUsersTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<MembershipUsersTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("ApplicationId", typeof(Guid));
			table.Columns.Add("UserId", typeof(Guid));
			table.Columns.Add("UserName", typeof(string));
			table.Columns.Add("LoweredUserName", typeof(string));
			table.Columns.Add("MobileAlias", typeof(string));
			table.Columns.Add("IsAnonymous", typeof(bool));
			table.Columns.Add("LastActivityDate", typeof(DateTime));
			list.ForEach(l => table.Rows.Add(l.ApplicationId, l.UserId, l.UserName, l.MobileAlias, l.IsAnonymous, l.LastActivityDate));
			return table;
		}
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(6);
			return string.Format(format,
				ApplicationId, UserId, UserName, MobileAlias, IsAnonymous, LastActivityDate);
		}
	}
	public class OptionPlanTable
	{
		public string SecuritySeriesID { get; set; }
		public string ConvertsIntoSeriesID { get; set; }
		public short ExerciseExpiration { get; set; }
		public bool IsISO { get; set; }
		public bool IsNQSO { get; set; }
		public bool AllowRestricted { get; set; }
		public bool? AllowEarlyExercise { get; set; }
		public bool? ForfeitedOptionCancel { get; set; }
		public bool AllowCancelWhenExpired { get; set; }
		public bool AllowExercisePostExpiration { get; set; }
		public bool IsCurrentPlan { get; set; }
		public DateTime PlanTerminationDate { get; set; }
		public short DaysAfterTermination { get; set; }
		public bool ExpirationEnteredAsYears { get; set; }
		public bool AllowExerciseBeforeVested { get; set; }
		public byte? OptionGrantTypeID { get; set; }
		public static OptionPlanTable FromDataRow(DataRow row)
		{
			return new OptionPlanTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				ConvertsIntoSeriesID = DataAccess.IfDbNull<string>(row["ConvertsIntoSeriesID"]),
				ExerciseExpiration = DataAccess.IfDbNull<short>(row["exerciseExpiration"]),
				IsISO = DataAccess.IfDbNull<bool>(row["isISO"]),
				IsNQSO = DataAccess.IfDbNull<bool>(row["isNQSO"]),
				AllowRestricted = DataAccess.IfDbNull<bool>(row["allowRestricted"]),
				AllowEarlyExercise = DataAccess.IfDbNull<bool?>(row["allowEarlyExercise"]),
				ForfeitedOptionCancel = DataAccess.IfDbNull<bool?>(row["forfeitedOptionCancel"]),
				AllowCancelWhenExpired = DataAccess.IfDbNull<bool>(row["allowCancelWhenExpired"]),
				AllowExercisePostExpiration = DataAccess.IfDbNull<bool>(row["allowExercisePostExpiration"]),
				IsCurrentPlan = DataAccess.IfDbNull<bool>(row["isCurrentPlan"]),
				PlanTerminationDate = DataAccess.IfDbNull<DateTime>(row["planTerminationDate"]),
				DaysAfterTermination = DataAccess.IfDbNull<short>(row["daysAfterTermination"]),
				ExpirationEnteredAsYears = DataAccess.IfDbNull<bool>(row["expirationEnteredAsYears"]),
				AllowExerciseBeforeVested = DataAccess.IfDbNull<bool>(row["allowExerciseBeforeVested"]),
				OptionGrantTypeID = DataAccess.IfDbNull<byte?>(row["optionGrantTypeID"])
			};
		}
		public static List<OptionPlanTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => OptionPlanTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<OptionPlanTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("ConvertsIntoSeriesID", typeof(int));
			table.Columns.Add("exerciseExpiration", typeof(short));
			table.Columns.Add("isISO", typeof(bool));
			table.Columns.Add("isNQSO", typeof(bool));
			table.Columns.Add("allowRestricted", typeof(bool));
			table.Columns.Add("allowEarlyExercise", typeof(bool));
			table.Columns.Add("forfeitedOptionCancel", typeof(bool));
			table.Columns.Add("allowCancelWhenExpired", typeof(bool));
			table.Columns.Add("allowExercisePostExpiration", typeof(bool));
			table.Columns.Add("isCurrentPlan", typeof(bool));
			table.Columns.Add("planTerminationDate", typeof(DateTime));
			table.Columns.Add("daysAfterTermination", typeof(short));
			table.Columns.Add("expirationEnteredAsYears", typeof(bool));
			table.Columns.Add("allowExerciseBeforeVested", typeof(bool));
			table.Columns.Add("optionGrantTypeID", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.ConvertsIntoSeriesID, l.ExerciseExpiration, l.IsISO, l.IsNQSO, l.AllowRestricted, l.AllowEarlyExercise, l.ForfeitedOptionCancel, l.AllowCancelWhenExpired, l.AllowExercisePostExpiration, l.IsCurrentPlan, l.PlanTerminationDate, l.DaysAfterTermination, l.ExpirationEnteredAsYears, l.AllowExerciseBeforeVested, l.OptionGrantTypeID));
			return table;
		}
	}
	public class PreferredTable
	{
		public string SecuritySeriesID { get; set; }   // 0
		public DateTime ClosedDate { get; set; }    // 1
		public decimal? ParValue { get; set; }  // 2
		public decimal? PricePerUnit { get; set; }  // 3
													//public decimal? UnitsOriginallyIssued { get; set; } // 4
													//public byte AntidilutionProtectionTypeID { get; set; }  // 5
		public bool HasVotingRights { get; set; }   // 6
													//public bool IsDownRound { get; set; }   // 7
		public decimal? VotingMultiple { get; set; }    // 8
		public bool IsParticipating { get; set; }   // 9
		public decimal? MoneyRaised { get; set; }   // 10
		public decimal? PreMoneyValuation { get; set; } // 11
		public decimal? PostMoneyValuation { get; set; }    // 12
		public byte Seniority { get; set; } // 13
		public decimal? FixedCap { get; set; }  // 14
		public decimal? PercentCap { get; set; }    // 15
		public bool? IncludeDivCap { get; set; }    // 16
													//public bool? TrackMoneyOverTime { get; set; }   // 17
		public static PreferredTable FromDataRow(DataRow row)
		{
			return new PreferredTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				ClosedDate = DataAccess.IfDbNull<DateTime>(row["closedDate"]),
				ParValue = DataAccess.IfDbNull<decimal?>(row["parValue"]),
				PricePerUnit = DataAccess.IfDbNull<decimal?>(row["pricePerUnit"]),
				//UnitsOriginallyIssued = DataAccess.IfDbNull<decimal?>(row["unitsOriginallyIssued"]),
				//AntidilutionProtectionTypeID = DataAccess.IfDbNull<byte>(row["antidilutionProtectionTypeID"]),
				HasVotingRights = DataAccess.IfDbNull<bool>(row["hasVotingRights"]),
				//IsDownRound = DataAccess.IfDbNull<bool>(row["isDownRound"]),
				VotingMultiple = DataAccess.IfDbNull<decimal?>(row["votingMultiple"]),
				IsParticipating = DataAccess.IfDbNull<bool>(row["isParticipating"]),
				MoneyRaised = DataAccess.IfDbNull<decimal?>(row["moneyRaised"]),
				PreMoneyValuation = DataAccess.IfDbNull<decimal?>(row["preMoneyValuation"]),
				PostMoneyValuation = DataAccess.IfDbNull<decimal?>(row["postMoneyValuation"]),
				Seniority = DataAccess.IfDbNull<byte>(row["seniority"]),
				FixedCap = DataAccess.IfDbNull<decimal?>(row["fixedCap"]),
				PercentCap = DataAccess.IfDbNull<decimal?>(row["percentCap"]),
				IncludeDivCap = DataAccess.IfDbNull<bool?>(row["includeDivCap"]),
				//TrackMoneyOverTime = DataAccess.IfDbNull<bool?>(row["trackMoneyOverTime"])
			};
		}

		public PreferredTable Clone()
		{
			return new PreferredTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				ClosedDate = this.ClosedDate,
				ParValue = this.ParValue,
				PricePerUnit = this.PricePerUnit,
				//UnitsOriginallyIssued = this.UnitsOriginallyIssued,
				//AntidilutionProtectionTypeID = this.AntidilutionProtectionTypeID,
				HasVotingRights = this.HasVotingRights,
				//IsDownRound = this.IsDownRound,
				VotingMultiple = this.VotingMultiple,
				IsParticipating = this.IsParticipating,
				MoneyRaised = this.MoneyRaised,
				PreMoneyValuation = this.PreMoneyValuation,
				PostMoneyValuation = this.PostMoneyValuation,
				Seniority = this.Seniority,
				FixedCap = this.FixedCap,
				PercentCap = this.PercentCap,
				IncludeDivCap = this.IncludeDivCap,
				//TrackMoneyOverTime = this.TrackMoneyOverTime
			};
		}
		public static List<PreferredTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => PreferredTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<PreferredTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("closedDate", typeof(DateTime));
			table.Columns.Add("parValue", typeof(decimal));
			table.Columns.Add("pricePerUnit", typeof(decimal));
			//table.Columns.Add("unitsOriginallyIssued", typeof(decimal));
			//table.Columns.Add("antidilutionProtectionTypeID", typeof(byte));
			table.Columns.Add("hasVotingRights", typeof(bool));
			//table.Columns.Add("isDownRound", typeof(bool));
			table.Columns.Add("votingMultiple", typeof(decimal));
			table.Columns.Add("isParticipating", typeof(bool));
			table.Columns.Add("moneyRaised", typeof(decimal));
			table.Columns.Add("preMoneyValuation", typeof(decimal));
			table.Columns.Add("postMoneyValuation", typeof(decimal));
			table.Columns.Add("seniority", typeof(byte));
			table.Columns.Add("fixedCap", typeof(decimal));
			table.Columns.Add("percentCap", typeof(decimal));
			table.Columns.Add("includeDivCap", typeof(bool));
			//table.Columns.Add("trackMoneyOverTime", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.ClosedDate, l.ParValue, l.PricePerUnit,/* l.UnitsOriginallyIssued, l.AntidilutionProtectionTypeID,*/ l.HasVotingRights, /*l.IsDownRound,*/ l.VotingMultiple, l.IsParticipating, l.MoneyRaised, l.PreMoneyValuation, l.PostMoneyValuation, l.Seniority, l.FixedCap, l.PercentCap, l.IncludeDivCap/*, l.TrackMoneyOverTime*/));
			return table;
		}
		public override string ToString()
		{
			//	Create decimal formats
			string d4 = Utility.DecimalFormat(4);
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d4List = new int[] { 10, 11, 12 }.Select(id => new SpecialFormat(id, d4));
			var d12List = new int[] { 2, 3, 4, 8, 14, 15 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d4List.Concat(d12List).ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(18, formatList);
			return string.Format(format,
				SecuritySeriesID, ClosedDate, ParValue, PricePerUnit, /*UnitsOriginallyIssued, AntidilutionProtectionTypeID,*/ HasVotingRights, /*IsDownRound,*/ VotingMultiple, IsParticipating, MoneyRaised, PreMoneyValuation, PostMoneyValuation, Seniority, FixedCap, PercentCap, IncludeDivCap/*, TrackMoneyOverTime*/);
		}
	}
	public class ProposedStockAppreciationRightTable
	{
		public string SecuritySeriesID { get; set; }
		public decimal MaxRightsIssuable { get; set; }
		public DateTime InceptionDate { get; set; }
		public DateTime TerminationDate { get; set; }
		public short ExpireTime { get; set; }
		public byte ExpireType { get; set; }
		public ExerciseConvertTypes ExerciseType { get; set; }
		public byte? DaysAfterTermination { get; set; }
		public static ProposedStockAppreciationRightTable FromDataRow(DataRow row)
		{
			return new ProposedStockAppreciationRightTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				MaxRightsIssuable = DataAccess.IfDbNull<decimal>(row["maxRightsIssuable"]),
				InceptionDate = DataAccess.IfDbNull<DateTime>(row["inceptionDate"]),
				TerminationDate = DataAccess.IfDbNull<DateTime>(row["terminationDate"]),
				ExpireTime = DataAccess.IfDbNull<short>(row["expireTime"]),
				ExpireType = DataAccess.IfDbNull<byte>(row["expireType"]),
				ExerciseType = (ExerciseConvertTypes)DataAccess.IfDbNull<byte>(row["exerciseType"]),
				DaysAfterTermination = DataAccess.IfDbNull<byte?>(row["daysAfterTermination"])
			};
		}
		public static List<ProposedStockAppreciationRightTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ProposedStockAppreciationRightTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ProposedStockAppreciationRightTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("maxRightsIssuable", typeof(decimal));
			table.Columns.Add("inceptionDate", typeof(DateTime));
			table.Columns.Add("terminationDate", typeof(DateTime));
			table.Columns.Add("expireTime", typeof(short));
			table.Columns.Add("expireType", typeof(byte));
			table.Columns.Add("exerciseType", typeof(byte));
			table.Columns.Add("daysAfterTermination", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.MaxRightsIssuable, l.InceptionDate, l.TerminationDate, l.ExpireTime, l.ExpireType, l.ExerciseType, l.DaysAfterTermination));
			return table;
		}
	}
	public class SARIssueTable
	{
		public string IssueID { get; set; }
		public DateTime? ExpirationDate { get; set; }
		public decimal? ExercisePrice { get; set; }
		public byte? ExercisedType { get; set; }
		public SARIssueTable Clone()
		{
			return new SARIssueTable()
			{
				IssueID = this.IssueID,
				ExpirationDate = this.ExpirationDate,
				ExercisePrice = this.ExercisePrice,
				ExercisedType = this.ExercisedType
			};
		}
		public static SARIssueTable FromDataRow(DataRow row)
		{
			return new SARIssueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				ExpirationDate = DataAccess.IfDbNull<DateTime?>(row["expirationDate"]),
				ExercisePrice = DataAccess.IfDbNull<decimal?>(row["exercisePrice"]),
				ExercisedType = DataAccess.IfDbNull<byte?>(row["exercisedType"])
			};
		}
		public static List<SARIssueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SARIssueTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SARIssueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("expirationDate", typeof(DateTime));
			table.Columns.Add("exercisePrice", typeof(decimal));
			table.Columns.Add("exercisedType", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.ExpirationDate, l.ExercisePrice, l.ExercisedType));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(4, new SpecialFormat(2, d12));
			return string.Format(format, IssueID, ExpirationDate, ExercisePrice, ExercisedType);
		}
	}
	public class ScheduleTable
	{
		public string ScheduleID { get; set; }
		public byte ScheduleTypeID { get; set; }//TODO: Change to ScheduleTypes
		public string ScheduleDesc { get; set; }
		public bool IsPublic { get; set; }
		public bool UsedScheduleWizard { get; set; }
		public Guid ScheduleGUID { get; set; }
		public string ExternalKey { get; set; }
        public string AwardType { get; set; }
        public static ScheduleTable FromDataRow(DataRow row)
		{
			return new ScheduleTable()
			{
				ScheduleID = DataAccess.IfDbNull<string>(row["scheduleID"]),
				ScheduleTypeID = DataAccess.IfDbNull<byte>(row["scheduleTypeID"]),
				ScheduleDesc = DataAccess.IfDbNull<string>(row["scheduleDesc"]),
				IsPublic = DataAccess.IfDbNull<bool>(row["isPublic"]),
				UsedScheduleWizard = DataAccess.IfDbNull<bool>(row["usedScheduleWizard"]),
				ScheduleGUID = DataAccess.IfDbNull<Guid>(row["scheduleGUID"]),
				ExternalKey = DataAccess.IfDbNull<string>(row["ExternalKey"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])
			};
		}
		public static List<ScheduleTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ScheduleTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ScheduleTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scheduleID", typeof(int));
			table.Columns.Add("scheduleTypeID", typeof(byte));
			table.Columns.Add("scheduleDesc", typeof(string));
			table.Columns.Add("isPublic", typeof(bool));
			table.Columns.Add("usedScheduleWizard", typeof(bool));
			table.Columns.Add("scheduleGUID", typeof(Guid));
			list.ForEach(l => table.Rows.Add(l.ScheduleID, l.ScheduleTypeID, l.ScheduleDesc, l.IsPublic, l.UsedScheduleWizard, l.ScheduleGUID));
			return table;
		}
	}
	public class ScheduleDefinitionTable
	{
		public string ScheduleID { get; set; }
		public short Ordinal { get; set; }
		public short? StartMonth { get; set; }
		public DateTime? StartDate { get; set; }
		public short? EndMonth { get; set; }
		public DateTime? EndDate { get; set; }
		public decimal InputVariable { get; set; }
		public byte? FrequencyID { get; set; }
		public bool? IsInstantlyVesting { get; set; }
		public bool? IsExpiring { get; set; }
		public bool? IsOngoing { get; set; }
		public bool? EnteredAsYears { get; set; }
		public short TotalMonths { get; set; }
		public byte? DayOfMonth { get; set; }
		public string AwardType { get; set; }
		public static ScheduleDefinitionTable FromDataRow(DataRow row)
		{
			return new ScheduleDefinitionTable()
			{
				ScheduleID = DataAccess.IfDbNull<string>(row["scheduleID"]),
				Ordinal = DataAccess.IfDbNull<short>(row["ordinal"]),
				StartMonth = DataAccess.IfDbNull<short?>(row["startMonth"]),
				StartDate = DataAccess.IfDbNull<DateTime?>(row["startDate"]),
				EndMonth = DataAccess.IfDbNull<short?>(row["endMonth"]),
				EndDate = DataAccess.IfDbNull<DateTime?>(row["endDate"]),
				InputVariable = DataAccess.IfDbNull<decimal>(row["inputVariable"]),
				FrequencyID = DataAccess.IfDbNull<byte?>(row["frequencyID"]),
				IsInstantlyVesting = DataAccess.IfDbNull<bool?>(row["isInstantlyVesting"]),
				IsExpiring = DataAccess.IfDbNull<bool?>(row["isExpiring"]),
				IsOngoing = DataAccess.IfDbNull<bool?>(row["isOngoing"]),
				EnteredAsYears = DataAccess.IfDbNull<bool?>(row["enteredAsYears"]),
				TotalMonths = DataAccess.IfDbNull<short>(row["totalMonths"]),
				DayOfMonth = DataAccess.IfDbNull<byte?>(row["dayOfMonth"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])
			};
		}
		public static List<ScheduleDefinitionTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ScheduleDefinitionTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ScheduleDefinitionTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scheduleID", typeof(int));
			table.Columns.Add("ordinal", typeof(short));
			table.Columns.Add("startMonth", typeof(short));
			table.Columns.Add("startDate", typeof(DateTime));
			table.Columns.Add("endMonth", typeof(short));
			table.Columns.Add("endDate", typeof(DateTime));
			table.Columns.Add("inputVariable", typeof(decimal));
			table.Columns.Add("frequencyID", typeof(byte));
			table.Columns.Add("isInstantlyVesting", typeof(bool));
			table.Columns.Add("isExpiring", typeof(bool));
			table.Columns.Add("isOngoing", typeof(bool));
			table.Columns.Add("enteredAsYears", typeof(bool));
			table.Columns.Add("totalMonths", typeof(short));
			table.Columns.Add("dayOfMonth", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.ScheduleID, l.Ordinal, l.StartMonth, l.StartDate, l.EndMonth, l.EndDate, l.InputVariable, l.FrequencyID, l.IsInstantlyVesting, l.IsExpiring, l.IsOngoing, l.EnteredAsYears, l.TotalMonths, l.DayOfMonth));
			return table;
		}
	}
	public class SecuritySeriesCertificateInformationTable
	{
		public string SecuritySeriesID { get; set; }   // 0
		public bool ShowJurisdiction { get; set; }  // 1
		public bool ShowParValue { get; set; }  // 2
		public string FrontLegend { get; set; } // 3
		public string RearLegend { get; set; }  // 4
		public string Restrictions { get; set; }    // 5
		public static SecuritySeriesCertificateInformationTable FromDataRow(DataRow row)
		{
			return new SecuritySeriesCertificateInformationTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				ShowJurisdiction = DataAccess.IfDbNull<bool>(row["showJurisdiction"]),
				ShowParValue = DataAccess.IfDbNull<bool>(row["showParValue"]),
				FrontLegend = DataAccess.IfDbNull<string>(row["frontLegend"]),
				RearLegend = DataAccess.IfDbNull<string>(row["rearLegend"]),
				Restrictions = DataAccess.IfDbNull<string>(row["restrictions"])
			};
		}
		public SecuritySeriesCertificateInformationTable Clone()
		{
			return new SecuritySeriesCertificateInformationTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				ShowJurisdiction = this.ShowJurisdiction,
				ShowParValue = this.ShowParValue,
				FrontLegend = this.FrontLegend,
				RearLegend = this.RearLegend,
				Restrictions = this.Restrictions
			};
		}
		public static List<SecuritySeriesCertificateInformationTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SecuritySeriesCertificateInformationTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SecuritySeriesCertificateInformationTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("showJurisdiction", typeof(bool));
			table.Columns.Add("showParValue", typeof(bool));
			table.Columns.Add("frontLegend", typeof(string));
			table.Columns.Add("rearLegend", typeof(string));
			table.Columns.Add("restrictions", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.ShowJurisdiction, l.ShowParValue, l.FrontLegend, l.RearLegend, l.Restrictions));
			return table;
		}
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(6);
			return string.Format(format,
				SecuritySeriesID, ShowJurisdiction, ShowParValue, FrontLegend, RearLegend, Restrictions);
		}
	}
	public class SecuritySeriesMinimalTable
	{
		public string SecuritySeriesID { get; set; }
		public string Name { get; set; }
		public override string ToString()
		{
			string format = Utility.BuildFormatString(2);
			return string.Format(format, SecuritySeriesID, Name);
		}
	}
	public class SecuritySeriesTable
	{
		public string SecuritySeriesID { get; set; }
		public string Name { get; set; }
		//public DateTime Created { get; set; }
		public decimal? UnitsAuthorized { get; set; }
		public byte SecurityIssueTypeID { get; set; }
		public bool IsCommon { get; set; }
		//public short? Ordinal { get; set; }
		//public Guid? AttachmentGroupID { get; set; }
		public bool VestsUponControlChange { get; set; }
		public bool Proposed { get; set; }
		public bool Override { get; set; }
		public bool Existing { get; set; }
		public decimal? PoUnitsIssued { get; set; }
		public DateTime? PoExerciseStartDate { get; set; }
		public decimal? PoExercisePrice { get; set; }
		public string PoOWScheduleID { get; set; }
		public decimal? PoDebtIssued { get; set; }
		public decimal? PoDebtConverted { get; set; }
		public bool VestAccelerationVaries { get; set; }
		public decimal? VestAccelerationPercent { get; set; }
		//public Guid SecuritySeriesGUID { get; set; }
		public decimal? SeriesSummaryOriginalUnits { get; set; }
		public decimal? SeriesSummaryUnits { get; set; }
		public string ExternalKey { get; set; }
		public static SecuritySeriesTable FromDataRow(DataRow row)
		{
			return new SecuritySeriesTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				Name = DataAccess.IfDbNull<string>(row["name"]),
				//Created = DataAccess.IfDbNull<DateTime>(row["created"]),
				UnitsAuthorized = DataAccess.IfDbNull<decimal?>(row["unitsAuthorized"]),
				SecurityIssueTypeID = DataAccess.IfDbNull<byte>(row["SecurityIssueTypeID"]),
				IsCommon = DataAccess.IfDbNull<bool>(row["isCommon"]),
				//Ordinal = DataAccess.IfDbNull<short?>(row["ordinal"]),
				//AttachmentGroupID = DataAccess.IfDbNull<Guid?>(row["AttachmentGroupID"]),
				VestsUponControlChange = DataAccess.IfDbNull<bool>(row["vestsUponControlChange"]),
				Proposed = DataAccess.IfDbNull<bool>(row["proposed"]),
				Override = DataAccess.IfDbNull<bool>(row["override"]),
				Existing = DataAccess.IfDbNull<bool>(row["existing"]),
				PoUnitsIssued = DataAccess.IfDbNull<decimal?>(row["poUnitsIssued"]),
				PoExerciseStartDate = DataAccess.IfDbNull<DateTime?>(row["poExerciseStartDate"]),
				PoExercisePrice = DataAccess.IfDbNull<decimal?>(row["poExercisePrice"]),
				PoOWScheduleID = DataAccess.IfDbNull<string>(row["poOWScheduleID"]),
				PoDebtIssued = DataAccess.IfDbNull<decimal?>(row["poDebtIssued"]),
				PoDebtConverted = DataAccess.IfDbNull<decimal?>(row["poDebtConverted"]),
				VestAccelerationVaries = DataAccess.IfDbNull<bool>(row["vestAccelerationVaries"]),
				VestAccelerationPercent = DataAccess.IfDbNull<decimal?>(row["vestAccelerationPercent"]),
				//SecuritySeriesGUID = DataAccess.IfDbNull<Guid>(row["securitySeriesGUID"]),
				SeriesSummaryOriginalUnits = DataAccess.IfDbNull<decimal?>(row["seriesSummaryOriginalUnits"]),
				SeriesSummaryUnits = DataAccess.IfDbNull<decimal?>(row["seriesSummaryUnits"]),
				ExternalKey = DataAccess.IfDbNull<string>(row["externalKey"])
			};
		}
		public static List<SecuritySeriesTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SecuritySeriesTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SecuritySeriesTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("name", typeof(string));
			//table.Columns.Add("created", typeof(DateTime));
			table.Columns.Add("unitsAuthorized", typeof(decimal));
			table.Columns.Add("SecurityIssueTypeID", typeof(byte));
			table.Columns.Add("isCommon", typeof(bool));
			//table.Columns.Add("ordinal", typeof(short));
			//table.Columns.Add("AttachmentGroupID", typeof(Guid));
			table.Columns.Add("vestsUponControlChange", typeof(bool));
			table.Columns.Add("proposed", typeof(bool));
			table.Columns.Add("override", typeof(bool));
			table.Columns.Add("existing", typeof(bool));
			table.Columns.Add("poUnitsIssued", typeof(decimal));
			table.Columns.Add("poExerciseStartDate", typeof(DateTime));
			table.Columns.Add("poExercisePrice", typeof(decimal));
			table.Columns.Add("poOWScheduleID", typeof(int));
			table.Columns.Add("poDebtIssued", typeof(decimal));
			table.Columns.Add("poDebtConverted", typeof(decimal));
			table.Columns.Add("vestAccelerationVaries", typeof(bool));
			table.Columns.Add("vestAccelerationPercent", typeof(decimal));
			//table.Columns.Add("securitySeriesGUID", typeof(Guid));
			table.Columns.Add("seriesSummaryOriginalUnits", typeof(decimal));
			table.Columns.Add("seriesSummaryUnits", typeof(decimal));
			table.Columns.Add("externalKey", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.Name, /*l.Created,*/ l.UnitsAuthorized, l.SecurityIssueTypeID, l.IsCommon, /*l.Ordinal, l.AttachmentGroupID,*/ l.VestsUponControlChange, l.Proposed, l.Override, l.Existing, l.PoUnitsIssued, l.PoExerciseStartDate, l.PoExercisePrice, l.PoOWScheduleID, l.PoDebtIssued, l.PoDebtConverted, l.VestAccelerationVaries, l.VestAccelerationPercent, /*l.SecuritySeriesGUID,*/ l.SeriesSummaryOriginalUnits, l.SeriesSummaryUnits, l.ExternalKey));
			return table;
		}
	}

	public class SeriesIssueTable
	{
		public string IssueID { get; set; }
		public string SecuritySeriesID { get; set; }
		public int AffiliateID { get; set; }
		public decimal UnitsIssued { get; set; }
		public string ClientProvidedID { get; set; }
		public DateTime? OriginalIssueDate { get; set; }
		public DateTime? CancellationDate { get; set; }
		public byte SeriesIssueStatusID { get; set; }
		public Guid? AttachmentGroupID { get; set; }
		public DateTime? VestStartDate { get; set; }
		public int? DaysAfterTermination { get; set; }
		public decimal? VestAccelerationPercent { get; set; }
		public Guid IssueGUID { get; set; }
		public bool? IsPlaceholder { get; set; }
		public string ExternalKey { get; set; }
		public bool IsLeadInvestor { get; set; }
		public string AwardType { get; set; }
        public bool? IsAPFApplied { get; set; }
        public SeriesIssueTable Clone()
		{
			return new SeriesIssueTable()
			{
				IssueID = this.IssueID,
				SecuritySeriesID = this.SecuritySeriesID,
				AffiliateID = this.AffiliateID,
				UnitsIssued = this.UnitsIssued,
				ClientProvidedID = this.ClientProvidedID,
				OriginalIssueDate = this.OriginalIssueDate,
				CancellationDate = this.CancellationDate,
				SeriesIssueStatusID = this.SeriesIssueStatusID,
				AttachmentGroupID = this.AttachmentGroupID,
				VestStartDate = this.VestStartDate,
				DaysAfterTermination = this.DaysAfterTermination,
				VestAccelerationPercent = this.VestAccelerationPercent,
				IssueGUID = this.IssueGUID,
				IsPlaceholder = this.IsPlaceholder,
				ExternalKey = this.ExternalKey,
				IsLeadInvestor = this.IsLeadInvestor,
				AwardType = this.AwardType,
				IsAPFApplied = this.IsAPFApplied
			};
		}
		public static SeriesIssueTable FromDataRow(DataRow row)
		{
			return new SeriesIssueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				UnitsIssued = DataAccess.IfDbNull<decimal>(row["unitsIssued"]),
				ClientProvidedID = DataAccess.IfDbNull<string>(row["clientProvidedID"]),
				OriginalIssueDate = DataAccess.IfDbNull<DateTime?>(row["originalIssueDate"]),
				CancellationDate = DataAccess.IfDbNull<DateTime?>(row["cancellationDate"]),
				SeriesIssueStatusID = DataAccess.IfDbNull<byte>(row["seriesIssueStatusID"]),
				AttachmentGroupID = DataAccess.IfDbNull<Guid?>(row["AttachmentGroupID"]),
				VestStartDate = DataAccess.IfDbNull<DateTime?>(row["vestStartDate"]),
				DaysAfterTermination = DataAccess.IfDbNull<int?>(row["daysAfterTermination"]),
				VestAccelerationPercent = DataAccess.IfDbNull<decimal?>(row["vestAccelerationPercent"]),
				IssueGUID = DataAccess.IfDbNull<Guid>(row["issueGUID"]),
				IsPlaceholder = DataAccess.IfDbNull<bool?>(row["isPlaceholder"]),
				ExternalKey = DataAccess.IfDbNull<string>(row["ExternalKey"]),
				IsLeadInvestor = DataAccess.IfDbNull<bool>(row["isLeadInvestor"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"]),
				IsAPFApplied = DataAccess.IfDbNull<bool>(row["isAPFApplied"])
			};
		}
		public static List<SeriesIssueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("unitsIssued", typeof(decimal));
			table.Columns.Add("clientProvidedID", typeof(string));
			table.Columns.Add("originalIssueDate", typeof(DateTime));
			table.Columns.Add("cancellationDate", typeof(DateTime));
			table.Columns.Add("seriesIssueStatusID", typeof(byte));
			table.Columns.Add("AttachmentGroupID", typeof(Guid));
			table.Columns.Add("vestStartDate", typeof(DateTime));
			table.Columns.Add("daysAfterTermination", typeof(int));
			table.Columns.Add("vestAccelerationPercent", typeof(decimal));
			table.Columns.Add("issueGUID", typeof(Guid));
			table.Columns.Add("isPlaceholder", typeof(bool));
			table.Columns.Add("ExternalKey", typeof(string));
			table.Columns.Add("isLeadInvestor", typeof(bool));
			table.Columns.Add("awardType", typeof(string));
			table.Columns.Add("isAPFApplied", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.SecuritySeriesID, l.AffiliateID, l.UnitsIssued, l.ClientProvidedID, l.OriginalIssueDate, l.CancellationDate, l.SeriesIssueStatusID, l.AttachmentGroupID, l.VestStartDate, l.DaysAfterTermination, l.VestAccelerationPercent, l.IssueGUID, l.IsPlaceholder, l.ExternalKey, l.IsLeadInvestor, l.AwardType, l.IsAPFApplied));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			var d12List = new int[] { 3, 11 }
				.Select(id => new SpecialFormat(id, d12)).ToArray();
			string format = Utility.BuildFormatString(16, d12List);
			return string.Format(format,
				IssueID, SecuritySeriesID, AffiliateID, UnitsIssued, ClientProvidedID, OriginalIssueDate, CancellationDate, SeriesIssueStatusID,
				AttachmentGroupID, VestStartDate, DaysAfterTermination, VestAccelerationPercent, IssueGUID.ToTestGuid(IssueID), IsPlaceholder,
				ExternalKey, IsLeadInvestor, AwardType, IsAPFApplied);
		}
	}
	public class SeriesIssueLedgerTable
	{
		public string IssueID { get; set; }
		public string TransactionID { get; set; }
		public int? UnitQuantity { get; set; }
		public decimal? CostBasis { get; set; }
		public decimal? Total { get; set; }
		public static SeriesIssueLedgerTable FromDataRow(DataRow row)
		{
			return new SeriesIssueLedgerTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				TransactionID = DataAccess.IfDbNull<string>(row["transactionID"]),
				UnitQuantity = DataAccess.IfDbNull<int?>(row["unitQuantity"]),
				CostBasis = DataAccess.IfDbNull<decimal?>(row["costBasis"]),
				Total = DataAccess.IfDbNull<decimal?>(row["total"])
			};
		}
		public static List<SeriesIssueLedgerTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueLedgerTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueLedgerTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("transactionID", typeof(string));
			table.Columns.Add("unitQuantity", typeof(int));
			table.Columns.Add("costBasis", typeof(decimal));
			table.Columns.Add("total", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.TransactionID, l.UnitQuantity, l.CostBasis, l.Total));
			return table;
		}
	}
	public class SeriesIssueScheduleTable
	{
		public string IssueID { get; set; }
		public string ScheduleID { get; set; }
		public string AwardType { get; set; }
		public SeriesIssueScheduleTable Clone()
		{
			return new SeriesIssueScheduleTable()
			{
				IssueID = this.IssueID,
				ScheduleID = this.ScheduleID,
				AwardType = this.AwardType
			};
		}
		public static SeriesIssueScheduleTable FromDataRow(DataRow row)
		{
			return new SeriesIssueScheduleTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				ScheduleID = DataAccess.IfDbNull<string>(row["scheduleID"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])

			};
		}
		public static List<SeriesIssueScheduleTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueScheduleTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueScheduleTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("scheduleID", typeof(string));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.ScheduleID));
			return table;
		}
		public override string ToString()
		{
			string format = Utility.BuildFormatString(2);
			return string.Format(format, IssueID, ScheduleID);
		}
	}
	public class SeriesIssueTransactionTable
	{
		public string TransactionID { get; set; }
		public DateTime Date { get; set; }
		public byte TransactionTypeID { get; set; }
		public string TransactionInformation { get; set; }
		public Guid? UserID { get; set; }
		public string AwardType { get; set; }
		public static SeriesIssueTransactionTable FromDataRow(DataRow row)
		{
			return new SeriesIssueTransactionTable()
			{
				TransactionID = DataAccess.IfDbNull<string>(row["transactionID"]),
				Date = DataAccess.IfDbNull<DateTime>(row["transactionDate"]),
				TransactionTypeID = DataAccess.IfDbNull<byte>(row["transactionTypeID"]),
				TransactionInformation = DataAccess.IfDbNull<string>(row["transactionInformation"]),
				UserID = DataAccess.IfDbNull<Guid?>(row["UserID"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])
			};
		}
		public static List<SeriesIssueTransactionTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueTransactionTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueTransactionTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("transactionID", typeof(string));
			table.Columns.Add("date", typeof(DateTime));
			table.Columns.Add("transactionTypeID", typeof(byte));
			table.Columns.Add("transactionInformation", typeof(string));
			table.Columns.Add("UserID", typeof(Guid));
			list.ForEach(l => table.Rows.Add(l.TransactionID, l.Date, l.TransactionTypeID, l.TransactionInformation, l.UserID));
			return table;
		}
	}
	public class StockAppreciationRightTable
	{
		public string SecuritySeriesID { get; set; }
		public decimal MaxRightsIssuable { get; set; }
		public DateTime InceptionDate { get; set; }
		public DateTime TerminationDate { get; set; }
		public short ExpireTime { get; set; }
		public byte ExpireType { get; set; }
		public byte ExerciseType { get; set; }
		public short? DaysAfterTermination { get; set; }
		public static StockAppreciationRightTable FromDataRow(DataRow row)
		{
			return new StockAppreciationRightTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				MaxRightsIssuable = DataAccess.IfDbNull<decimal>(row["maxRightsIssuable"]),
				InceptionDate = DataAccess.IfDbNull<DateTime>(row["inceptionDate"]),
				TerminationDate = DataAccess.IfDbNull<DateTime>(row["terminationDate"]),
				ExpireTime = DataAccess.IfDbNull<short>(row["expireTime"]),
				ExpireType = DataAccess.IfDbNull<byte>(row["expireType"]),
				ExerciseType = DataAccess.IfDbNull<byte>(row["exerciseType"]),
				DaysAfterTermination = DataAccess.IfDbNull<short?>(row["daysAfterTermination"])
			};
		}
		public static List<StockAppreciationRightTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => StockAppreciationRightTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<StockAppreciationRightTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("maxRightsIssuable", typeof(decimal));
			table.Columns.Add("inceptionDate", typeof(DateTime));
			table.Columns.Add("terminationDate", typeof(DateTime));
			table.Columns.Add("expireTime", typeof(short));
			table.Columns.Add("expireType", typeof(byte));
			table.Columns.Add("exerciseType", typeof(byte));
			table.Columns.Add("daysAfterTermination", typeof(short));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.MaxRightsIssuable, l.InceptionDate, l.TerminationDate, l.ExpireTime, l.ExpireType, l.ExerciseType, l.DaysAfterTermination));
			return table;
		}
	}
	public class VestedUnitsIssueLevelTable
	{
		public int? AffiliateID { get; set; }
		public string IssueID { get; set; }
		public decimal VestedUnits { get; set; }
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(3, new SpecialFormat(2, d12));
			return string.Format(format, AffiliateID, IssueID, VestedUnits);
		}
	}
	public class ClientOutcomeScenarioSeniorityTable
	{
		public int ScenarioID { get; set; }
		public string SecuritySeriesID { get; set; }
		public byte Seniority { get; set; }
		public static ClientOutcomeScenarioSeniorityTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioSeniorityTable()
			{
				ScenarioID = DataAccess.IfDbNull<int>(row["scenarioID"]),
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				Seniority = DataAccess.IfDbNull<byte>(row["seniority"])
			};
		}
		public static List<ClientOutcomeScenarioSeniorityTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioSeniorityTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioSeniorityTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("seniority", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.SecuritySeriesID, l.Seniority));
			return table;
		}
	}
	public class ConvertibleTable
	{
		public string SecuritySeriesID { get; set; }
		public string TargetSeriesID { get; set; }
		public decimal ConversionFactor { get; set; }
		public decimal? ConversionPrice { get; set; }
		public decimal? ConversionIssuePrice { get; set; }
		public static ConvertibleTable FromDataRow(DataRow row)
		{
			return new ConvertibleTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				TargetSeriesID = DataAccess.IfDbNull<string>(row["targetSeriesID"]),
				ConversionFactor = DataAccess.IfDbNull<decimal>(row["conversionFactor"]),
				ConversionPrice = DataAccess.IfDbNull<decimal?>(row["conversionPrice"]),
				ConversionIssuePrice = DataAccess.IfDbNull<decimal?>(row["conversionIssuePrice"])
			};
		}
		public static List<ConvertibleTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ConvertibleTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ConvertibleTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("targetSeriesID", typeof(string));
			table.Columns.Add("conversionFactor", typeof(decimal));
			table.Columns.Add("conversionPrice", typeof(decimal));
			table.Columns.Add("conversionIssuePrice", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.TargetSeriesID, l.ConversionFactor, l.ConversionPrice, l.ConversionIssuePrice));
			return table;
		}
	}
	public class DividendTable
	{
		public string SecuritySeriesID { get; set; }
		public byte DivCalcTypeID { get; set; }//TODO: Convert to DebtCalcType maybe?
		public byte DivPaymentTypeID { get; set; }
		public byte DivFrequencyID { get; set; }
		public bool PaysOnRedemption { get; set; }
		public bool PaysOnLiquidation { get; set; }
		public bool PaysOnConvert { get; set; }
		public byte PaysInID { get; set; }
		public byte? StockPaymentTypeID { get; set; }
		public decimal? FixedValuePaymentPrice { get; set; }
		public byte DaysInYear { get; set; }
		public static DividendTable FromDataRow(DataRow row)
		{
			return new DividendTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				DivCalcTypeID = DataAccess.IfDbNull<byte>(row["DivCalcTypeID"]),
				DivPaymentTypeID = DataAccess.IfDbNull<byte>(row["DivPaymentTypeID"]),
				DivFrequencyID = DataAccess.IfDbNull<byte>(row["divFrequencyID"]),
				PaysOnRedemption = DataAccess.IfDbNull<bool>(row["paysOnRedemption"]),
				PaysOnLiquidation = DataAccess.IfDbNull<bool>(row["paysOnLiquidation"]),
				PaysOnConvert = DataAccess.IfDbNull<bool>(row["paysOnConvert"]),
				PaysInID = DataAccess.IfDbNull<byte>(row["paysInID"]),
				StockPaymentTypeID = DataAccess.IfDbNull<byte?>(row["stockPaymentTypeID"]),
				FixedValuePaymentPrice = DataAccess.IfDbNull<decimal?>(row["fixedValuePaymentPrice"]),
				DaysInYear = DataAccess.IfDbNull<byte>(row["daysInYear"])
			};
		}
		public static List<DividendTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => DividendTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<DividendTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("DivCalcTypeID", typeof(byte));
			table.Columns.Add("DivPaymentTypeID", typeof(byte));
			table.Columns.Add("divFrequencyID", typeof(byte));
			table.Columns.Add("paysOnRedemption", typeof(bool));
			table.Columns.Add("paysOnLiquidation", typeof(bool));
			table.Columns.Add("paysOnConvert", typeof(bool));
			table.Columns.Add("paysInID", typeof(byte));
			table.Columns.Add("stockPaymentTypeID", typeof(byte));
			table.Columns.Add("fixedValuePaymentPrice", typeof(decimal));
			table.Columns.Add("daysInYear", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.DivCalcTypeID, l.DivPaymentTypeID, l.DivFrequencyID, l.PaysOnRedemption, l.PaysOnLiquidation, l.PaysOnConvert, l.PaysInID, l.StockPaymentTypeID, l.FixedValuePaymentPrice, l.DaysInYear));
			return table;
		}
	}
	public class PreferenceTable
	{
		public string SecuritySeriesID { get; set; }
		public decimal? PreferenceLimit { get; set; }
		public decimal? PreferencePrice { get; set; }
		public static PreferenceTable FromDataRow(DataRow row)
		{
			return new PreferenceTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				PreferenceLimit = DataAccess.IfDbNull<decimal?>(row["preferenceLimit"]),
				PreferencePrice = DataAccess.IfDbNull<decimal?>(row["preferencePrice"])
			};
		}
		public static List<PreferenceTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => PreferenceTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<PreferenceTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("preferenceLimit", typeof(decimal));
			table.Columns.Add("preferencePrice", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.PreferenceLimit, l.PreferencePrice));
			return table;
		}
	}
	public class RedemptionTable
	{
		public string SecuritySeriesID { get; set; }
		public bool IsMandatoryRedemption { get; set; }
		public decimal RedemptionPercentage { get; set; }
		public static RedemptionTable FromDataRow(DataRow row)
		{
			return new RedemptionTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				IsMandatoryRedemption = DataAccess.IfDbNull<bool>(row["isMandatoryRedemption"]),
				RedemptionPercentage = DataAccess.IfDbNull<decimal>(row["redemptionPercentage"])
			};
		}
		public static List<RedemptionTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => RedemptionTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<RedemptionTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("isMandatoryRedemption", typeof(bool));
			table.Columns.Add("redemptionPercentage", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.IsMandatoryRedemption, l.RedemptionPercentage));
			return table;
		}
	}
	public class SecuritySeriesScheduleTable
	{
		public string SecuritySeriesID { get; set; }
		public string ScheduleID { get; set; }
		public string AwardType { get; set; }
		public static SecuritySeriesScheduleTable FromDataRow(DataRow row)
		{
			return new SecuritySeriesScheduleTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				ScheduleID = DataAccess.IfDbNull<string>(row["scheduleID"]),
				AwardType = DataAccess.IfDbNull<string>(row["awardType"])
			};
		}
		public static List<SecuritySeriesScheduleTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SecuritySeriesScheduleTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SecuritySeriesScheduleTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("scheduleID", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.ScheduleID));
			return table;
		}
	}
	public class WarrantTable
	{
		public string SecuritySeriesID { get; set; }
		public string ConvertsIntoSeriesID { get; set; }
		public short? ExerciseExpiration { get; set; }
		public decimal ExercisePrice { get; set; }
		public WarrantTable Clone()
		{
			return new WarrantTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				ConvertsIntoSeriesID = this.ConvertsIntoSeriesID,
				ExerciseExpiration = this.ExerciseExpiration,
				ExercisePrice = this.ExercisePrice
			};
		}
		public static WarrantTable FromDataRow(DataRow row)
		{
			return new WarrantTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				ConvertsIntoSeriesID = DataAccess.IfDbNull<string>(row["ConvertsIntoSeriesID"]),
				ExerciseExpiration = DataAccess.IfDbNull<short?>(row["exerciseExpiration"]),
				ExercisePrice = DataAccess.IfDbNull<decimal>(row["exercisePrice"])
			};
		}
		public static List<WarrantTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => WarrantTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<WarrantTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("ConvertsIntoSeriesID", typeof(string));
			table.Columns.Add("exerciseExpiration", typeof(short));
			table.Columns.Add("exercisePrice", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.ConvertsIntoSeriesID, l.ExerciseExpiration, l.ExercisePrice));
			return table;
		}
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			string format = Utility.BuildFormatString(4, new SpecialFormat(3, d12));
			return string.Format(format, SecuritySeriesID, ConvertsIntoSeriesID, ExerciseExpiration, ExercisePrice);
		}
	}
	public class SAR_FairMarketValueTable
	{
		public string IssueID { get; set; }
		public string TransactionID { get; set; }
		public decimal FMV { get; set; }
		public decimal RightsExercised { get; set; }
		public static SAR_FairMarketValueTable FromDataRow(DataRow row)
		{
			return new SAR_FairMarketValueTable()
			{
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				TransactionID = DataAccess.IfDbNull<string>(row["transactionID"]),
				FMV = DataAccess.IfDbNull<decimal>(row["FMV"]),
				RightsExercised = DataAccess.IfDbNull<decimal>(row["rightsExercised"])
			};
		}
		public static List<SAR_FairMarketValueTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SAR_FairMarketValueTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SAR_FairMarketValueTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("transactionID", typeof(string));
			table.Columns.Add("FMV", typeof(decimal));
			table.Columns.Add("rightsExercised", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.IssueID, l.TransactionID, l.FMV, l.RightsExercised));
			return table;
		}
	}
	public class OptionGrantTypeTable
	{
		public byte OptionGrantTypeID { get; set; }
		public string OptionGrantTypeDesc { get; set; }
		public static OptionGrantTypeTable FromDataRow(DataRow row)
		{
			return new OptionGrantTypeTable()
			{
				OptionGrantTypeID = DataAccess.IfDbNull<byte>(row["optionGrantTypeID"]),
				OptionGrantTypeDesc = DataAccess.IfDbNull<string>(row["optionGrantTypeDesc"])
			};
		}
		public static List<OptionGrantTypeTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => OptionGrantTypeTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<OptionGrantTypeTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("optionGrantTypeID", typeof(byte));
			table.Columns.Add("optionGrantTypeDesc", typeof(string));
			list.ForEach(l => table.Rows.Add(l.OptionGrantTypeID, l.OptionGrantTypeDesc));
			return table;
		}
	}
	public class SecurityIssueMacroTypeTable
	{
		public SecurityMacTypes SecurityIssueMacroTypeID { get; set; }
		public string SecurityIssuemMacroTypeDesc { get; set; }
		public string SecurityPoolName { get; set; }
		public string SecurityIssueLevelName { get; set; }
		public static SecurityIssueMacroTypeTable FromDataRow(DataRow row)
		{
			return new SecurityIssueMacroTypeTable()
			{
				SecurityIssueMacroTypeID = (SecurityMacTypes)DataAccess.IfDbNull<byte>(row["securityIssueMacroTypeID"]),
				SecurityIssuemMacroTypeDesc = DataAccess.IfDbNull<string>(row["securityIssuemMacroTypeDesc"]),
				SecurityPoolName = DataAccess.IfDbNull<string>(row["securityPoolName"]),
				SecurityIssueLevelName = DataAccess.IfDbNull<string>(row["securityIssueLevelName"])
			};
		}
		public SecurityIssueMacroTypeTable Clone()
		{
			return new SecurityIssueMacroTypeTable()
			{
				SecurityIssueMacroTypeID = this.SecurityIssueMacroTypeID,
				SecurityIssuemMacroTypeDesc = this.SecurityIssuemMacroTypeDesc,
				SecurityPoolName = this.SecurityPoolName,
				SecurityIssueLevelName = this.SecurityIssueLevelName
			};
		}
		public static List<SecurityIssueMacroTypeTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SecurityIssueMacroTypeTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SecurityIssueMacroTypeTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securityIssueMacroTypeID", typeof(byte));
			table.Columns.Add("securityIssuemMacroTypeDesc", typeof(string));
			table.Columns.Add("securityPoolName", typeof(string));
			table.Columns.Add("securityIssueLevelName", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SecurityIssueMacroTypeID, l.SecurityIssuemMacroTypeDesc, l.SecurityPoolName, l.SecurityIssueLevelName));
			return table;
		}
	}
	public class SeriesIssueNotesTable
	{
		public int SeriesIssueNotesID { get; set; } // 0
		public int SeriesIssueID { get; set; }  // 1
		public string Notes { get; set; }   // 2
		public static SeriesIssueNotesTable FromDataRow(DataRow row)
		{
			return new SeriesIssueNotesTable()
			{
				SeriesIssueNotesID = DataAccess.IfDbNull<int>(row["seriesIssueNotesID"]),
				SeriesIssueID = DataAccess.IfDbNull<int>(row["seriesIssueID"]),
				Notes = DataAccess.IfDbNull<string>(row["notes"])
			};
		}
		public SeriesIssueNotesTable Clone()
		{
			return new SeriesIssueNotesTable()
			{
				SeriesIssueNotesID = this.SeriesIssueNotesID,
				SeriesIssueID = this.SeriesIssueID,
				Notes = this.Notes
			};
		}
		public static List<SeriesIssueNotesTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueNotesTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueNotesTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("seriesIssueNotesID", typeof(int));
			table.Columns.Add("seriesIssueID", typeof(int));
			table.Columns.Add("notes", typeof(string));
			list.ForEach(l => table.Rows.Add(l.SeriesIssueNotesID, l.SeriesIssueID, l.Notes));
			return table;
		}
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(3);
			return string.Format(format,
				SeriesIssueNotesID, SeriesIssueID, Notes);
		}
	}
	public class SeriesIssueStatTable
	{
		public byte SeriesIssueStatusID { get; set; }
		public string SeriesIssueStatusDesc { get; set; }
		public byte ForSecurityIssueMacroTypeID { get; set; }
		public bool? AllowSecuritySeriesDelete { get; set; }
		public static SeriesIssueStatTable FromDataRow(DataRow row)
		{
			return new SeriesIssueStatTable()
			{
				SeriesIssueStatusID = DataAccess.IfDbNull<byte>(row["seriesIssueStatusID"]),
				SeriesIssueStatusDesc = DataAccess.IfDbNull<string>(row["seriesIssueStatusDesc"]),
				ForSecurityIssueMacroTypeID = DataAccess.IfDbNull<byte>(row["forSecurityIssueMacroTypeID"]),
				AllowSecuritySeriesDelete = DataAccess.IfDbNull<bool?>(row["allowSecuritySeriesDelete"])
			};
		}
		public static List<SeriesIssueStatTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SeriesIssueStatTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SeriesIssueStatTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("seriesIssueStatusID", typeof(byte));
			table.Columns.Add("seriesIssueStatusDesc", typeof(string));
			table.Columns.Add("forSecurityIssueMacroTypeID", typeof(byte));
			table.Columns.Add("allowSecuritySeriesDelete", typeof(bool));
			list.ForEach(l => table.Rows.Add(l.SeriesIssueStatusID, l.SeriesIssueStatusDesc, l.ForSecurityIssueMacroTypeID, l.AllowSecuritySeriesDelete));
			return table;
		}
	}
	public class SecurityIssueTypeTable
	{
		public byte SecurityIssueTypeID { get; set; }
		public string SecurityIssueTypeName { get; set; }
		public byte SecurityIssueMacroTypeID { get; set; }
		public short Ordinal { get; set; }
		public static SecurityIssueTypeTable FromDataRow(DataRow row)
		{
			return new SecurityIssueTypeTable()
			{
				SecurityIssueTypeID = DataAccess.IfDbNull<byte>(row["securityIssueTypeID"]),
				SecurityIssueTypeName = DataAccess.IfDbNull<string>(row["securityIssueTypeName"]),
				SecurityIssueMacroTypeID = DataAccess.IfDbNull<byte>(row["securityIssueMacroTypeID"]),
				Ordinal = DataAccess.IfDbNull<short>(row["ordinal"])
			};
		}
		public static List<SecurityIssueTypeTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => SecurityIssueTypeTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<SecurityIssueTypeTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securityIssueTypeID", typeof(byte));
			table.Columns.Add("securityIssueTypeName", typeof(string));
			table.Columns.Add("securityIssueMacroTypeID", typeof(byte));
			table.Columns.Add("ordinal", typeof(short));
			list.ForEach(l => table.Rows.Add(l.SecurityIssueTypeID, l.SecurityIssueTypeName, l.SecurityIssueMacroTypeID, l.Ordinal));
			return table;
		}
	}
	public class FrequencyTable
	{
		public byte FrequencyID { get; set; }
		public string FrequencyDesc { get; set; }
		public short FrequencyInMonths { get; set; }
		public short CalcFrequency { get; set; }
		public static FrequencyTable FromDataRow(DataRow row)
		{
			return new FrequencyTable()
			{
				FrequencyID = DataAccess.IfDbNull<byte>(row["FrequencyID"]),
				FrequencyDesc = DataAccess.IfDbNull<string>(row["FrequencyDesc"]),
				FrequencyInMonths = DataAccess.IfDbNull<short>(row["FrequencyInMonths"]),
				CalcFrequency = DataAccess.IfDbNull<short>(row["CalcFrequency"])
			};
		}
		public static List<FrequencyTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => FrequencyTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<FrequencyTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("FrequencyID", typeof(byte));
			table.Columns.Add("FrequencyDesc", typeof(string));
			table.Columns.Add("FrequencyInMonths", typeof(short));
			table.Columns.Add("CalcFrequency", typeof(short));
			list.ForEach(l => table.Rows.Add(l.FrequencyID, l.FrequencyDesc, l.FrequencyInMonths, l.CalcFrequency));
			return table;
		}
	}
	public class CarveOutTable
	{
		public string SecuritySeriesID { get; set; }
		public int CarveOutID { get; set; }
		public decimal? FixedAmount { get; set; }
		public decimal? PercentEV { get; set; }
		public decimal? PercentCustom { get; set; }
		public string DescCustom { get; set; }
		public byte COType { get; set; }
		public byte VariesType { get; set; }
		public static CarveOutTable FromDataRow(DataRow row)
		{
			return new CarveOutTable()
			{
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				CarveOutID = DataAccess.IfDbNull<int>(row["carveOutID"]),
				FixedAmount = DataAccess.IfDbNull<decimal?>(row["fixedAmount"]),
				PercentEV = DataAccess.IfDbNull<decimal?>(row["percentEV"]),
				PercentCustom = DataAccess.IfDbNull<decimal?>(row["percentCustom"]),
				DescCustom = DataAccess.IfDbNull<string>(row["descCustom"]),
				COType = DataAccess.IfDbNull<byte>(row["COType"]),
				VariesType = DataAccess.IfDbNull<byte>(row["VariesType"])
			};
		}
		public CarveOutTable Clone()
		{
			return new CarveOutTable()
			{
				SecuritySeriesID = this.SecuritySeriesID,
				CarveOutID = this.CarveOutID,
				FixedAmount = this.FixedAmount,
				PercentEV = this.PercentEV,
				PercentCustom = this.PercentCustom,
				DescCustom = this.DescCustom,
				COType = this.COType,
				VariesType = this.VariesType
			};
		}
		public static List<CarveOutTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => CarveOutTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<CarveOutTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("carveOutID", typeof(int));
			table.Columns.Add("fixedAmount", typeof(decimal));
			table.Columns.Add("percentEV", typeof(decimal));
			table.Columns.Add("percentCustom", typeof(decimal));
			table.Columns.Add("descCustom", typeof(string));
			table.Columns.Add("COType", typeof(byte));
			table.Columns.Add("VariesType", typeof(byte));
			list.ForEach(l => table.Rows.Add(l.SecuritySeriesID, l.CarveOutID, l.FixedAmount, l.PercentEV, l.PercentCustom, l.DescCustom, l.COType, l.VariesType));
			return table;
		}
	}
	public class OptionProposalGrantTable
	{
		public int ProposalID { get; set; }
		public int ProposalGrantID { get; set; }
		public decimal UnitsGranted { get; set; }
		public decimal ExercisePrice { get; set; }
		public string GrantID { get; set; }
		public DateTime IssueDate { get; set; }
		public DateTime VestingStartDate { get; set; }
		public DateTime ExpirationDate { get; set; }
		public int AffiliateID { get; set; }
		public int ScheduleID { get; set; }
		public byte ProposalStatusID { get; set; }
		public string SecuritySeriesID { get; set; }
		public string IssueID { get; set; }
		public string Notes { get; set; }
		public Guid? AttachmentGroupID { get; set; }
		public static OptionProposalGrantTable FromDataRow(DataRow row)
		{
			return new OptionProposalGrantTable()
			{
				ProposalID = DataAccess.IfDbNull<int>(row["proposalID"]),
				ProposalGrantID = DataAccess.IfDbNull<int>(row["proposalGrantID"]),
				UnitsGranted = DataAccess.IfDbNull<decimal>(row["unitsGranted"]),
				ExercisePrice = DataAccess.IfDbNull<decimal>(row["exercisePrice"]),
				GrantID = DataAccess.IfDbNull<string>(row["grantID"]),
				IssueDate = DataAccess.IfDbNull<DateTime>(row["issueDate"]),
				VestingStartDate = DataAccess.IfDbNull<DateTime>(row["vestingStartDate"]),
				ExpirationDate = DataAccess.IfDbNull<DateTime>(row["expirationDate"]),
				AffiliateID = DataAccess.IfDbNull<int>(row["affiliateID"]),
				ScheduleID = DataAccess.IfDbNull<int>(row["scheduleID"]),
				ProposalStatusID = DataAccess.IfDbNull<byte>(row["proposalStatusID"]),
				SecuritySeriesID = DataAccess.IfDbNull<string>(row["securitySeriesID"]),
				IssueID = DataAccess.IfDbNull<string>(row["issueID"]),
				Notes = DataAccess.IfDbNull<string>(row["Notes"]),
				AttachmentGroupID = DataAccess.IfDbNull<Guid?>(row["AttachmentGroupID"])
			};
		}
		public OptionProposalGrantTable Clone()
		{
			return new OptionProposalGrantTable()
			{
				ProposalID = this.ProposalID,
				ProposalGrantID = this.ProposalGrantID,
				UnitsGranted = this.UnitsGranted,
				ExercisePrice = this.ExercisePrice,
				GrantID = this.GrantID,
				IssueDate = this.IssueDate,
				VestingStartDate = this.VestingStartDate,
				ExpirationDate = this.ExpirationDate,
				AffiliateID = this.AffiliateID,
				ScheduleID = this.ScheduleID,
				ProposalStatusID = this.ProposalStatusID,
				SecuritySeriesID = this.SecuritySeriesID,
				IssueID = this.IssueID,
				Notes = this.Notes,
				AttachmentGroupID = this.AttachmentGroupID
			};
		}
		public static List<OptionProposalGrantTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => OptionProposalGrantTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<OptionProposalGrantTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("proposalID", typeof(int));
			table.Columns.Add("proposalGrantID", typeof(int));
			table.Columns.Add("unitsGranted", typeof(decimal));
			table.Columns.Add("exercisePrice", typeof(decimal));
			table.Columns.Add("grantID", typeof(string));
			table.Columns.Add("issueDate", typeof(DateTime));
			table.Columns.Add("vestingStartDate", typeof(DateTime));
			table.Columns.Add("expirationDate", typeof(DateTime));
			table.Columns.Add("affiliateID", typeof(int));
			table.Columns.Add("scheduleID", typeof(int));
			table.Columns.Add("proposalStatusID", typeof(byte));
			table.Columns.Add("securitySeriesID", typeof(string));
			table.Columns.Add("issueID", typeof(string));
			table.Columns.Add("Notes", typeof(string));
			table.Columns.Add("AttachmentGroupID", typeof(Guid));
			list.ForEach(l => table.Rows.Add(l.ProposalID, l.ProposalGrantID, l.UnitsGranted, l.ExercisePrice, l.GrantID, l.IssueDate, l.VestingStartDate, l.ExpirationDate, l.AffiliateID, l.ScheduleID, l.ProposalStatusID, l.SecuritySeriesID, l.IssueID, l.Notes, l.AttachmentGroupID));
			return table;
		}
	}
	public class EmploymentGroupTable
	{
		public int? EmploymentGroupID { get; set; }     // 0
		public string Name { get; set; }  // 1
		public int? Ordinal { get; set; } // 2
		public static EmploymentGroupTable FromDataRow(DataRow row)
		{
			return new EmploymentGroupTable()
			{
				EmploymentGroupID = DataAccess.IfDbNull<int?>(row["employmentGroupID"]),
				Name = DataAccess.IfDbNull<string>(row["name"]),
				Ordinal = DataAccess.IfDbNull<int?>(row["ordinal"])
			};
		}
		public EmploymentGroupTable Clone()
		{
			return new EmploymentGroupTable()
			{
				EmploymentGroupID = this.EmploymentGroupID,
				Name = this.Name,
				Ordinal = this.Ordinal
			};
		}
		public static List<EmploymentGroupTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => EmploymentGroupTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<EmploymentGroupTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("employmentGroupID", typeof(int));
			table.Columns.Add("name", typeof(string));
			table.Columns.Add("ordinal", typeof(int));
			list.ForEach(l => table.Rows.Add(l.EmploymentGroupID, l.Name, l.Ordinal));
			return table;
		}
		public override string ToString()
		{
			//     Build format string
			string format = Utility.BuildFormatString(3);
			return string.Format(format,
				  EmploymentGroupID, Name, Ordinal);
		}
	}
	public class OptionPlanningAllocationTable
	{
		public int? AllocationID { get; set; }   // 0
		public int? EmploymentGroupID { get; set; }     // 1
		public decimal? Allocation { get; set; } // 2
		public static OptionPlanningAllocationTable FromDataRow(DataRow row)
		{
			return new OptionPlanningAllocationTable()
			{
				AllocationID = DataAccess.IfDbNull<int?>(row["allocationID"]),
				EmploymentGroupID = DataAccess.IfDbNull<int?>(row["employmentGroupID"]),
				Allocation = DataAccess.IfDbNull<decimal?>(row["allocation"])
			};
		}
		public OptionPlanningAllocationTable Clone()
		{
			return new OptionPlanningAllocationTable()
			{
				AllocationID = this.AllocationID,
				EmploymentGroupID = this.EmploymentGroupID,
				Allocation = this.Allocation
			};
		}
		public static List<OptionPlanningAllocationTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => OptionPlanningAllocationTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<OptionPlanningAllocationTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("allocationID", typeof(int));
			table.Columns.Add("employmentGroupID", typeof(int));
			table.Columns.Add("allocation", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.AllocationID, l.EmploymentGroupID, l.Allocation));
			return table;
		}
		public override string ToString()
		{
			//     Build format string
			string format = Utility.BuildFormatString(3);
			return string.Format(format,
				  AllocationID, EmploymentGroupID, Allocation);
		}
	}
	public class ClientOutcomeScenarioCarveOutTable
	{
		public int? ScenarioID { get; set; }    // 0
		public int? CarveOutID { get; set; }    // 1
		public decimal? Amount { get; set; }    // 2
		public static ClientOutcomeScenarioCarveOutTable FromDataRow(DataRow row)
		{
			return new ClientOutcomeScenarioCarveOutTable()
			{
				ScenarioID = DataAccess.IfDbNull<int?>(row["scenarioID"]),
				CarveOutID = DataAccess.IfDbNull<int?>(row["carveOutID"]),
				Amount = DataAccess.IfDbNull<decimal?>(row["amount"])
			};
		}
		public ClientOutcomeScenarioCarveOutTable Clone()
		{
			return new ClientOutcomeScenarioCarveOutTable()
			{
				ScenarioID = this.ScenarioID,
				CarveOutID = this.CarveOutID,
				Amount = this.Amount
			};
		}
		public static List<ClientOutcomeScenarioCarveOutTable> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => ClientOutcomeScenarioCarveOutTable.FromDataRow(r)).ToList();
		}
		public static DataTable ToTable(List<ClientOutcomeScenarioCarveOutTable> list)
		{
			var table = new DataTable();
			table.Columns.Add("scenarioID", typeof(int));
			table.Columns.Add("carveOutID", typeof(int));
			table.Columns.Add("amount", typeof(decimal));
			list.ForEach(l => table.Rows.Add(l.ScenarioID, l.CarveOutID, l.Amount));
			return table;
		}
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(3);
			return string.Format(format,
				ScenarioID, CarveOutID, Amount);
		}
	}
}
