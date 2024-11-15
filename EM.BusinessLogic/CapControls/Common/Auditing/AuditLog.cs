using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using System.IO;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls.Common.Auditing
{
	public class AuditLog
	{
		private List<AuditLogData> _dataItems;
		private List<AuditLogDetail> _detailItems;

		public int ClientId { get; set; }
		public int AuditLogId { get; set; }
		public int AuditTypeId { get; set; }
		public string ParentObjectTypeMnemonic { get; set; }
		public string ParentObjectTypeDescription { get; set; }
		public string ParentObjectId { get; set; }
		public string ParentObjectDescription { get; set; }
		public string AuditTypeMnemonic { get; set; }
		public string AuditTypeDescription { get; set; }
		public Guid AuditUserId { get; set; }
		public string AuditUserName { get; set; }
		public DateTime AuditDate { get; set; }
		public bool InternalAdmin { get; set; }
		public List<AuditLogData> AuditData { get { return _dataItems; } }
		public List<AuditLogDetail> AuditDetails { get { return _detailItems; } }
		public int CapTableVersionId { get; set; }

		public AuditLog()
		{
			_dataItems = new List<AuditLogData>();
			_detailItems = new List<AuditLogDetail>();
		} //AuditLog
		public AuditLog(int clientId, Guid userId, string auditTypeMnemonic, string parentObjectTypeMnemonic)
			: this()
		{
			ClientId = clientId;
			AuditUserId = userId;
			AuditTypeMnemonic = auditTypeMnemonic;
			ParentObjectTypeMnemonic = parentObjectTypeMnemonic;
		} //AuditLog
		public AuditLog(DataRow auditData)
			: this()
		{
			if (auditData == null)
				throw new ArgumentNullException("auditData");

			ClientId = Convert.ToInt32(auditData["clientId"], CultureInfo.InvariantCulture);
			AuditLogId = Convert.ToInt32(auditData["auditLogId"], CultureInfo.InvariantCulture);
			AuditTypeId = Convert.ToInt32(auditData["auditLogTypeId"], CultureInfo.InvariantCulture);
			ParentObjectTypeMnemonic = auditData["parentTypeMnemonic"].ToString();
			ParentObjectTypeDescription = auditData["parentTypeDescription"].ToString();
			ParentObjectId = Convert.ToString(auditData["parentObjectId"], CultureInfo.InvariantCulture);
			ParentObjectDescription = (auditData.IsNull("parentObjectDescription") ? string.Empty : auditData["parentObjectDescription"].ToString());
			AuditTypeMnemonic = auditData["auditLogTypeMnemonic"].ToString();
			AuditTypeDescription = auditData["auditLogTypeDescription"].ToString();
			AuditUserId = new Guid(auditData["auditUserId"].ToString());
			AuditUserName = auditData["auditUserName"].ToString();
			AuditDate = Convert.ToDateTime(auditData["auditDate"], CultureInfo.CurrentCulture);
			InternalAdmin = Convert.ToBoolean(auditData["internalAdmin"], CultureInfo.InvariantCulture);
			CapTableVersionId = Convert.ToInt32(auditData["capTableVersionId"], CultureInfo.InvariantCulture);
		} //AuditLog

		public string AuditDataXml
		{
			get
			{
				using (var sw = new StringWriter())
				using (var xw = new XmlTextWriter(sw))
				{
					xw.WriteStartElement("dataitems");
					foreach (AuditLogData data in _dataItems)
						xw.WriteRaw(data.ToXml());
					xw.WriteEndElement();
					return sw.ToString();
				} //using 
			}
		} //AuditDataXml

		public string DetailDataXml
		{
			get
			{
				using (var sw = new StringWriter())
				using (var xw = new XmlTextWriter(sw))
				{
					xw.WriteStartElement("details");
					foreach (AuditLogDetail detail in _detailItems)
						xw.WriteRaw(detail.ToXml());
					xw.WriteEndElement();
					return sw.ToString();
				} //using 
			}
		} //DetailDataXml

		[Trace]
		public string GetAuditDataValue(string dataMnemonic)
		{
			AuditLogData data = _dataItems.Find(d => d.DataTypeMnemonic == dataMnemonic);
			if (data != null && !string.IsNullOrEmpty(data.DataValue))
				return data.DataValue;
			else
				return string.Empty;
		}
	} //class

	public class AuditLogDetails : List<AuditLogDetail> { }
	public class AuditLogDataItems : List<AuditLogData> { }

	/// <summary>
	/// The parent object types that are tracked in the audit table.
	/// </summary>
	public static class AuditLogParentTypes
	{
		public static string SecuritySeries = "SEC_SERIES";
		public static string Ownership = "OWNERSHIP";
		public static string Client = "CLIENT";
		public static string OutcomeScenario = "OUTCOME_SCENARIO";
		public static string UserAccount = "USER_ACCT";
	} //AuditLogParentTypes

	/// <summary>
	/// The types (mnemonics) for audit log types
	/// </summary>
	public static class AuditLogTypes
	{
		public static string NewSecuritySeries = "NEW_SECURITY_SERIES";
		public static string ModifySecuritySeries = "MODIFY_SECURITY_SERIES";
		public static string IssueOwnership = "ISSUE_OWNERSHIP";
		public static string ModifyOwnership = "MODIFY_OWNERSHIP";
		public static string TransferOwnershipTo = "TRANSFER_OWNERSHIP_TO";
		public static string TransferOwnershipFrom = "TRANSFER_OWNERSHIP_FROM";
		public static string ExerciseNewOwnership = "EXERCISE_NEW_OWNERSHIP";
		public static string ExerciseOwnership = "EXERCISE_OWNERSHIP";
		public static string CancelOwnership = "CANCEL_OWNERSHIP";
		public static string ConvertOwnership = "CONVERT_OWNERSHIP";
		public static string RetentionTransferTo = "RET_TRANSFER_OWNERSHIP_TO";
		public static string RetentionTransferFrom = "RET_TRANSFER_OWNERSHIP_FROM";
		public static string ModifyClient = "MODIFY_CLIENT";
		public static string NewClient = "NEW_CLIENT";
		public static string ModifyClientPassword = "MODIFY_CLIENT_PASSWORD";
		public static string ModifyClientServices = "MODIFY_CLIENT_SERVICES";
		//OUTCOME SCENARIO
		public static string NewOutcomeScenario = "NEW_OUTCOME_SCENARIO";
		public static string ModifyOutcomeScenario = "MODIFY_OUTCOME_SCENARIO";
		public static string DeleteOutcomeScenario = "DELETE_OUTCOME_SCENARIO";
		public static string ExecuteOutcomeScenario = "EXECUTE_OUTCOME_SCENARIO";
		//User Maintenance
		public static string UserReactivate = "USER_REACTIVATE";
		public static string UserDeactivate = "USER_DEACTIVATE";
		public static string ResendNewUserEmail = "NEW_USER_EMAIL";
		public static string UnlockAccount = "USER_UNLOCK";
		public static string UserDisabled = "USER_DISABLED";
		public static string UserEnabled = "USER_ENABLED";
		public static string CapTableVersion = "CAP_TABLE_VERSION";
	} //class

	public static class AuditDetailTypes
	{
		public static string AccruedDividend = "ACCRUED_DIVIDEND";
		public static string AffiliateId = "CLIENT_AFF_ID";
		public static string AllowCancelExpired = "ALLOW_CANCEL_EXPIRED";
		public static string AllowExerciseBeforeVest = "ALLOW_EXERCISE_BEFORE_VEST";
		public static string AllowExercisePostVest = "ALLOW_EXERCISE_POST_VEST";
		public static string AllowRestricted = "ALLOW_RESTRICTED";
		public static string AntiDilution = "ANTI_DILUTION";
		public static string ApplyEquityAdjustment = "APPLY_EQUITY_ADJ";
		public static string AttachmentName = "ATTACH_NAME";
		public static string CallProvisionPrice = "CALL_PROV_PRICE";
		public static string CallProvisionVoluntary = "CALL_PROV_VOLUNTARY";
		public static string CancelDate = "CANCEL_DATE";
		public static string CancelOwnershipType = "CANCEL_OWNERSHIP_TYPE";
		public static string CapTableLastUpdate = "CAP_TABLE_DATE";
		public static string CapTableVersionName = "CAP_TABLE_VERSION_NAME";
		public static string CapTableVersionDate = "CAP_TABLE_VERSION_DATE";
		public static string CarveoutAllocations = "CARVEOUT_ALLOCATIONS";
		public static string CarveoutCustomDescription = "CARVEOUT_CUSTOM_DESCRIPTION";
		public static string CarveoutCustomPercent = "CARVEOUT_CUSTOM_PERCENT";
		public static string CarveoutFixed = "CARVEOUT_FIXED";
		public static string CarveoutPercent = "CARVEOUT_PERCENT";
		public static string CarveoutType = "CARVEOUT_TYPE";
		public static string CarveoutVariesType = "CARVEOUT_VARIES_TYPE";
		public static string CarveoutBasedOn = "CARVEOUT_BASED_ON";
		public static string CarveoutDistribution = "CARVEOUT_DISTRIBUTION";
		public static string CarveoutSchedules = "CARVEOUT_SCHEDULES";
		public static string CertificateId = "CERTIFICATE_ID";
		public static string CertificateName = "CERTIFICATE_NAME";
		public static string ClientAffiliateName = "CLIENT_AFF_NAME";
		public static string ClientProvidedId = "CLIENT_PROVIDED_ID";
		public static string ClientName = "CLIENT_NAME";
		public static string CloseDate = "CLOSE_DATE";
		public static string ConversionDate = "CONVERSION_DATE";
		public static string ConvertDividend = "CONVERT_DIVIDEND";
		public static string ConvDebtIssue = "CONV_DEBT_ISSUE";
		public static string ConvertibleConversionFactor = "CONVERTIBLE_CONVERSION_FACTOR";
		public static string ConvertibleConversionIssuePrice = "CONVERTIBLE_CONVERSION_ISSUE_PRICE";
		public static string ConvertibleConversionPrice = "CONVERTIBLE_CONVERSION_PRICE";
		public static string ConvertOwnershipType = "CONVERT_OWNERSHIP_TYPE";
		public static string ConvertShares = "CONVERT_SHARES";
		public static string ConvertSeriesName = "CONVERT_SERIES_NAME";
		public static string CostBasis = "COST_BASIS";
		public static string DaysInYear = "DAYS_IN_YEAR";
		public static string DebtCalcType = "DEBT_CALC_TYPE";
		public static string DebtCommencementDate = "DEBT_COMMENCEMENT_DATE";
		public static string DebtDefaultCommencementDate = "DEBT_DEFAULT_COMMENCEMENT_DATE";
		public static string DebtConvertAssumentInterest = "DEBT_CONVERT_ASSUME_INT";
		public static string DebtConvertDiscount = "DEBT_CONVERT_DISCOUNT";
		public static string DebtConvertPricePerShare = "DEBT_CONVERT_PPS";
		public static string DebtFrequency = "DEBT_FREQUENCY";
		public static string DebtInterestRate = "DEBT_INTEREST_RATE";
		public static string DebtIsAmortized = "DEBT_IS_AMORTIZED";
		public static string DebtOwnershipStartDate = "DEBT_OWNERSHIP_START_DATE";
		public static string DebtPaymentType = "DEBT_PAYMENT_TYPE";
		public static string DebtPrincipal = "DEBT_PRINCIPAL";
		public static string DebtTermDateBased = "DEBT_TERM_DATE_BASED";
		public static string DebtVariesOverTime = "DEBT_VARIES_OVER_TIME";
		public static string DebtMaturityDate = "DEBT_MATURITY_DATE";
		public static string DebtTerm = "DEBT_TERM";
		public static string DebtSchedule = "DEBT_SCHEDULE";
		public static string DividendHasDividends = "DIVIDEND_HAS_DIV";
		public static string DividendCalcType = "DIVIDEND_CALC_TYPE";
		public static string DividendDaysInYear = "DIVIDEND_DAY_YEARS";
		public static string DividendFixedPaymentPrice = "DIVIDEND_FIXED_PAYMENT_PRICE";
		public static string DividendFrequency = "DIVIDEND_FREQUENCY";
		public static string DividendMethod = "DIVIDEND_METHOD";
		public static string DividendPaidIn = "DIVIDEND_PAID_IN";
		public static string DividendPaidOnConvert = "DIVIDEND_PAID_ON_CONVERT";
		public static string DividendPaidOnLiquidation = "DIVIDEND_PAID_ON_LIQUIDATION";
		public static string DividendPaidOnRedemption = "DIVIDEND_PAID_ON_REDEMPTION";
		public static string DividendPaymentType = "DIVIDEND_PAYMENT_TYPE";
		public static string DividendPaysStockType = "DIVIDEND_PAYS_STOCK_TYPE";
		public static string DividendPaysType = "DIVIDEND_PAYS_TYPE";
		public static string DividendSchedule = "DIVIDEND_SCHEDULE";
		public static string DownRound = "DOWN_ROUND";
		public static string ExercisePrice = "EXERCISE_PRICE";
		public static string ExcludeExceptionReporting = "EXCLUDE_EXCEPTION_RPT";
		public static string ExpirationDate = "EXPIRE_DATE";
		public static string ExType = "EX_TYPE";
		public static string FairMarketValue = "FAIR_MKT_VALUE";
		public static string FixedCap = "FIXED_CAP";
		public static string Frequency = "FREQUENCY";
		public static string FromIssueId = "FROM_ISSUE_ID";
		public static string FrontLegend = "FRONT_LEGEND";
		public static string GeneralId = "GENERAL_ID";
		public static string GrantId = "GRANT_ID";
		public static string IncludeDivCap = "INCLUDE_DIV_CAP";
		public static string InterestCommencementDate = "INTEREST_COMM_DATE";
		public static string InvestorName = "INVESTOR_NAME";
		public static string IsLeadInvestor = "LEAD_INVESTOR";
		public static string IsParticipating = "IS_PARTICIPATING";
		public static string IsParticipationCap = "IS_PARTICIPATION_CAP";
		public static string IsPlaceholder = "IS_PLACEHOLDER";
		public static string IssueDate = "ISSUE_DATE";
		public static string IssueId = "ISSUE_ID";
		public static string IssueNotes = "ISSUE_NOTES";
		public static string LegalName = "LEGAL_NAME";
		public static string LiquidationHasLiqPref = "LIQUDIATION_HAS_LIQ_PREF";
		public static string LiquidationPrefLimit = "LIQUIDATION_PREF_LIMIT";
		public static string LiquidationPrefPrice = "LIQUIDATION_PREF_PRICE";
		public static string LiquidationPrefMethod = "LIQUIDATION_PREF_METHOD";
		public static string LiquidationPrefSchedule = "LIQUIDATION_SCHEDULES";
		public static string MoneyRaised = "MONEY_RAISED";
		public static string NewIssueId = "NEW_ISSUE_ID";
		public static string NonConvDebtIssue = "NON_CONV_DEBT_ISSUE";
		public static string NumberOfShares = "NUM_SHARES";
		public static string OptionPlanDaysVestAfterTerm = "OPTION_DAYS_VEST_AFTER_TERM";
		public static string OptionPlanExpireTime = "OPTION_EXPIRE_TIME";
		public static string OptionPlanExpireYears = "OPTION_EXPIRE_YEARS";
		public static string OptionPlanGrantType = "OPTION_GRANT_TYPE";
		public static string OptionPlanIsCurrent = "OPTION_IS_CURRENT";
		public static string OptionPlanTermDate = "OPTION_TERM_DATE";
		public static string OptionPlanTotalAuthorized = "OPTION_TOTAL_AUTH";
		public static string OptionPlanCurrentTotalAuthorized = "OPTION_TOTAL_AUTH_CURRENT";
		public static string OptionPlanTrackSharesOverTime = "OPTION_TRACK_SHARES_OVERTIME";
		public static string OptionPlanExercisedExpireDate = "OPTION_EXERCISED_EXPIRE_DATE";
		public static string OptionPlanExercisedVesting = "OPTION_EXERCISED_VESTING";
		public static string OriginalIssueId = "ORIG_ISSUE_ID";
		public static string OutcomeScenarioEnterpriseVal = "OS_ENTERPRISE_VALUE";
		public static string OutcomeScenarioExitDate = "OS_EXIT_DATE";
		public static string OutcomeScenarioName = "OS_SCENARIO_NAME";
		public static string OutstandingUnits = "OUTSTANDING_UNITS";
		public static string ParticipationCapMethod = "PARTICIPATION_CAP_METHOD";
		public static string ParValue = "PAR_VALUE";
		public static string PercentCap = "PERCENT_CAP";
		public static string PostMoneyPPS = "POST_MONEY_PPS";
		public static string PostMoneyTransDate = "POST_MONEY_TRANS_DATE";
		public static string PreMoneyValuation = "PRE_MONEY_VALUATION";
		public static string PricePerUnit = "PRICE_PER_UNIT";
		public static string RearLegend = "REAR_LEGEND";
		public static string RedemptionHasRights = "REDEMPTION_HAS_RED";
		public static string RedemptionMethod = "REDEMPTION_METHOD";
		public static string RedemptionPricePercent = "REDEMPTION_PRICE_PERCENT";
		public static string RedemptionSchedules = "REDEMPTION_SCHEDULES";
		public static string RedemptionVoluntary = "REDEMPTION_VOLUNTARY";
		public static string Restrictions = "RESTRICTIONS";
		public static string RightsIssued = "RIGHTS_ISSUED";
		public static string Rule144StartDate = "RULE_144_START_DATE";
		public static string SarsExerciseType = "SARS_EXERCISE_TYPE";
		public static string SarsExpireTime = "SARS_EXPIRE_TIME";
		public static string SarsExpireType = "SARS_EXPIRE_TYPE";
		public static string SarsInceptionDate = "SARS_INCEPTION_DATE";
		public static string SarsMaxIssuable = "SARS_MAX_ISSUABLE";
		public static string SarsTerminationDate = "SARS_TERM_DATE";
		public static string SarsType = "SARS_TYPE";
		public static string ScheduleId = "SCHEDULE_ID";
		public static string Seniority = "SENIORITY";
		public static string SeriesGuid = "SERIES_GUID";
		public static string SeriesId = "SERIES_ID";
		public static string SeriesIssueType = "SERIES_ISSUE_TYPE";
		public static string SeriesMacType = "SERIES_MAC_TYPE";
		public static string SeriesName = "SERIES_NAME";
		public static string SharesGranted = "SHARES_GRANTED";
		public static string ShowJurisdiction = "SHOW_JURISDICTION";
		public static string ShowParValue = "SHOW_PAR_VALUE";
		public static string TargetSeriesId = "TARGET_SERIES_ID";
		public static string TargetSeriesName = "TARGET_SERIES_NAME";
		public static string ToIssueId = "TO_ISSUE_ID";
		public static string TotalCostBasis = "TOTAL_COST_BASIS";
		public static string TrackMoney = "TRACK_MONEY";
		public static string TransactionId = "TRANSACTION_ID";
		public static string TransactionNotes = "TRANSACTION_NOTES";
		public static string TransferDate = "TRANSFER_DATE";
		public static string UnitsAuthorized = "UNITS_AUTH";
		public static string UnitsExercised = "UNITS_EXERCISED";
		public static string UnitsIssued = "UNITS_ISSUED";
		public static string UnitsToExercise = "UNITS_TO_EXERCISE";
		public static string UnitsToTransfer = "UNITS_TO_TRANSFER";
		public static string UnitsTransferred = "UNITS_TRANSFERRED";
		public static string UserId = "USER_ID";
		public static string UserName = "USER_NAME";
		public static string FirstName = "FIRST_NAME";
		public static string LastName = "LAST_NAME";
		public static string Email = "EMAIL_ADDRESS";
		public static string UserComment = "USER_COMMENT";
		public static string VestsOverTime = "VEST_OVER_TIME";
		public static string VestAccelerationVaries = "VEST_ACCEL_VARIES";
		public static string VestingAccelPercent = "VEST_ACCELERATION_PERCENT";
		public static string VestingStartDate = "VEST_START_DATE";
		public static string VestsOnChange = "VEST_ON_CHANGE";
		public static string VestingSchedules = "VEST_SCHEDULES";
		public static string VotingMultiple = "VOTING_MULTIPLE";
		public static string VotingRights = "VOTING_RIGHTS";
		public static string WarrantId = "WARRANT_ID";
		public static string WarrantExerciseExpiration = "WARRANT_EXERCISE_EXPIRATION";
		public static string WarrantExercisePrice = "WARRANT_EXERCISE_PRICE";
		public static string PasswordMinimumCharacters = "MIN_CHAR";
		public static string PasswordNumberUppercase = "NUM_UPPER";
		public static string PasswordNumberLowercase = "NUM_LOWER";
		public static string PasswordNumberSpecial = "NUM_SPECIAL";
		public static string PasswordNumberNumeric = "NUM_NUMERIC";
		public static string PasswordExpirationDays = "EXPIRATION_DAYS";
		public static string PasswordRetention = "PASS_RETENTION";
		public static string PasswordLockoutAttempts = "LOCKOUT_ATTEMPTS";
		public static string PasswordLockoutDuration = "LOCKOUT_DURATION";
		public static string SessionTimeout = "SESSION_TIMEOUT";
		public static string ClientServicesAdded = "CLIENT_SERVICES_ADDED";
		public static string ClientServicesRemoved = "CLIENT_SERVICES_REMOVED";
		public static string ClientServicesBillableAdded = "CLIENT_SERVICES_BILLABLE_ADDED";
		public static string ClientServicesBillableRemoved = "CLIENT_SERVICES_BILLABLE_REMOVED";
		public static string ClientStatusField = "CLIENT_INACTIVE";
		public static string ClientBillable = "CLIENT_BILLABLE";
		public static string ClientRebillOverride = "CLIENT_REBILL_OVERRIDE";
		public static string AccountInactivityDays = "ACCOUNT_INACTIVE_DAYS";
	} //class

} //namespace