using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common.Auditing;
using EM.BusinessLogic.CapControls.Schedules;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class IssueOwner
    {
        #region Properies
        public SecurityIssueTypes IssueTypeID { get; set; }
        public SecurityMacTypes MacTypeID { get; set; }
        public int ClientID { get; set; }
        public string IssueID { get; set; }
        public string SecuritySeriesID { get; set; }
        public int AffiliateID { get; set; }
        public decimal UnitsIssued { get; set; }
        public string ClientProvidedID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? CancelDate { get; set; }
        public DateTime? VestStartDate { get; set; }
        public DateTime? Rule144StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? NewGrantExpirationDefault { get; set; }
        public string LegalName { get; set; }
        public decimal? CostBasis { get; set; }
        public string ScheduleID { get; set; }
        public bool IsSchedulePublic { get; set; }
        public bool HasVesting { get; set; }
        public string IssueHolder { get; set; }
        public string GrantID { get; set; }
        public decimal? DebtIssued { get; set; }
        public bool vestAccelerationVaries { get; set; }
        public decimal? vestAccelerationPercent { get; set; }
        public Guid IssueGUID { get; set; }
        public bool CreateTrans { get; set; }
        public OptionGrantType? OptionPlanGrantType { get; set; }
        public string IssuanceNotes { get; set; }
        public bool HasIssuanceTransaction { get; set; }
        public bool IsPlaceholder { get; set; }
        public Guid UserGuid { get; set; }
        public string ExternalKey { get; set; }
        public SeriesIssueStatus Status { get; set; }
        public Guid AttachmentGroupId { get; set; }
        public DataProcedures.LedgerDetails LedgerDetail { get; set; }
        public SecuritySeriesInformation SecuritySeries { get; set; }
        public bool IsLeadInvestor { get; set; }
        #endregion //Properties

        public IssueOwner()
        {
            ScheduleID = "";
        }
        public IssueOwner(int curClientID, string curIssueID)
        {
            ClientID = curClientID;
            IssueID = curIssueID;
            ScheduleID = "";
        }

        /*
        [Transaction]
        public void Save(Guid userID, int capTableVersionId, AllClientData issueOwnerData = null, bool auditVesting = true)
        {
            bool forCreate = true;
            IssueOwner originalIssue = null;
            if (IssueID.HasValue)
            {
                forCreate = false;
                originalIssue = new IssueOwner(ClientID, IssueID.Value);
                originalIssue.MacTypeID = MacTypeID;
                originalIssue.Load(null, capTableVersionId, issueOwnerData);
            }

            DataAccess dt = new DataAccess();
            DataTable logging = null;

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", ClientID);
            paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
            paramList.Add("@nAffiliateID", AffiliateID);
            paramList.Add("@gUserID", userID);
            paramList.Add("@issuanceNotes", IssuanceNotes);
            paramList.Add("@bIsPlaceholder", IsPlaceholder);
            paramList.Add("@bIsLeadInvestor", IsLeadInvestor);
            paramList.Add("@capTableVersionId", capTableVersionId);

            if (IssueID != null)
                paramList.Add("@nIssueID", IssueID);

            if (CreateTrans)
                paramList.Add("@bCreateTrans", CreateTrans);

            if (ExternalKey != null)
                paramList.Add("@sExternalKey", ExternalKey);

            if (MacTypeID == SecurityMacTypes.Equity)
            {
                paramList.Add("@nUnitsIssued", UnitsIssued);

                if (!string.IsNullOrEmpty(ClientProvidedID))
                    paramList.Add("@sClientProvidedID", ClientProvidedID);

                paramList.Add("@dtOriginalIssueDate", IssueDate);

                if (CancelDate != null)
                    paramList.Add("@dtCancellationDate", CancelDate);

                if (HasVesting)
                    paramList.Add("@dtVestStartDate", VestStartDate);

                paramList.Add("@sLegalName", LegalName);

                if (CostBasis != null)
                    paramList.Add("@nCostBasis", CostBasis);

                if (vestAccelerationPercent != null)
                    paramList.Add("@nVestAccelerationPercent", vestAccelerationPercent);

                if (ScheduleID > 0)
                    paramList.Add("@nScheduleID", ScheduleID);

                paramList.Add("@dtRule144StartDate", Rule144StartDate);

                logging = dt.ReturnRecordset("spEditCertificate", paramList);
            }
            else if (MacTypeID == SecurityMacTypes.Option)
            {
                paramList.Add("@nUnitsIssued", UnitsIssued);
                paramList.Add("@dtOriginalIssueDate", IssueDate);

                if (CostBasis != null)
                    paramList.Add("@nExercisePrice", CostBasis);

                if (CancelDate != null)
                    paramList.Add("@dtCancellationDate", CancelDate);

                if (HasVesting)
                    paramList.Add("@dtVestStartDate", VestStartDate);

                if (ScheduleID > 0)
                    paramList.Add("@nScheduleID", ScheduleID);

                if (vestAccelerationPercent != null)
                    paramList.Add("@nVestAccelerationPercent", vestAccelerationPercent);

                paramList.Add("@bIsWarrant", false);

                if (GrantID != "")
                    paramList.Add("@sClientProvidedID", GrantID);

                paramList.Add("@dtExpirationDate", ExpirationDate);

                if (OptionPlanGrantType != null)
                    paramList.Add("@nOptionGrantTypeID", (int)OptionPlanGrantType);

                logging = dt.ReturnRecordset("spEditGrant", paramList);
            }
            else if (MacTypeID == SecurityMacTypes.Warrant)
            {
                paramList.Add("@nUnitsIssued", UnitsIssued);
                paramList.Add("@dtOriginalIssueDate", IssueDate);

                if (HasVesting)
                    paramList.Add("@dtVestStartDate", VestStartDate);

                if (ScheduleID > 0)
                    paramList.Add("@nScheduleID", ScheduleID);

                paramList.Add("@bIsWarrant", true);

                if (GrantID != "")
                    paramList.Add("@sClientProvidedID", GrantID);

                if (vestAccelerationPercent != null)
                    paramList.Add("@nVestAccelerationPercent", vestAccelerationPercent);

                paramList.Add("@dtExpirationDate", ExpirationDate);

                if (CancelDate != null)
                    paramList.Add("@dtCancellationDate", CancelDate);

                logging = dt.ReturnRecordset("spEditGrant", paramList);
            }
            else if (MacTypeID == SecurityMacTypes.ConDebt || MacTypeID == SecurityMacTypes.Debt)
            {
                paramList.Add("@nDebtIssued", DebtIssued);
                paramList.Add("@dtOriginalIssueDate", IssueDate);
                paramList.Add("@dtCommencementDate", VestStartDate);
                paramList.Add("@nIssueTypeID", (int)IssueTypeID);

                if (ClientProvidedID != "")
                    paramList.Add("@sClientProvidedID", ClientProvidedID);

                logging = dt.ReturnRecordset("spIssueDebt", paramList);
            }
            else if (MacTypeID == SecurityMacTypes.StockAppreciationRight)
            {
                paramList.Add("@nRightsIssued", UnitsIssued);
                paramList.Add("@nExercisePrice", CostBasis);
                paramList.Add("@dtOriginalIssueDate", IssueDate);
                paramList.Add("@dtExpirationDate", ExpirationDate);

                if (HasVesting)
                    paramList.Add("@dtVestStartDate", VestStartDate);

                paramList.Add("@sClientProvidedID", GrantID);

                if (vestAccelerationPercent != null)
                    paramList.Add("@nVestAccelerationPercent", vestAccelerationPercent);

                if (ScheduleID > 0)
                    paramList.Add("@nScheduleID", ScheduleID);

                logging = dt.ReturnRecordset("spIssueSAR", paramList);
            }

            UpdateSecuritySeriesPlaceholderOwnership(ClientID, SecuritySeriesID, null, userID, capTableVersionId);

            // *TODO: copy the staging attachments if any exist

            AuditLog log = new AuditLog(ClientID, userID, (forCreate ? AuditLogTypes.IssueOwnership : AuditLogTypes.ModifyOwnership), AuditLogParentTypes.Ownership);

            if (IssueID.HasValue)
                log.ParentObjectId = IssueID.Value;

            AddAuditLogDetails(originalIssue, log, capTableVersionId, includeVesting: auditVesting);

            if (logging != null && logging.Rows.Count > 0 && !IssueID.HasValue)
            {
                DataRow row = logging.Rows[0];
                EventLogItem eventItem = new EventLogItem("OWNERSHIP_ISSUE", ClientID, userID);
                eventItem.EventDetails.Add("UNITS_ISSUED", row["UnitsIssued"].ToString());
                eventItem.EventDetails.Add("SERIES_NAME", row["SecuritySeriesName"].ToString());
                eventItem.EventDetails.Add("CLIENT_PROVIDED_ID", row["ClientProvidedID"].ToString());
                eventItem.EventDetails.Add("CLIENT_AFF_NAME", row["ClientAffiliateName"].ToString());
                eventItem.EventDetails.Add("ISSUE_DATE", row["IssueDate"].ToString());
                EventLogs.LogEvent(eventItem);

                // Set the parent id from the new issuance (or the original issuance)
                log.ParentObjectId = Convert.ToInt32(row["IssueID"], CultureInfo.InvariantCulture);
            }
            IssueID = log.ParentObjectId;
            log.CapTableVersionId = capTableVersionId;
            AuditLogHelper.AddAuditLog(ClientID, userID, log);
        }
        */

        [Transaction]
        public void Load(Guid? issueGuid, int capTableVersionId, AllClientData clientData = null)
        {
            DataAccess da = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", ClientID);

            if (issueGuid != null)
                paramList.Add("@nIssueGUID", issueGuid);
            else
                paramList.Add("@nIssueID", IssueID);

            IsPlaceholder = IssueOwner.IsSeriesIssuePlaceholder(ClientID, IssueID, issueGuid);

            LedgerDetail = null;
            DataProcedures.LedgerDetails ledgerItem = null;
            if (MacTypeID.In(SecurityMacTypes.Equity, SecurityMacTypes.Option, SecurityMacTypes.Warrant))
            {
                var id = issueGuid == null ? IssueID : null;
                LedgerDetail = new DataProcedures.LedgerDetailsProcData(ClientID, clientData, capTableVersionId)
                    .spGetLedgerDetails(MacTypeID, issueID: id, issueGUID: issueGuid).FirstOrDefault();
                ledgerItem = LedgerDetail;
            }

            if (ledgerItem != null)
            {
                IsLeadInvestor = (ledgerItem.IsLeadInvestor == "Yes" ? true : false);
            }

            if (MacTypeID == SecurityMacTypes.Equity)
            {
                if (ledgerItem != null)
                {
                    LegalName = ledgerItem.IssueName;
                    UnitsIssued = ledgerItem.UnitsIssued ?? 0;
                    IssueDate = ledgerItem.IssueDate ?? default(DateTime);
                    CancelDate = ledgerItem.CancellationDate;
                    IssueID = ledgerItem.IssueID ?? "";
                    IssueGUID = ledgerItem.IssueGUID ?? Guid.Empty;
                    VestStartDate = ledgerItem.VestStartDate;
                    CostBasis = ledgerItem.CostBasis ?? 0;
                    if (!string.IsNullOrEmpty(ledgerItem.ScheduleID))
                    {
                        ScheduleID = ledgerItem.ScheduleID;
                        IsSchedulePublic = ledgerItem.IsPublic ?? false;
                    }
                    vestAccelerationVaries = ledgerItem.VestAccelerationVaries ?? false;
                    vestAccelerationPercent = ledgerItem.VestAccelerationPercent ?? 0;
                    IssueTypeID = (SecurityIssueTypes)(ledgerItem.SecurityIssueTypeID ?? 0);
                    SecuritySeriesID = ledgerItem.SecuritySeriesID;
                    IssueHolder = ledgerItem.IssueHolder;
                    ClientProvidedID = ledgerItem.IssueNumber;
                    AffiliateID = ledgerItem.AffiliateID.Value;
                }

                if (!string.IsNullOrEmpty(IssueID))
                {
                    paramList.Clear();
                    paramList.Add("@clientId", ClientID);
                    paramList.Add("@issueId", IssueID); //203722
                    using (var dt = da.ReturnRecordset("spGetSeriesIssueInformation", paramList))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            if (!dt.Rows[0].IsNull("originalIssueDate"))
                                Rule144StartDate = Convert.ToDateTime(dt.Rows[0]["originalIssueDate"]);
                        }
                    } //using DataTable
                }
            }
            else if (MacTypeID == SecurityMacTypes.Option)
            {
                if (ledgerItem != null)
                {

                    IssueID = ledgerItem.IssueID ?? "";
                    IssueGUID = ledgerItem.IssueGUID ?? Guid.Empty;

                    UnitsIssued = ledgerItem.UnitsIssued ?? 0;
                    IssueDate = ledgerItem.IssueDate ?? default(DateTime);
                    CancelDate = ledgerItem.CancellationDate;
                    VestStartDate = ledgerItem.VestStartDate;
                    CostBasis = ledgerItem.ExercisePrice;
                    if (!string.IsNullOrEmpty(ledgerItem.ScheduleID))
                    {
                        ScheduleID = ledgerItem.ScheduleID;
                        IsSchedulePublic = ledgerItem.IsPublic ?? false;
                    }

                    vestAccelerationVaries = ledgerItem.VestAccelerationVaries ?? false;
                    vestAccelerationPercent = ledgerItem.VestAccelerationPercent;

                    GrantID = ledgerItem.IssueNumber ?? "";

                    IssueTypeID = (SecurityIssueTypes)(ledgerItem.SecurityIssueTypeID ?? 0);
                    SecuritySeriesID = ledgerItem.SecuritySeriesID;
                    IssueHolder = ledgerItem.IssueHolder;
                    ClientProvidedID = ledgerItem.IssueNumber;
                    AffiliateID = ledgerItem.AffiliateID.Value;
                    ExpirationDate = ledgerItem.ExpirationDate;
                    NewGrantExpirationDefault = ledgerItem.NewGrantExpirationDefault ?? default(DateTime);

                    if (ledgerItem.OptionGrantTypeID.HasValue)
                    {
                        OptionPlanGrantType = (OptionGrantType)ledgerItem.OptionGrantTypeID.Value;
                    }
                }
            }
            else if (MacTypeID == SecurityMacTypes.Warrant)
            {
                if (ledgerItem != null)
                {
                    IssueID = ledgerItem.IssueID ?? "";
                    IssueGUID = ledgerItem.IssueGUID ?? Guid.Empty;

                    UnitsIssued = ledgerItem.UnitsIssued ?? 0;
                    IssueDate = ledgerItem.IssueDate ?? default(DateTime);
                    CancelDate = ledgerItem.CancellationDate;
                    VestStartDate = ledgerItem.VestStartDate;
                    CostBasis = ledgerItem.ExercisePrice;
                    if (!string.IsNullOrEmpty(ledgerItem.ScheduleID))
                    {
                        ScheduleID = ledgerItem.ScheduleID;
                        IsSchedulePublic = ledgerItem.IsPublic ?? false;
                    }
                    vestAccelerationVaries = ledgerItem.VestAccelerationVaries ?? false;
                    vestAccelerationPercent = ledgerItem.VestAccelerationPercent;
                    GrantID = ledgerItem.IssueNumber ?? "";
                    IssueTypeID = (SecurityIssueTypes)(ledgerItem.SecurityIssueTypeID ?? 0);

                    SecuritySeriesID = ledgerItem.SecuritySeriesID;
                    IssueHolder = ledgerItem.IssueHolder;
                    ClientProvidedID = ledgerItem.IssueNumber;
                    AffiliateID = ledgerItem.AffiliateID.Value;
                    ExpirationDate = ledgerItem.ExpirationDate;
                    NewGrantExpirationDefault = ledgerItem.NewGrantExpirationDefault ?? default(DateTime);
                }
            }
            else if (MacTypeID == SecurityMacTypes.ConDebt || MacTypeID == SecurityMacTypes.Debt)
            {
                DataTable dt = da.ReturnRecordset("spGetConDebtInformation", paramList);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    IssueID = row["issueID"].ToString();
                    IssueGUID = new Guid(row["issueGUID"].ToString());

                    DebtIssued = Convert.ToDecimal(row["debtIssued"]);
                    IssueDate = Convert.ToDateTime(row["originalIssueDate"]);
                    CancelDate = (row["cancellationDate"] != DBNull.Value) ? (DateTime?)Convert.ToDateTime(row["cancellationDate"]) : null;
                    SecuritySeriesID = row["securitySeriesID"].ToString();
                    AffiliateID = (int)row["affiliateID"];
                    ClientProvidedID = row["clientProvidedID"].ToString();
                    IssueHolder = row["issueHolder"].ToString();
                    VestStartDate = Convert.ToDateTime(row["vestStartDate"]);
                    IsLeadInvestor = (row.IsNull("isLeadInvestor") ? false : Convert.ToBoolean(row["isLeadInvestor"]));
                }
            }
            else if (MacTypeID == SecurityMacTypes.StockAppreciationRight)
            {
                DataTable dt = da.ReturnRecordset("spGetSARIssue", paramList);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    IssueID = row["issueID"].ToString();
                    IssueGUID = new Guid(row["issueGUID"].ToString());

                    SecuritySeriesID = row["securitySeriesID"].ToString();
                    AffiliateID = (int)row["affiliateID"];

                    IssueHolder = row["issueHolder"].ToString();

                    UnitsIssued = Convert.ToDecimal(row["unitsIssued"]);
                    IssueDate = Convert.ToDateTime(row["originalIssueDate"]);
                    CancelDate = (row["cancellationDate"] != DBNull.Value) ? (DateTime?)Convert.ToDateTime(row["cancellationDate"]) : null;
                    ExpirationDate = Convert.ToDateTime(row["expirationDate"]);
                    CostBasis = Convert.ToDecimal(row["exercisePrice"]);

                    if (row["vestStartDate"] != DBNull.Value)
                    {
                        VestStartDate = Convert.ToDateTime(row["vestStartDate"]);
                    }

                    if (row["clientProvidedID"] != DBNull.Value)
                    {
                        GrantID = row["clientProvidedID"].ToString();
                    }

                    if (row["scheduleID"] != DBNull.Value)
                    {
                        ScheduleID = Convert.ToString(row["scheduleID"]);
                        IsSchedulePublic = Convert.ToBoolean(row["isPublic"]);
                    }

                    vestAccelerationVaries = Convert.ToBoolean(row["vestAccelerationVaries"]);

                    if (row["vestAccelerationPercent"] != DBNull.Value)
                    {
                        vestAccelerationPercent = Convert.ToDecimal(row["vestAccelerationPercent"]);
                    }

                    IsLeadInvestor = (row.IsNull("isLeadInvestor") ? false : Convert.ToBoolean(row["isLeadInvestor"]));
                }
            }

            if (!string.IsNullOrEmpty(IssueID))
            {
                paramList.Clear();
                paramList.Add("@clientId", ClientID);
                paramList.Add("@issueId", IssueID);
                using (DataTable dt = da.ReturnRecordset("spGetSeriesIssueNotes", paramList))
                {
                    if (dt.Rows.Count > 0)
                    {
                        HasIssuanceTransaction = true;
                        if (!dt.Rows[0].IsNull("notes"))
                            IssuanceNotes = dt.Rows[0]["notes"].ToString();
                    }
                } //using DataTable
            }
        }

        /*
        [Transaction]
        public void Delete(Guid userId, int capTableVersionId, bool updatePlaceholderOwnership = false)
        {
            DataAccess da = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", ClientID);
            paramList.Add("@nIssueID", IssueID);
            paramList.Add("@gUserID", userId);
            paramList.Add("@capTableVersionId", capTableVersionId);
            da.ExecuteQuery("spDeleteIssue", paramList, false);

            // If requested, we need to update the placeholder ownership for the associated
            // securitiy series
            if (updatePlaceholderOwnership)
                UpdateSecuritySeriesPlaceholderOwnership(ClientID, SecuritySeriesID, null, userId, capTableVersionId);
        }
        */

        [Transaction]
        public void Cancel(int capTableVersionId, string issueHolder = null)
        {
            DataAccess da = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", ClientID);
            paramList.Add("@nIssueID", IssueID);
            paramList.Add("@capTableVersionId", capTableVersionId);

            string parentObjectDesc = string.Empty;
            if (!string.IsNullOrEmpty(IssueID) && String.IsNullOrEmpty(issueHolder))
            {
                IssueOwner owner = new IssueOwner(ClientID, IssueID);
                owner.MacTypeID = MacTypeID;
                owner.Load(null, capTableVersionId);
                parentObjectDesc = owner.IssueHolder;
            }

            AuditLog log = new AuditLog()
            {
                AuditTypeMnemonic = AuditLogTypes.CancelOwnership,
                AuditUserId = UserGuid,
                ClientId = ClientID,
                ParentObjectTypeMnemonic = AuditLogParentTypes.Ownership,
                ParentObjectId = IssueID,
                ParentObjectDescription = parentObjectDesc,
                CapTableVersionId = capTableVersionId
            };
            log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueId, OldValue = string.Empty, NewValue = IssueID.ToString(), IsVisibleOnUI = false });

            if (!String.IsNullOrEmpty(IssuanceNotes))
            {
                paramList.Add("@sTransactionNotes", IssuanceNotes);
                log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TransactionNotes, OldValue = string.Empty, NewValue = IssuanceNotes });
            }
            paramList.Add("@dtCancellationDate", CancelDate);

            if (CancelDate.HasValue)
                log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelDate, OldValue = string.Empty, NewValue = CancelDate.Value.ToShortDateString() });

            paramList.Add("@gUserID", UserGuid);

            if (MacTypeID == SecurityMacTypes.Equity)
            {
                da.ExecuteQuery("spEditCertificateCancellation", paramList, false);

                log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelOwnershipType, OldValue = string.Empty, NewValue = "Certificate" });
            }
            else
            {
                paramList.Add("@bIsWarrant", (MacTypeID == SecurityMacTypes.Warrant));
                paramList.Add("@bIsSARs", (MacTypeID == SecurityMacTypes.StockAppreciationRight));
                da.ExecuteQuery("spEditGrantCancellation", paramList, false);

                log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesMacType, OldValue = string.Empty, NewValue = SecuritySeriesInformation.GetSeriesMacTypeDescription(MacTypeID) });
                log.AuditDetails.Add(new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelOwnershipType, OldValue = string.Empty, NewValue = "Grant" });
            }

            AuditLogHelper.AddAuditLog(log.ClientId, log.AuditUserId, log);
        }

        [Transaction]
        public void Activate()
        {
            DataAccess da = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();

            paramList.Add("@nClientID", ClientID);
            paramList.Add("@nIssueID", IssueID);
            if (!String.IsNullOrEmpty(IssuanceNotes))
            {
                paramList.Add("@sTransactionNotes", IssuanceNotes);
            }
            paramList.Add("@gUserID", UserGuid);

            paramList.Add("@bIsWarrant", (MacTypeID == SecurityMacTypes.Warrant));
            paramList.Add("@bIsSARs", (MacTypeID == SecurityMacTypes.StockAppreciationRight));
            da.ExecuteQuery("spEditGrantActivate", paramList, false);
        }
        /// <summary>
        /// Used to determine if the issue is a placeholder
        /// </summary>
        [Transaction]
        public static bool IsSeriesIssuePlaceholder(int clientId, string issueId, Guid? issueGuid)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            if (issueGuid.HasValue)
                paramList.Add("@gIssueGUID", issueGuid.Value);
            else
                paramList.Add("@nIssueID", issueId);

            return ((new DataAccess()).ExecuteQuery("spIsSeriesIssuePlaceholder", paramList, true) == 1);
        } //IsSeriesIssuePlaceholder	

        /// <summary>
        /// Returns an IssueOwner object based on the passed in security series.  This is used to set the properties
        /// based on the security series for the ownership
        /// </summary>
        [Transaction]
        public static IssueOwner BuildIssueOwnerFromSecuritySeries(int clientId, SecuritySeriesInformation seriesInfo, string issueId, int placeholderInvestorId)
        {
            // We do not create an issuance for carve out
            if (seriesInfo.IssueTypeID == SecurityIssueTypes.CarveOut)
                return null;

            DateTime defaultDate = new DateTime(1900, 1, 1);
            DateTime expireDate = new DateTime(2099, 12, 31);

            IssueOwner owner = new IssueOwner() { ClientID = clientId, SecuritySeriesID = seriesInfo.SecuritySeriesID, IssueDate = defaultDate, IsPlaceholder = true };
            owner.AffiliateID = placeholderInvestorId;
            owner.UnitsIssued = seriesInfo.SeriesSummaryOutstandingUnits.GetValueOrDefault(0);

            if (!string.IsNullOrEmpty(issueId))
                owner.IssueID = issueId;

            if (seriesInfo.IssueTypeID == SecurityIssueTypes.Common || seriesInfo.IssueTypeID == SecurityIssueTypes.CommonUnits ||
                seriesInfo.IssueTypeID == SecurityIssueTypes.RestrictedStock || seriesInfo.IssueTypeID == SecurityIssueTypes.RestrictedUnits)
            {
                owner.CostBasis = 0;
                owner.Rule144StartDate = null;
                owner.MacTypeID = SecurityMacTypes.Equity;
                owner.LegalName = "Other Investors";
            }
            else if (seriesInfo.IssueTypeID == SecurityIssueTypes.PreferredStock || seriesInfo.IssueTypeID == SecurityIssueTypes.PreferredUnits)
            {
                owner.CostBasis = seriesInfo.SeriesSummaryOutstandingUnits.GetValueOrDefault(0) * seriesInfo.PricePerUnit;
                owner.IssueDate = seriesInfo.ClosedDate;
                owner.Rule144StartDate = null;
                owner.MacTypeID = SecurityMacTypes.Equity;
                owner.LegalName = "Other Investors";
            }
            else if (seriesInfo.IssueTypeID == SecurityIssueTypes.Warrant)
            {
                owner.ExpirationDate = expireDate;
                owner.MacTypeID = SecurityMacTypes.Warrant;
            }
            else if (seriesInfo.IssueTypeID == SecurityIssueTypes.OptionPlan)
            {
                owner.CostBasis = seriesInfo.POExercisePrice;
                owner.HasVesting = true;
                owner.VestStartDate = defaultDate;
                owner.ExpirationDate = expireDate;
                owner.MacTypeID = SecurityMacTypes.Option;
            }
            else if (seriesInfo.IssueTypeID == SecurityIssueTypes.StockAppreciationRight)
            {
                owner.CostBasis = seriesInfo.POExercisePrice;
                owner.HasVesting = true;
                owner.VestStartDate = defaultDate;
                owner.ExpirationDate = expireDate;
                owner.MacTypeID = SecurityMacTypes.StockAppreciationRight;
            }
            else if (seriesInfo.IssueTypeID == SecurityIssueTypes.Debt || seriesInfo.IssueTypeID == SecurityIssueTypes.ConDebt)
            {
                owner.IssueDate = seriesInfo.DebtDefaultCommencementDate;
                owner.DebtIssued = seriesInfo.SeriesSummaryOutstandingUnits.GetValueOrDefault(0);
                owner.VestStartDate = seriesInfo.DebtDefaultCommencementDate;
                owner.MacTypeID = (seriesInfo.IssueTypeID == SecurityIssueTypes.Debt ? SecurityMacTypes.Debt : SecurityMacTypes.ConDebt);
                owner.IssueTypeID = seriesInfo.IssueTypeID;
            }
            return owner;
        } //BuildIssueOwnerFromSecuritySeries

        [Transaction]
        public static IssueOwner GetSeriesIssuePlaceholder(int clientId, string securitySeriesId)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@nSecuritySeriesID", securitySeriesId);
            using (DataTable dt = (new DataAccess()).ReturnRecordset("spGetSeriesIssuePlaceholder", paramList))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    IssueOwner owner = new IssueOwner() { ClientID = clientId, SecuritySeriesID = securitySeriesId };
                    owner.IssueID = Convert.ToString(row["issueID"], CultureInfo.InvariantCulture);
                    owner.AffiliateID = Convert.ToInt32(row["affiliateID"], CultureInfo.InvariantCulture);
                    owner.UnitsIssued = Convert.ToDecimal(row["unitsIssued"], CultureInfo.InvariantCulture);
                    owner.IsPlaceholder = Convert.ToBoolean(row["isPlaceholder"], CultureInfo.InvariantCulture);
                    if (!row.IsNull("debtIssued"))
                        owner.DebtIssued = (decimal)row["debtIssued"];
                    return owner;
                }
                else
                    return null;
            } //using DataTable
        } //GetSeriesIssuePlaceholder


        /*
        /// <summary>
        /// This updates the placeholder ownership record for the security series.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="securitySeriesId"></param>
        /// <param name="originalOutstanding"></param>
        /// <param name="newOutstanding"></param>
        [Transaction]
        public static void UpdateSecuritySeriesPlaceholderOwnership(int clientId, string securitySeriesId, decimal? unitsIssued, Guid userId, int capTableVersionId)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@nSecuritySeriesID", securitySeriesId);
            paramList.Add("@capTableVersionId", capTableVersionId);
            if (unitsIssued.HasValue)
                paramList.Add("@nUnitsIssued", unitsIssued.Value);

            // If a placeholder id and units are returned, then we need to recreate the ownership record for the placeholder
            // investor.
            using (DataTable results = (new DataAccess()).ReturnRecordset("spEditPlaceholderOwnership", paramList))
            {
                if (results != null && results.Rows.Count > 0)
                {
                    int placeholderId = (results.Rows[0].IsNull("affiliateID") ? 0 : Convert.ToInt32(results.Rows[0]["affiliateID"], CultureInfo.InvariantCulture));
                    decimal? placeholderUnits = (results.Rows[0].IsNull("unitsIssued") ? null : (decimal?)results.Rows[0]["unitsIssued"]);

                    if (placeholderId > 0 && placeholderUnits.GetValueOrDefault(0) > 0)
                    {
                        SecuritySeriesInformation securitySeries = new SecuritySeriesInformation() { ClientID = clientId, SecuritySeriesID = securitySeriesId, SeriesSummaryOutstandingUnits = placeholderUnits };
                        securitySeries.Load(securitySeriesId, null, capTableVersionId);
                        IssueOwner owner = IssueOwner.BuildIssueOwnerFromSecuritySeries(clientId, securitySeries, null, placeholderId);
                        owner.Save(userId, capTableVersionId);
                    }
                }
            } //using DataTable
        } //UpdateSecuritySeriesPlaceholderOwnership

        */

        [Transaction]
        public static int GetIssueIdFromGuid(int clientId, Guid issueGuid)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@gIssueGUID", issueGuid);
            return ((new DataAccess()).ExecuteQuery("spGetSeriesIssueId", paramList, true));
        } //GetIssueIdFromGuid

        /// <summary>
        /// Returns the affiliate name associated with a given client and issue id
        /// </summary>
        [Transaction]
        public static string GetIssueAffiliateName(int clientId, int issueId)
        {
            if (clientId == 0 || issueId == 0)
                return string.Empty;

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@nIssueID", issueId);
            using (DataTable dt = (new DataAccess()).ReturnRecordset("spGetInvestorName", paramList))
            {
                if (dt != null && dt.Rows.Count > 0 && !dt.Rows[0].IsNull("InvestorName"))
                    return dt.Rows[0]["InvestorName"].ToString();
                else
                    return string.Empty;
            } //using DataTable
        } //GetIssueAffiliateName

        [Transaction]
        public static void UpdateInvestorOwnershipLegalName(int clientId, int affiliateId, string legalName, Guid userId)
        {
            if (!string.IsNullOrEmpty(legalName))
                legalName = legalName.Trim();

            if (clientId == 0 || affiliateId == 0 || string.IsNullOrEmpty(legalName))
                return;

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@nAffiliateID", affiliateId);
            paramList.Add("@sLegalName", legalName);
            using (DataTable results = (new DataAccess()).ReturnRecordset("spUpdateInvestorOwnershipLegalName", paramList))
            {
                if (results != null && results.Rows.Count > 0)
                {
                    AuditLog log = null;
                    AuditLogDetail detail = null;
                    foreach (DataRow row in results.Rows)
                    {
                        log = new AuditLog(Convert.ToInt32(row["clientId"]), userId, AuditLogTypes.ModifyOwnership, AuditLogParentTypes.Ownership)
                        { ParentObjectId = Convert.ToString(row["issueId"]), ParentObjectDescription = legalName };
                        detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.LegalName };
                        detail.SetValues(row["oldName"].ToString(), legalName);
                        //log.CapTableVersionId = CapControlsState.CurrentCapTableVersion.VersionID;
                        log.CapTableVersionId = 0;
                        log.AuditDetails.Add(detail);

                        AuditLogHelper.AddAuditLog(log.ClientId, userId, log);
                    } //foreach DataRow
                }
            } //using DataTable
        } //UpdateInvestorOwnershipLegalName

        [Transaction]
        public static List<DebtDetail> GetDebtIssued(int clientId, int capTableVersionId)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@bIsActive", true);
            paramList.Add("@capTableVersionId", capTableVersionId);
            using (DataTable results = (new DataAccess()).ReturnRecordset("spGetConDebtDetails", paramList))
            {
                List<DebtDetail> details = new List<DebtDetail>();
                foreach (DataRow row in results.Rows)
                {
                    details.Add(new DebtDetail
                    {
                        ClientID = Convert.ToInt32(row["clientID"]),
                        SecuritySeriesGUID = new Guid(row["securitySeriesGuid"].ToString()),
                        SeriesID = row["securitySeriesID"].ToString(),
                        DebtDesc = row["debtName"].ToString(),
                        DebtIssued = DataAccess.IfDbNull<decimal>(row["debtIssued"], 0)
                    });
                } //foreach

                return details.GroupBy(d => new { d.SeriesID, d.ClientID, d.SecuritySeriesGUID, d.DebtDesc }).Select(g => new DebtDetail()
                {
                    SeriesID = g.Key.SeriesID,
                    ClientID = g.Key.ClientID,
                    SecuritySeriesGUID = g.Key.SecuritySeriesGUID,
                    DebtDesc = g.Key.DebtDesc,
                    DebtIssued = g.Sum(a => a.DebtIssued)
                }).OrderBy(d => d.DebtDesc).ToList();
            } //using DataTable
        } //GetDebtIssued

        [Transaction]
        public static List<DebtDetail> GetOutstandingDebt(int clientId, DateTime calcDate, int capTableVersionId)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@dtCalcDate", calcDate);
            paramList.Add("@bShowAll", true);
            paramList.Add("@capTableVersionId", capTableVersionId);
            using (DataTable results = (new DataAccess()).ReturnRecordset("spGetSeriesDebtDetail", paramList))
            {
                AllClientData clientData = new AllClientData(clientId, capTableVersionId);
                clientData.PullData(typeof(ScheduleList));

                List<DebtDetail> details = new List<DebtDetail>();
                DebtDetail detail = null;
                DebtScheduleList dsl = null;
                DateTime startDate;
                DateTime maturityDate;
                foreach (DataRow row in results.Rows)
                {
                    detail = new DebtDetail
                    {
                        ClientID = Convert.ToInt32(row["clientID"]),
                        SecuritySeriesGUID = new Guid(row["securitySeriesGuid"].ToString()),
                        SeriesID = row["securitySeriesID"].ToString(),
                        DebtDesc = row["debtName"].ToString(),
                        NonPlaceholderIssuanceCount = DataAccess.IfDbNull<int>(row["nonPlaceholderIssuances"], 0),
                        StartDate = Convert.ToDateTime(row["comDate"]),
                        OustandingDebtValue = (DataAccess.IfDbNull<decimal>(row["principal"], 0) - DataAccess.IfDbNull<decimal>(row["debtConverted"], 0))
                    };

                    dsl = new DebtScheduleList();
                    dsl.LoadSchedule(clientId, detail.SeriesID, capTableVersionId, detail.StartDate, ScheduleTypes.Debt, null, null, clientData);

                    startDate = dsl.DebtSchedule[0].StartDate.Date;
                    maturityDate = dsl.DebtSchedule[dsl.DebtSchedule.Count - 1].EndDate.Date;

                    // Only include the debt if the maturity date is greater than or equal to the calc date and the start date is not greater than the calc date.
                    if (maturityDate >= calcDate.Date && !(startDate > calcDate.Date))
                    {
                        details.Add(detail);
                    }
                } //foreach

                return details.GroupBy(d => new { d.SeriesID, d.ClientID, d.SecuritySeriesGUID, d.DebtDesc, d.NonPlaceholderIssuanceCount }).Select(g => new DebtDetail()
                {
                    SeriesID = g.Key.SeriesID,
                    ClientID = g.Key.ClientID,
                    SecuritySeriesGUID = g.Key.SecuritySeriesGUID,
                    DebtDesc = g.Key.DebtDesc,
                    NonPlaceholderIssuanceCount = g.Key.NonPlaceholderIssuanceCount,
                    OustandingDebtValue = g.Sum(a => a.OustandingDebtValue)
                }).OrderBy(d => d.DebtDesc).ToList();
            } //using DataTable
        } //GetOutstandingDebt

        [Transaction]
        public static SeriesIssueLeadInvestorMapping GetSeriesLeadInvestors(int clientId, List<int> issues, int capTableVersionId)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", clientId);
            paramList.Add("@capTableVersionId", capTableVersionId);
            paramList.Add("@xIssues", CapWebHelper.ListToXml<int>(issues, "issues", "issue", "id"));
            using (DataSet results = (new DataAccess()).ReturnDataset("spGetSeriesIssueLeadInvestors", paramList))
            {
                return new SeriesIssueLeadInvestorMapping(results);
            } //using DataSet
        }

        [Trace]
        private void AddAuditLogDetails(IssueOwner originalIssue, AuditLog log, int capTableVersionId, bool includeVesting = true)
        {
            try
            {
                AuditLogDetail detail = null;
                decimal? oldDecimal = null;
                bool? oldBoolean = null;

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesId, IsVisibleOnUI = false };
                detail.SetValues((originalIssue == null ? string.Empty : originalIssue.SecuritySeriesID.ToString()), SecuritySeriesID.ToString());
                log.AuditDetails.Add(detail);

                string origSeriesName = string.Empty;
                string newSeriesName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, SecuritySeriesID, Guid.Empty);
                if (originalIssue != null && !string.IsNullOrEmpty(SecuritySeriesID))
                {
                    origSeriesName = newSeriesName;
                    if (!string.IsNullOrEmpty(SecuritySeriesID) && originalIssue.SecuritySeriesID != SecuritySeriesID)
                        origSeriesName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, originalIssue.SecuritySeriesID, Guid.Empty);
                }

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesName };
                detail.SetValues(origSeriesName, newSeriesName);
                log.AuditDetails.Add(detail);

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.AffiliateId, IsVisibleOnUI = false };
                detail.SetValues((originalIssue == null ? string.Empty : originalIssue.AffiliateID.ToString()), AffiliateID.ToString());
                log.AuditDetails.Add(detail);

                string origAffiliateName = string.Empty;
                string newAffiliateName = InvestorInformation.GetAffiliateName(log.ClientId, AffiliateID);
                if (originalIssue != null)
                    origAffiliateName = InvestorInformation.GetAffiliateName(log.ClientId, originalIssue.AffiliateID);

                log.ParentObjectDescription = newAffiliateName;

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.InvestorName };
                detail.SetValues(origAffiliateName, newAffiliateName);
                log.AuditDetails.Add(detail);

                oldBoolean = null;
                if (originalIssue != null)
                    oldBoolean = originalIssue.IsPlaceholder;
                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IsPlaceholder, IsVisibleOnUI = false };
                detail.SetBooleanValues(oldBoolean, IsPlaceholder);
                log.AuditDetails.Add(detail);

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesMacType, IsVisibleOnUI = false };
                detail.SetValues((originalIssue == null ? string.Empty : SecuritySeriesInformation.GetSeriesMacTypeDescription(originalIssue.MacTypeID)), SecuritySeriesInformation.GetSeriesMacTypeDescription(MacTypeID));
                log.AuditDetails.Add(detail);

                oldBoolean = null;
                if (originalIssue != null)
                    oldBoolean = originalIssue.IsLeadInvestor;
                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IsLeadInvestor, IsVisibleOnUI = true };
                detail.SetBooleanValues(oldBoolean, IsLeadInvestor);
                log.AuditDetails.Add(detail);


                if (MacTypeID == SecurityMacTypes.Equity)
                {
                    oldDecimal = null;
                    if (originalIssue != null)
                        oldDecimal = originalIssue.UnitsIssued;
                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.NumberOfShares };
                    detail.SetValues(oldDecimal, UnitsIssued);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CostBasis };
                    detail.SetCurrencyValues((originalIssue == null ? null : originalIssue.CostBasis), CostBasis);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueDate };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssueDate.ToShortDateString()), IssueDate.ToShortDateString());
                    log.AuditDetails.Add(detail);

                    if (IssueTypeID != SecurityIssueTypes.PreferredStock || IssueTypeID != SecurityIssueTypes.PreferredUnits)
                    {
                        detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingStartDate };
                        detail.SetValues((originalIssue == null ? null : originalIssue.VestStartDate), VestStartDate);
                        log.AuditDetails.Add(detail);
                    }

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.LegalName };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.LegalName), LegalName);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingAccelPercent };
                    detail.SetValues((originalIssue == null ? null : originalIssue.vestAccelerationPercent), vestAccelerationPercent);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ScheduleId, IsVisibleOnUI = false };
                    detail.SetValues((originalIssue == null ? "0" : originalIssue.ScheduleID.ToString()), ScheduleID.ToString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.Rule144StartDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.Rule144StartDate), Rule144StartDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.GeneralId };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.ClientProvidedID), ClientProvidedID);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.CancelDate), CancelDate);
                    log.AuditDetails.Add(detail);
                }
                else if (MacTypeID == SecurityMacTypes.Option)
                {
                    oldDecimal = null;
                    if (originalIssue != null)
                        oldDecimal = originalIssue.UnitsIssued;
                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SharesGranted };
                    detail.SetValues(oldDecimal, UnitsIssued);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ExercisePrice };
                    detail.SetCurrencyValues((originalIssue == null ? null : originalIssue.CostBasis), CostBasis);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueDate };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssueDate.ToShortDateString()), IssueDate.ToShortDateString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingStartDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.VestStartDate), VestStartDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ExpirationDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.ExpirationDate), ExpirationDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ScheduleId, IsVisibleOnUI = false };
                    detail.SetValues((originalIssue == null ? "0" : originalIssue.ScheduleID.ToString()), ScheduleID.ToString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingAccelPercent };
                    detail.SetValues((originalIssue == null ? null : originalIssue.vestAccelerationPercent), vestAccelerationPercent);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.GrantId };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.GrantID), GrantID);
                    log.AuditDetails.Add(detail);

                    if (OptionPlanGrantType.HasValue)
                    {
                        detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanGrantType };
                        detail.SetValues((originalIssue == null || !originalIssue.OptionPlanGrantType.HasValue ? string.Empty : CapEnumHelper.ToDisplayText(originalIssue.OptionPlanGrantType.Value)), CapEnumHelper.ToDisplayText(OptionPlanGrantType.Value));
                        log.AuditDetails.Add(detail);
                    }

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.CancelDate), CancelDate);
                    log.AuditDetails.Add(detail);
                }
                else if (MacTypeID == SecurityMacTypes.Warrant)
                {
                    oldDecimal = null;
                    if (originalIssue != null)
                        oldDecimal = originalIssue.UnitsIssued;
                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SharesGranted };
                    detail.SetValues(oldDecimal, UnitsIssued);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueDate };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssueDate.ToShortDateString()), IssueDate.ToShortDateString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingStartDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.VestStartDate), VestStartDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ExpirationDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.ExpirationDate), ExpirationDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ScheduleId, IsVisibleOnUI = false };
                    detail.SetValues((originalIssue == null ? "0" : originalIssue.ScheduleID.ToString()), ScheduleID.ToString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.WarrantId };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.GrantID), GrantID);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingAccelPercent };
                    detail.SetValues((originalIssue == null ? null : originalIssue.vestAccelerationPercent), vestAccelerationPercent);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CancelDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.CancelDate), CancelDate);
                    log.AuditDetails.Add(detail);
                }
                else if (MacTypeID == SecurityMacTypes.ConDebt || MacTypeID == SecurityMacTypes.Debt)
                {
                    detail = new AuditLogDetail() { DetailTypeMnemonic = (MacTypeID == SecurityMacTypes.ConDebt ? AuditDetailTypes.ConvDebtIssue : AuditDetailTypes.NonConvDebtIssue) };
                    detail.SetCurrencyValues((originalIssue == null ? null : originalIssue.DebtIssued), DebtIssued);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueDate };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssueDate.ToShortDateString()), IssueDate.ToShortDateString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.InterestCommencementDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.VestStartDate), VestStartDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesIssueType, IsVisibleOnUI = false };
                    detail.SetValues((originalIssue == null ? string.Empty : SecuritySeriesInformation.GetSeriesIssueTypeDescription(originalIssue.IssueTypeID)), SecuritySeriesInformation.GetSeriesIssueTypeDescription(IssueTypeID));
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.GeneralId };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.ClientProvidedID), ClientProvidedID);
                    log.AuditDetails.Add(detail);
                }
                else if (MacTypeID == SecurityMacTypes.StockAppreciationRight)
                {
                    oldDecimal = null;
                    if (originalIssue != null)
                        oldDecimal = originalIssue.UnitsIssued;
                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RightsIssued };
                    detail.SetValues(oldDecimal, UnitsIssued);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ExercisePrice };
                    detail.SetCurrencyValues((originalIssue == null ? null : originalIssue.CostBasis), CostBasis);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueDate };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssueDate.ToShortDateString()), IssueDate.ToShortDateString());
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingStartDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.VestStartDate), VestStartDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ExpirationDate };
                    detail.SetValues((originalIssue == null ? null : originalIssue.ExpirationDate), ExpirationDate);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.GrantId };
                    detail.SetValues((originalIssue == null ? string.Empty : originalIssue.GrantID), GrantID);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingAccelPercent };
                    detail.SetPercentValues((originalIssue == null ? null : originalIssue.vestAccelerationPercent), vestAccelerationPercent, true, 4);
                    log.AuditDetails.Add(detail);

                    detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ScheduleId, IsVisibleOnUI = false };
                    detail.SetValues((originalIssue == null ? "0" : originalIssue.ScheduleID.ToString()), ScheduleID.ToString());
                    log.AuditDetails.Add(detail);
                }

                detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IssueNotes };
                detail.SetValues((originalIssue == null ? string.Empty : originalIssue.IssuanceNotes), IssuanceNotes);
                log.AuditDetails.Add(detail);

                // Add vesting information
                if (includeVesting)
                {
                    if (IssueTypeID == SecurityIssueTypes.Common ||
                        IssueTypeID == SecurityIssueTypes.RestrictedStock ||
                        IssueTypeID == SecurityIssueTypes.CommonUnits ||
                        IssueTypeID == SecurityIssueTypes.RestrictedUnits ||
                        IssueTypeID == SecurityIssueTypes.OptionPlan ||
                        IssueTypeID == SecurityIssueTypes.Warrant ||
                        IssueTypeID == SecurityIssueTypes.StockAppreciationRight)
                    {
                        string originalScheduleName = string.Empty;
                        string currentScheduleName = "No Schedule";
                        Schedule vestSchedule = null;
                        if (!string.IsNullOrEmpty(ScheduleID))
                        {
                            vestSchedule = new Schedule() { ScheduleID = ScheduleID };
                            vestSchedule.Load(ClientID, capTableVersionId);
                            currentScheduleName = vestSchedule.ScheduleName;
                        }

                        if (originalIssue != null)
                        {
                            originalScheduleName = "No Schedule";
                            if (!string.IsNullOrEmpty(originalIssue.ScheduleID))
                            {
                                if (originalIssue.ScheduleID == ScheduleID)
                                    originalScheduleName = currentScheduleName;
                                else
                                {
                                    vestSchedule = new Schedule() { ScheduleID = originalIssue.ScheduleID };
                                    vestSchedule.Load(ClientID, capTableVersionId);
                                    originalScheduleName = vestSchedule.ScheduleName;
                                }
                            }
                        }
                        detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingSchedules };
                        detail.SetValues(originalScheduleName, currentScheduleName);
                        log.AuditDetails.Add(detail);
                    }
                }
            }
            catch (Exception ex)
            {
                CapWebHelper.SendExceptionEmail(ex);
            }
        } //AddAuditLogDetails
    }
}
