using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Preclearance;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Preclearance.Enums;
using EM.Entities.Preclearance;
using EM.Entities.Enums;
using EM.BusinessLogic.Communications;
using EM.Entities.Equityholders;
using EM.Utilities.Extensions;
using EM.Entities.Views;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Notifications.Enums;

namespace EM.Entities.Repositories
{
    public class PreclearanceRepository : SessionInfoRepository, IPreclearanceRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<PreclearanceRepository>();

        private readonly IOracleContext _dbContext;
        private readonly IFeatureRepository _featureRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly BlackoutPeriodElectionTranslator _blackoutElectionTranslator;
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly PreclearanceEnumTranslator _preclearanceEnumTranslator;
        private readonly SecurityEnumTranslator _securityEnumTranslator;
        private readonly INotificationRepository _notificationRepository;

        public const string PRECLEARANCE_FEATURE_DISABLED = "PreclearanceFeatureDisabled";
        public const string PRECLEARANCE_INVALID_REQUEST = "PreclearanceInvalidRequest";
        public const string PRECLEARANCE_NOT_FOUND = "PreclearanceNotFound";
        public const string PRECLEARANCE_ATTESTION_INVALID_REQUEST = "PreclearanceAttestionInvalidRequest";
        public const int MAX_APPROVER_COMMENT_LENGTH = 300;

        #region Properties: Private
        private string PreclearanceRequestStatusPendingStr { 
            get {
                return _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(PreclearanceRequestStatus.Pending);
            }
        }

        private string PreclearanceRequestStatusApprovedStr
        {
            get
            {
                return _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(PreclearanceRequestStatus.Approved);
            }
        }

        private string PreclearanceRequestStatusDeniedStr
        {
            get
            {
                return _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(PreclearanceRequestStatus.Denied);
            }
        }
        #endregion

        #region Constructor
        public PreclearanceRepository(
            IOracleContext dbContext,
            IFeatureRepository featureRepository,
            LongSharesEnumTranslator longSharesEnumTranslator,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            AwardEnumTranslator awardEnumTranslator,
            PreclearanceEnumTranslator preclearanceEnumTranslator,
            SecurityEnumTranslator securityEnumTranslator,
            INotificationRepository notificationRepository
        ) : base(dbContext)
        {
            _dbContext = dbContext;
            _featureRepository = featureRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
            _blackoutElectionTranslator = blackoutElectionTranslator;
            _awardEnumTranslator = awardEnumTranslator;
            _preclearanceEnumTranslator = preclearanceEnumTranslator;
            _securityEnumTranslator = securityEnumTranslator;
            _notificationRepository = notificationRepository;
        }

        #endregion

        #region Methods: Public
        [Transaction]
        public IGetPreclearanceSharesForSaleResult GetPreclearanceSharesForSale(int companyId, int roleId, int equityHolderId)
        {
            try
            {

                var activeStatus = LotStatus.Active;
                var activeStatusStr = _lsEnumTranslator.TranslateLotStatus(activeStatus);
                var statusFilter = new[] { activeStatus };
                List<PreclearanceLot> lots = GetPreclearanceSharesRaw(companyId, roleId, equityHolderId, statusFilter, true);

                return new GetPreclearanceSharesForSaleResult()
                {
                    Shares = lots
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get precleareance shares list for sale.");
                return new GetPreclearanceSharesForSaleResult()
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        [Transaction]
        public IGetPreclearanceStockOptionsForSaleResult GetPreclearanceStockOptionsForSale(int companyId, int equityHolderId)
        {
            try
            {

                var grants = GetGrants(DateTime.Now.Date, companyId, equityHolderId);

                return new GetPreclearanceStockOptionsForSaleResult()
                {
                    StockOptions = grants
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get precleareance stock options list for sale.");
                return new GetPreclearanceStockOptionsForSaleResult()
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        [Transaction]
        public bool PreclearanceFeatureEnabledForParticipant(decimal companyId, decimal? equityholderId = null)
        {
            var companyFeatureEnabled = _featureRepository
                .IsFeatureEnabled(FeatureCode.EnablePreClearance, (int) companyId).Enabled;

            var equityholderFeatureEnabled = true;
            if (equityholderId.HasValue)
            {
                var equityholderFeature = context.EMS_EQUITYHOLDERS
                    .Where(o => o.COMPANYID == companyId && o.EQUITYHOLDERID == equityholderId)
                    .Select(o => o.PRECLEARANCEREQD).FirstOrDefault();

                equityholderFeatureEnabled = equityholderFeature != null ? equityholderFeature == "Y" : false;
            }

            return companyFeatureEnabled && equityholderFeatureEnabled;
        }

        [Transaction]
        public async Task<ISaveResult> UpdatePreclearanceRequestStatusAsync(UpdatePreclearanceRequestStatus model, decimal equityHolderId, decimal companyId)
        {
            var result = new SaveResult();

            if (model == null)
            {
                Log.Warning("{MethodName} invalid request for EquityholderId {EquityHolderId}", nameof(UpdatePreclearanceRequestStatusAsync), equityHolderId);
                result.AddError(PRECLEARANCE_INVALID_REQUEST);
                return result;
            }

            // check for feature flag
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for EquityholderId {EquityHolderId}", nameof(UpdatePreclearanceRequestStatusAsync), equityHolderId);
                result.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return result;
            }

            var entities = await _dbContext.PRECLEARANCE_REQUESTS.Where(o =>
                model.PreclearanceRequestIds.Contains(o.PRECLEARANCEID)).ToListAsync();

            if (entities == null)
            {
                Log.Warning("{MethodName} Preclearances not found for EquityholderId {EquityHolderId}", nameof(UpdatePreclearanceRequestStatusAsync), equityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(PRECLEARANCE_INVALID_REQUEST);
                return errorResult;
            }

            foreach (var entity in entities)
            {
                entity.STATUS = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(model.Status);
            }

            result.RecordsChanged += await _dbContext.SaveChangesAsync();
            
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> ProcessPreclearanceAttestationRequestAsync(PreclearanceAttestionRequest model, decimal companyId)
        {
            var result = new SaveResult();

            if(model == null)
            {
                result.AddError(PRECLEARANCE_ATTESTION_INVALID_REQUEST);
                return result;
            }

            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for Company {CompanyId}", nameof(ProcessPreclearanceAttestationRequestAsync), companyId);
                result.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return result;
            }
            var entities = await context.EMS_ATTESTATION_MESSAGES.Where(o => o.COMPANYID == companyId).ToListAsync();
            // make sure no duplicate company attestation record exists
           
            if (entities == null)
            {
                Log.Warning("Preclearances Attestion not found for company {CompanyId}", companyId);
                var errorResult = new SaveResult();
                errorResult.AddError(PRECLEARANCE_ATTESTION_INVALID_REQUEST);
                return errorResult;
            }
            
            //Inserting a new company if no record exist.
            if (entities.Count() == 0)
            {
                ISequence seqEmsAttstMsgPk = this.context.GetSequence("SEQ_EMS_ATTST_MSG_PK");
                var entry = context.EMS_ATTESTATION_MESSAGES.Add(
                    new EMS_ATTESTATION_MESSAGE
                    {
                        MESSAGEID = seqEmsAttstMsgPk.GetNextVal(),
                        CATEGORY = "PRECLEARANCE",
                        COMPANYID = companyId.ToInt(),
                        ATTESTATION_MESSAGE = model.AttestationMessage,
                        DOCID = model.documentId
                    }
                );

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    result.CreatedIds.Add(entry.MESSAGEID.ToInt());
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save Attestation for Company: {CompanyId}", companyId);
                    result.Errors.Add("Database error during save operation.");
                    return result;
                }
            }
            
            //Check if a company record already exist.
            if (entities.Count() > 1)
            {

                result.AddError("Duplicate Company code. This must be unique.");
                return result;
            }

            //if only one company is found then update the company record
            if (entities.Count() == 1)
            {
                foreach (var entity in entities)
                {
                    entity.ATTESTATION_MESSAGE = model.AttestationMessage;
                    entity.DOCID = model.documentId;
                    entity.CATEGORY = "PRECLEARANCE";
                }

                result.RecordsChanged += await context.SaveChangesAsync();
            }
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> CreatePreclearanceRequestsAsync(CreatePreclearanceRequests model, decimal equityHolderId, decimal companyId)
        {
            var result = new SaveResult();

            if (model == null || !model.PreclearanceRequests.Any() || model.PreclearanceRequests.Any(o => !o.LotId.HasValue && !o.GrantId.HasValue))
            {
                Log.Warning("{MethodName} invalid request for EquityholderId {EquityHolderId}", nameof(CreatePreclearanceRequestsAsync), equityHolderId);
                result.AddError(PRECLEARANCE_INVALID_REQUEST);
                return result;
            }

            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for EquityholderId {EquityHolderId}", nameof(CreatePreclearanceRequestsAsync), equityHolderId);
                result.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return result;
            }

            var entities = model.PreclearanceRequests.Select(o => new PRECLEARANCE_REQUEST
            {
                PRECLEARANCEID = _dbContext.Database.SqlQuery<decimal>("SELECT SEQ_EMS_PRECLEARANCE_REQUEST.NEXTVAL FROM DUAL").FirstOrDefault(),
                GRANTID = o.GrantId,
                LOTID = o.LotId,
                STATUS = PreclearanceRequestStatusPendingStr,
                CREATEDATE = DateTime.Now,
                EQUITYHOLDERID = equityHolderId,
                SHARESREQUESTED = o.SharesRequested,
                PRECLEARANCEENDDATE = model.PreclearanceEndDate
            }).ToList();

            _dbContext.PRECLEARANCE_REQUESTS.AddRange(entities);

            result.RecordsChanged += await _dbContext.SaveChangesAsync();

            result.CreatedIds = entities.Select(o => (int)o.PRECLEARANCEID).ToList();

            // request submitted notification to participant
            _notificationRepository.QueueNotificationNoSchedule(companyId,
                new[] { (NotificationTypeCode.PreclearanceSubmitted, NotificationQueueType.EquityHolderId, equityHolderId) });


            // request submitted notification to stock option admins
            var requestId = entities.Select(e => e.PRECLEARANCEID).First();
            _notificationRepository.QueueNotificationNoSchedule(companyId,
                new[] { (NotificationTypeCode.PreclearanceRequested, NotificationQueueType.PreclearanceRequestId, requestId) });

            return result;
        }

        [Transaction]
        public List<PreclearanceRequestCompany> GetCompanyPreclearanceRequests(int companyId)
        {
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(GetCompanyPreclearanceRequests), companyId);
                throw new Exception(PRECLEARANCE_FEATURE_DISABLED);
            }

            var comparisonDate = DateTime.Now.Date;
            var equityHoldersQry = context.EMS_EQUITYHOLDERS
                    .Where(e => e.COMPANYID == companyId)
                    .Select(e => new {
                        e.EQUITYHOLDERID,
                        e.EQUITYHOLDERCODE,
                        EQUITYHOLDERNAME = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(e.EQUITYHOLDERID, "H", null, null),
                        // 7 is a magic number for Job Title
                        TITLE = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                    y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle).Max(x => x.BS__LOOKUP_VALUE.VALUE)
                    });

            var securitiesQry = context.BS__EMS_SECURITIES
                .Select(s => new {
                    SecurityId = s.SECURITYID,
                    SecurityType = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == 11 && y.LOOKUPID == s.SECURITYTYPELOOKUPID).Select(y => y.VALUE).FirstOrDefault()
                });

            var grantsQry = context.BS__EMS_OPTION_GRANTS
                .Join(
                    context.BS__EMS_STOCK_OPTION_PLANS,
                    g => g.STOCKOPTIONPLANID,
                    p => p.STOCKOPTIONPLANID,
                    (grant, plan) => new { grant, plan })
                .LeftJoin(
                    securitiesQry,
                    g => g.plan.SECURITYID,
                    s => s.SecurityId,
                    (x, security) => new { x.grant, security }
                )
                .Where(g =>
                    g.grant.STATUS.ToLower() == "a" &&
                    g.grant.COMPANYID == companyId);

            var longSharesLotsQry = context.EMS_LONG_SHARES_LOTS
                .LeftJoin(
                    securitiesQry,
                    x => x.SECURITYID,
                    (s) => s.SecurityId,
                    (lot, security) => new { lot, lotSecurity = security }
                );

            var query = context.PRECLEARANCE_REQUESTS.AsNoTracking()
                .Join(
                    equityHoldersQry,
                    x => x.EQUITYHOLDERID,
                    e => e.EQUITYHOLDERID,
                    (preclearanceRequest, participant) => new { preclearanceRequest, participant }
                )
                .LeftJoin(
                    grantsQry,
                    x => x.preclearanceRequest.GRANTID,
                    g => g.grant.GRANTID,
                    (x, g) => new {x.preclearanceRequest, x.participant, grantSecurity = g.security, g.grant }
                )
                .LeftJoin(
                    longSharesLotsQry,
                    x => x.preclearanceRequest.LOTID,
                    l => l.lot.LOTID,
                    (entity, x) => new
                    {
                        entity.preclearanceRequest,
                        entity.participant,
                        entity.grant,
                        entity.grantSecurity,
                        x.lot,
                        x.lotSecurity
                    }
                );

            var result = query
                .Select(x => new PreclearanceRequestCompany()
                {
                    PreclearanceId = (int)x.preclearanceRequest.PRECLEARANCEID,
                    EquityHolderId = (int?)x.preclearanceRequest.EQUITYHOLDERID,
                    EquityHolderCode = x.participant.EQUITYHOLDERCODE,
                    ParticipantName = x.participant.EQUITYHOLDERNAME,
                    Title = x.participant.TITLE,
                    GrantId = (int?)x.preclearanceRequest.GRANTID,
                    LotId = (int?)x.preclearanceRequest.LOTID,
                    SecurityType = x.grantSecurity.SecurityType ?? x.lotSecurity.SecurityType,
                    Price = x.grant.GRANTPRICE ?? x.lot.COSTBASIS,
                    CreateDate = x.preclearanceRequest.CREATEDATE,
                    Status = x.preclearanceRequest.STATUS,
                    SharesRequested = x.preclearanceRequest.SHARESREQUESTED,
                    PreclearancEndDate = x.preclearanceRequest.PRECLEARANCEENDDATE,
                    SharesApproved = x.preclearanceRequest.SHARESAPPROVED,
                    ApproverComments = x.preclearanceRequest.APPROVERCOMMENTS,
                    ApprovedEndDate = x.preclearanceRequest.APPROVEDENDDATE
                })
                .ToList();

            foreach(var item in result)
            {
                item.SecurityType = string.IsNullOrEmpty(item.SecurityType)
                    ? (string)null
                    : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(item.SecurityType.ToLower()); 
                item.Status = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(item.Status).ToString();
            }

            return result;
        }

        [Transaction]
        public async Task<ISaveResult> ProcessPreclearanceRequestAsync(int preclearanceId, ProcessPreclearanceRequestModel model, int companyId)
        {
            var result = new SaveResult();

            if (model == null || preclearanceId <= 0 )
            {
                Log.Warning("{MethodName} invalid request for CompanyId {CompanyId}", nameof(ProcessPreclearanceRequestAsync), companyId);
                result.AddError(PRECLEARANCE_INVALID_REQUEST);
                return result;
            }

            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(ProcessPreclearanceRequestAsync), companyId);
                result.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return result;
            }

            var entity = context.PRECLEARANCE_REQUESTS
                .FirstOrDefault(x => x.PRECLEARANCEID == preclearanceId);

            if (entity == null)
            {
                Log.Warning("{MethodName} PreclearanceRequest not found for ID {PreclearanceId}", nameof(ProcessPreclearanceRequestAsync), preclearanceId);
                result.AddError(PRECLEARANCE_NOT_FOUND);
                return result;
            }

            if (!ValidateProcessPreclearanceRequest(model, entity, result))
            {
                return result;
            }

            if (model.IsApproved)
            {
                entity.SHARESREMAINING = entity.SHARESAPPROVED = model.SharesApproved;
                entity.APPROVEDENDDATE = model.ApprovedEndDate.Date;
                entity.STATUS = PreclearanceRequestStatusApprovedStr;
            }
            else
            {
                entity.SHARESREMAINING = entity.SHARESAPPROVED = 0;
                entity.APPROVEDENDDATE = null;
                entity.APPROVERCOMMENTS = null;
                entity.STATUS = PreclearanceRequestStatusDeniedStr;
            }
            entity.APPROVERCOMMENTS = model.ApproverComment;

            result.RecordsChanged += await _dbContext.SaveChangesAsync();
            if((entity.STATUS == PreclearanceRequestStatusApprovedStr || entity.STATUS == PreclearanceRequestStatusDeniedStr) && result.Successful)
            {
                _notificationRepository.QueueNotificationNoSchedule(companyId,
                    new[] { (NotificationTypeCode.PreclearanceProcessed, NotificationQueueType.EquityHolderId, entity.EQUITYHOLDERID.GetValueOrDefault()) });
            }
            return result;

        }

        [Transaction]
        public List<PptStockOptionsPreclearanceRequest> GetEquityHolderPreclearanceRequestsForStockOptions(int companyId, int equityHolderId)
        {
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(GetEquityHolderPreclearanceRequestsForStockOptions), companyId);
                throw new Exception(PRECLEARANCE_FEATURE_DISABLED);
            }

            var grantsQry = context.BS__EMS_OPTION_GRANTS
                .Join(
                    context.V_EMS_ALL_AWARDS_CALCS,
                    g => g.GRANTID,
                    vc => vc.GRANTID,
                    (grant, vc) => new { grant, vc })
                .Where(g =>
                    g.grant.STATUS.ToLower() == "a" &&
                    g.grant.COMPANYID == companyId);

            var query = context.PRECLEARANCE_REQUESTS.AsNoTracking()
                .Join(
                    grantsQry,
                    x => x.GRANTID,
                    g => g.grant.GRANTID,
                    (preclearanceRequest, g) => new { preclearanceRequest, g.grant, g.vc }
                )
                .Where(x => x.preclearanceRequest.EQUITYHOLDERID == equityHolderId);

            var result = query
                .Select(x => new PptStockOptionsPreclearanceRequest()
                {
                    PreclearanceId = (int?)x.preclearanceRequest.PRECLEARANCEID,
                    GrantId = (int?)x.grant.GRANTID,
                    GrantDate = x.grant.GRANTDATE,
                    GrantNumber = x.grant.GRANTNUMBER,
                    GrantPrice = x.grant.GRANTPRICE,
                    Status = x.preclearanceRequest.STATUS,
                    SharesGranted = x.grant.SHARESGRANTED,
                    RequestedShares = x.preclearanceRequest.SHARESREQUESTED,
                    RequestedEndDate = x.preclearanceRequest.PRECLEARANCEENDDATE,
                    ApprovedShares = x.preclearanceRequest.SHARESAPPROVED,
                    ApprovalComment = x.preclearanceRequest.APPROVERCOMMENTS,
                    ApprovalEndDate = x.preclearanceRequest.APPROVEDENDDATE,
                    OptionCode = x.grant.OPTIONTYPECODE,
                    ExercisableShares = x.vc.EXERCISABLE,
                    RemainingShares = 0
                })
                .ToList();

            return result;
        }

        [Transaction]
        public List<PptSharesPreclearanceRequest> GetEquityHolderPreclearanceRequestsForShares(int companyId, int equityHolderId)
        {
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(GetEquityHolderPreclearanceRequestsForShares), companyId);
                throw new Exception(PRECLEARANCE_FEATURE_DISABLED);
            }

            var esppAndPeriods = this.context.ESPP_EMPLOYEE_TRANSACTIONS.AsNoTracking()
                .Include(e => e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD)
                .Select(e => new
                {
                    e.EMPLOYEETRANSACTIONID,
                    e.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.AVAILABLESALEDATE,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID
                });

            var longSharesLotsQry = context.EMS_LONG_SHARES_LOTS
                .LeftJoin(
                    esppAndPeriods,
                    x => x.EMPLOYEETRANSACTIONID,
                    espp => espp.EMPLOYEETRANSACTIONID,
                    (lot, espp) => new
                    {
                        lot,
                        espp
                    }
                );

            var query = context.PRECLEARANCE_REQUESTS.AsExpandable()
                .Join(
                    longSharesLotsQry,
                    x => x.LOTID,
                    l => l.lot.LOTID,
                    (preclearanceRequest, l) => new 
                    {
                        preclearanceRequest,
                        l.lot,
                        l.espp
                    }
                )
                .LeftJoin(
                    context.V_EMS_ALL_AWARDS,
                    x => x.lot.EXERCISEID,
                    a => a.GRANTID,
                    (r, exer) => new { r.espp, r.lot, r.preclearanceRequest, exer }
                )
                .Where(x => x.preclearanceRequest.EQUITYHOLDERID == equityHolderId);

            var data = query
                .Select(x => new {
                    purchasePeriodNumber = x.espp.PURCHASEPERIODNUM,
                    offeringPeriodNumber = x.espp.OFFERINGPERIODNUM,
                    grantNumber = x.exer.GRANTNUMBER,
                    awardNumber = x.exer.GRANTNUMBER,
                    preclearanceRequest = new PptSharesPreclearanceRequest()
                    {
                        PreclearanceId = (int?)x.preclearanceRequest.PRECLEARANCEID,
                        Status = x.preclearanceRequest.STATUS,
                        RequestedShares = x.preclearanceRequest.SHARESREQUESTED,
                        RequestedEndDate = x.preclearanceRequest.PRECLEARANCEENDDATE,
                        ApprovedShares = x.preclearanceRequest.SHARESAPPROVED,
                        ApprovalComment = x.preclearanceRequest.APPROVERCOMMENTS,
                        ApprovalEndDate = x.preclearanceRequest.APPROVEDENDDATE,
                        RemainingShares = 0,
                        AvailableShares = 0,
                        Source = x.lot.ACQUISITIONSOURCE,
                        //CertificateNumber = x.lot.,
                        CostBasis = x.lot.COSTBASIS,
                        DateAcquired = x.lot.LOTDATE,
                        LotId = (int?)x.lot.LOTID,
                        LotShares = x.lot.NUMBEROFSHARES,
                        LotStatus = x.lot.STATUS
                    }
                })
                .ToList();

            var result = data.Select(dto =>
               {
                   var source = GetLotSourceId(
                       dto.preclearanceRequest.Source,
                       dto.purchasePeriodNumber,
                       dto.offeringPeriodNumber,
                       dto.grantNumber,
                       dto.awardNumber
                   );

                   var availableshares = source != "ESPP" ? dto.preclearanceRequest.LotShares : 0;
                   dto.preclearanceRequest.AvailableShares = availableshares;
                   return dto.preclearanceRequest;
               });

            return result.ToList();
        }

        [Transaction]
        public PreclearanceRequestAttestationMessage GetPreclearanceRequestAttestationMessage(int companyId)
        {
            var defaultMessage = "By clicking \"Confirm\", you agree that you are not in possession of any material non-public information or there are no legal restrictions preventing you from making this preclearance request.";
            var entity = context.EMS_ATTESTATION_MESSAGES.AsExpandable()
                .LeftJoin(
                    context.EMS_PARTICIPANT_DOCUMENTS,
                    msg => (int)msg.DOCID,
                    doc => (int)doc.DOCID,
                    (msg, doc) => new { msg, doc }
                )
                .FirstOrDefault(e => e.msg.COMPANYID == companyId);

            if (entity != null)
            {
                return new PreclearanceRequestAttestationMessage()
                {
                    MessageId = entity.msg.MESSAGEID.ToInt(),
                    Message = entity.msg.ATTESTATION_MESSAGE != null ? entity.msg.ATTESTATION_MESSAGE : defaultMessage,
                    DocumentTitle = entity.doc.DOCTITLE,
                    DocumentId = entity.msg.DOCID
                };
            }
            else
            {
                return new PreclearanceRequestAttestationMessage()
                {
                    Message = defaultMessage
                };
            }
            
        }

        [Transaction]
        public List<Document> GetPreclearanceAttestationDocumentList(int companyId, string type, string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null)
        {
            return QueryDocuments(companyId, type, null, linkedTo, linkDescription, documentName, notDeleted, sourceId);
        }

        [Trace]
        private List<Document> QueryDocuments(int companyId, string type = null, int? docId = null, string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null, bool viewGrantPackage = false, int? grantId = null, bool? optionType = null)
        {
            var docPredicate = PredicateBuilder.True<EMS_PARTICIPANT_DOCUMENT>()
                                                        .And(x => x.COMPANYID == companyId).And(y => y.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX == "PATT");
            if (!String.IsNullOrEmpty(type)) docPredicate = docPredicate.And(x => x.TYPE == type);
            if (notDeleted) docPredicate = docPredicate.And(x => x.DELETEDFLAG != "Y");
            if (docId.HasValue) docPredicate = docPredicate.And(x => x.DOCID == docId);
            if (!string.IsNullOrEmpty(documentName)) docPredicate = docPredicate.And(x => x.DOCTITLE.ToLower().Contains(documentName));

            var docLinkPredicate = PredicateBuilder.True<V_EMS_P_DOC_LINK>()
                                                            .And(x => x.COMPANYID == companyId);

            if (!string.IsNullOrEmpty(linkedTo) && !linkedTo.Equals("A"))
            {
                docLinkPredicate = docLinkPredicate.And(x => x.SOURCETYPE == linkedTo);
            }

            if (!string.IsNullOrEmpty(linkDescription))
            {

                docLinkPredicate = docLinkPredicate.And(x => x.SOURCETYPE_DISP.ToLower().Contains(linkDescription.ToLower()) || x.SOURCENAME.ToLower().Contains(linkDescription.ToLower()));
            }

            if (sourceId.HasValue)
            {
                docLinkPredicate = docLinkPredicate.And(x => x.SOURCEID == sourceId);
            }


            if (!string.IsNullOrEmpty(linkedTo) && !linkedTo.Equals("A") || !string.IsNullOrEmpty(linkDescription) ||
                sourceId.HasValue)
            {
                var docIds = context.V_EMS_P_DOC_LINK.AsExpandable().Where(docLinkPredicate).Select(x => x.DOCID);
                docPredicate = docPredicate.And(x => docIds.Contains(x.DOCID));
            }

            var entities = context.EMS_PARTICIPANT_DOCUMENTS.AsExpandable().Where(docPredicate).Select(d => new
            {
                Id = d.DOCID,
                Type = d.TYPE,
                CompanyId = d.COMPANYID,
                DocumentNumber = d.DOCNUMBER,
                DocumentName = d.DOCTITLE,
                DocumentDescription = d.DESCR,
                FileName = d.FILENAME,
                AsOfDate = d.ASOFDATE,
                LastModifiedDate = d.LASTMODDATETIME,
                CategoryId = d.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORYID,
                Prefix = d.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX,
                Category = d.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                PublicFlag = d.PUBLICFLAG,
                AcceptanceRequired = d.ACCEPTANCEREQUIRED,
                MergeTypeDoc = d.MERGETYPEDOCUMENT,
                Links = context.V_EMS_P_DOC_LINK.Where(x => x.DOCID == d.DOCID && x.COMPANYID == companyId)
            });

            var materializedEntites = entities.ToList();

            var documents = new List<Document>();
            foreach (var entity in materializedEntites)
            {
                var doc = new Document();
                doc.Id = Convert.ToInt32(entity.Id);
                doc.DocumentCode = $"{entity.Prefix}{entity.DocumentNumber:00000000}";
                doc.Type = entity.Type;
                doc.CompanyId = Convert.ToInt32(entity.CompanyId);
                doc.DocumentName = entity.DocumentName;
                doc.DocumentDescription = entity.DocumentDescription;
                doc.FileName = entity.FileName;
                if (docId != null)
                {
                    var docData = viewGrantPackage
                        ? !optionType.HasValue ? context.EMS_GRANT_DOCUMENTS.FirstOrDefault() :
                        context.EMS_GRANT_DOCUMENTS.FirstOrDefault(a =>
                            a.GRANTID == grantId && a.DOCID == doc.Id && optionType.Value || a.RSAWARDID == grantId && a.DOCID == doc.Id && !optionType.Value)
                        : null;

                    if (docData == null)
                    {
                        doc.DocumentData = context.EMS_PARTICIPANT_DOCUMENT_FILES.FirstOrDefault(x => x.DOCID == doc.Id)
                            ?.DOCUMENT;
                        doc.GrantPackageDocument = false;
                    }

                    if (docData != null && viewGrantPackage)
                    {
                        doc.DocumentData = docData.DOCUMENT;
                        doc.GrantPackageDocument = true;
                        doc.FileName = docData.FILENAME;
                    }

                }
                doc.PublicFlag = entity.PublicFlag == "Y";
                doc.AcceptanceRequired = entity.AcceptanceRequired == "Y";
                doc.MergeTypeDocument = entity.MergeTypeDoc == "Y";
                doc.EffectiveDate = entity.AsOfDate;
                doc.LastModified = entity.LastModifiedDate;
                doc.Category = new DocumentCategory
                {
                    Id = entity.CategoryId.ToInt(),
                    Category = entity.Category,
                    Prefix = entity.Prefix
                };
                foreach (var link in entity.Links)
                {
                    if (link.SOURCETYPE.ToLower() == "grantpackage")
                    {
                        var value = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPID == link.SOURCEID).Select(x => new
                        {
                            CODENAME = x.VALUE
                        }).FirstOrDefault();
                        doc.Links.Add(new DocumentLink
                        {
                            Id = link.SOURCEID.ToInt(),
                            Type = link.SOURCETYPE,
                            Name = value.CODENAME,
                            Description = link.SOURCETYPE_DISP
                        });
                    }
                    else
                    {

                        doc.Links.Add(new DocumentLink
                        {
                            Id = link.SOURCEID.ToInt(),
                            Type = link.SOURCETYPE,
                            Name = link.SOURCENAME,
                            Description = link.SOURCETYPE_DISP
                        });
                    }
                }
                documents.Add(doc);
            }
            return documents;
        }
        public async Task<List<PreclearanceRequest>> GetPreclearanceRequestsByGrantIdAsync(int grantId, int equityholderId, int companyId)
        {
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId, equityholderId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(GetPreclearanceRequestsByGrantIdAsync), companyId);
                throw new Exception(PRECLEARANCE_FEATURE_DISABLED);
            }

            var query = await context.PRECLEARANCE_REQUESTS.Where(o => o.GRANTID == grantId && o.EQUITYHOLDERID == equityholderId).ToListAsync();

            var dtos = query.Select(o => new PreclearanceRequest
            {
                PreclearanceId = o.PRECLEARANCEID,
                GrantId = o.GRANTID,
                LotId = o.LOTID,
                ApprovalComment = o.APPROVERCOMMENTS,
                ApprovalEndDate = o.APPROVEDENDDATE,
                ApprovedShares = o.SHARESAPPROVED,
                CreateDate = o.CREATEDATE,
                EquityholderId = o.EQUITYHOLDERID,
                PreclearanceEndDate = o.PRECLEARANCEENDDATE,
                RemainingShares = o.SHARESREMAINING,
                RequestedShares = o.SHARESREQUESTED,
                Status = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(o.STATUS),
                TransactByDate = o.TRANSACTBYDATE
            }).ToList();

            return dtos;
        }

        [Transaction]
        public async Task<ISaveResult> PreclearanceRequestsCalculateRemaining(PreclearanceRequestsCalculateRemaining model, int equityholderId, int companyId)
        {
            var result = new SaveResult();

            if (model == null)
            {
                Log.Warning("{MethodName} invalid request for CompanyId {CompanyId}", nameof(PreclearanceRequestsCalculateRemaining), companyId);
                result.AddError(PRECLEARANCE_INVALID_REQUEST);
                return result;
            }

            if (!this.PreclearanceFeatureEnabledForParticipant(companyId, equityholderId))
            {
                Log.Warning("{MethodName} Preclearance feature disabled for CompanyId {CompanyId}", nameof(PreclearanceRequestsCalculateRemaining), companyId);
                result.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return result;
            }

            var approvedStatus = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(PreclearanceRequestStatus.Approved);

            var entities = await context.PRECLEARANCE_REQUESTS.Where(o => o.GRANTID == model.GrantId 
                && o.EQUITYHOLDERID == equityholderId
                && o.APPROVEDENDDATE.HasValue && o.SHARESREMAINING.HasValue && o.SHARESREMAINING > 0
                && DbFunctions.TruncateTime(o.APPROVEDENDDATE) >= DbFunctions.TruncateTime(DateTime.Now)
                && o.STATUS == approvedStatus).OrderBy(o => o.APPROVEDENDDATE).ToListAsync();

            if (entities.Select(o => o.SHARESREMAINING.Value).Sum() < model.SharesExercised)
            {
                Log.Warning("{MethodName} shares exercised more than remaining available for CompanyId {CompanyId}", nameof(PreclearanceRequestsCalculateRemaining), companyId);
                result.AddError(PRECLEARANCE_INVALID_REQUEST);
                return result;
            }

            var sharesExercised = model.SharesExercised;

            while (sharesExercised > 0)
            {
                var entity = entities.FirstOrDefault(o => o.SHARESREMAINING > 0);
                sharesExercised -= entity.SHARESREMAINING.Value;
                entity.SHARESREMAINING = sharesExercised >= 0 ? 0 : sharesExercised * -1;
            }

            result.RecordsChanged += await _dbContext.SaveChangesAsync();

            return result;
        }

        #endregion

        #region Methods: Private

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        [Trace]
        private List<PreclearanceLot> GetPreclearanceSharesRaw(int companyId, int roleId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter, bool checkForBlackouts)
        {
            string blackoutLsTrxType = _blackoutElectionTranslator.TranslateTransactionType(BlackoutTransactionType.LongShares);
            var result = GetLotDataWithMetaQry(companyId, equityHolderId, statusEqualsFilter)
                .ToList()
                .Select(x => {
                    var dto = new LongSharesLot
                    {
                        lotid = (int)x.Lot.LOTID,
                        costbasis = x.Lot.COSTBASIS ?? 0,
                        equityholdercode = x.EquityHoldeCode,
                        grantpricepaymentmethod = x.GrantPayMethod,
                        granttype = x.GrantType,
                        lotdate = x.Lot.LOTDATE,
                        numberofshares = x.Lot.NUMBEROFSHARES ?? 0,
                        securityname = x.SecurityName,
                        securityid = x.Lot.SECURITYID,
                        sourceevent = x.Lot.ACQUISITIONSOURCE,
                        status = x.Lot.STATUS,
                        taxpaymentmethod = x.TaxPayMethod,
                        purchasePeriodNumber = x.PurchasePeriodNum,
                        offeringPeriodNumber = x.OfferingPeriodNum,
                        grantNumber = x.GrantNumber,
                        awardNumber = x.AwardNumber,
                        transactions = x.Transactions,
                        availableSaleDate = x.AvailableSaleDate,
                        PreClearanceLotExist = x.preClearanceLotExist 
                    };
                    var source = GetLotSourceId(
                    dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                    var availableshares = dto.sourceevent != "ESPP" ? dto.numberofshares : 0;
                    return new PreclearanceLot()
                    {
                        LotId = dto.lotid,
                        CostBasis = dto.costbasis,
                        DateAcquired = dto.lotdate,
                        LongShares = availableshares,
                        Source = dto.sourceevent,
                        Status = dto.status,
                        PreClearanceLotExist = dto.PreClearanceLotExist
                    };
                })
                .ToList();
            return result;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        [Trace]
        private IQueryable<LotWithMeta> GetLotDataWithMetaQry(int companyId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
            var sellAllMethodValue = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

            var statusValues = (statusEqualsFilter ?? Enumerable.Empty<LotStatus>())
                .Distinct()
                .Select(s => _lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToList();
            var preclearanceRequestApprevedStatusStr = "P";
            var preclearanceLotRequestQry = this.context.PRECLEARANCE_REQUESTS.AsNoTracking()
                .Where(r => r.STATUS == preclearanceRequestApprevedStatusStr
                            && r.EQUITYHOLDERID == equityHolderId && r.LOTID != null).
                            GroupBy(a => a.LOTID).
                            Select(g => new
                            {
                                LotId = g.Key,
                                preClearanceLotExist = g.Any()
                            });

            var exercisesAndGrants = this.context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                .Include(e => e.BS__EMS_OPTION_GRANT);

            var esppAndPeriods = this.context.ESPP_EMPLOYEE_TRANSACTIONS.AsNoTracking()
                .Include(e => e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD)
                .Select(e => new
                {
                    e.EMPLOYEETRANSACTIONID,
                    e.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.AVAILABLESALEDATE,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID
                });

            var rsEventsAndAwards = this.context.EMS_RS_TAXABLE_EVENTS.AsNoTracking()
               .Include(rte => rte.EMS_RS_AWARD);

            var lotWithMeta = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .AsExpandable()
                .LeftJoin(
                    exercisesAndGrants,
                    l => l.EXERCISEID,
                    eg => eg.EXERCISEID,
                    (lot, exer) => new
                    {
                        lot,
                        lot.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        lot.BS__EMS_SECURITIES.SECURITYNAME,
                        exercise = exer,
                        grant = exer == null ? null : exer.BS__EMS_OPTION_GRANT
                    }
                ).
                LeftJoin(preclearanceLotRequestQry,
                x => x.lot.LOTID,
                y => y.LotId,
                (x, y) => new
                {
                    x.lot,
                    x.EQUITYHOLDERCODE,
                    x.SECURITYNAME,
                    x.exercise,
                    x.grant,
                    preClearanceLotExist = y.preClearanceLotExist
                }
                )
                .LeftJoin(
                    esppAndPeriods,
                    x => x.lot.EMPLOYEETRANSACTIONID,
                    espp => espp.EMPLOYEETRANSACTIONID,
                    (x, espp) => new
                    {
                        x.lot,
                        x.EQUITYHOLDERCODE,
                        x.SECURITYNAME,
                        x.exercise,
                        x.grant,
                        op = espp == null ? null : espp.OFFERINGPERIODNUM,
                        pp = espp == null ? null : espp.PURCHASEPERIODNUM,
                        availableSaleDate = espp == null ? null : espp.AVAILABLESALEDATE,
                        offeringPeriodId = espp == null ? (decimal?)null : espp.OFFERINGPERIODID,
                        x.preClearanceLotExist
                    }
                )
                .LeftJoin(
                    rsEventsAndAwards,
                    x => x.lot.RSTAXABLEEVENTID,
                    r => r.RSTAXABLEEVENTID,
                    (x, r) => new LotWithMeta
                    {
                        Lot = x.lot,
                        ShareElectionMethod = x.exercise.SHAREELECTION ?? null,
                        preClearanceLotExist = x.preClearanceLotExist
                    }
                )
                .Where(x => x.Lot.COMPANYID == companyId && (equityHolderId == null || x.Lot.EQUITYHOLDERID == equityHolderId) &&
                            (x.ShareElectionMethod == null || !x.ShareElectionMethod.Equals(sellAllMethodValue)) &&
                            (!statusValues.Any() || statusValues.Contains(x.Lot.STATUS.ToUpper())));
            return lotWithMeta;
        }

        [Trace]
        private string GetLotSourceId(string source, decimal? pp, string op, string grantNum, string awardNum)
        {
            switch (source)
            {
                case "ESPP":
                    if (string.IsNullOrEmpty(op) || !pp.HasValue) { return null; }
                    return $"OP{op}PP{pp}";

                case "OptionExercise":
                    return grantNum;

                case "RSRelease":
                    return awardNum;

                default:
                    return null;
            }
        }

        [Trace]
        private IEnumerable<PreclearanceGrant> GetGrants(DateTime exerciseDate, int companyId, int equityHolderId)
        {
            var compQry = context.EMS_COMPANY_EXTENDED
                .Select(ce => new { ce.COMPANYID });
            var grantsQry = context.BS__EMS_OPTION_GRANTS
                .Join(
                    compQry,
                    g => g.COMPANYID,
                    ce => ce.COMPANYID,
                    (g, ce) => g)
                .Join(
                    context.BS__EMS_STOCK_OPTION_PLANS,
                    g => g.STOCKOPTIONPLANID,
                    p => p.STOCKOPTIONPLANID,
                    (grant, plan) => new
                    {
                        grant,
                        ExerciseableShares = OracleFunctions.F_WRAP_MAX_SHARES_FOR_EXERCISE(
                            grant.GRANTID,
                            exerciseDate),
                        GrantPriceSplitFactor = OracleFunctions.F_EMS_GET_SPLIT_FACTOR(
                            plan.SECURITYID,
                            grant.GRANTDATE,
                        exerciseDate),
                        IsoExerciseTaxedAsNqsoFlag = grant.ISOEXERCISETAXEDASNQSOFLAG.ToLower() == "y",
                        RequireExerciseApproval = grant.REQUIREEXERCISEAPPROVAL.ToLower() == "y",
                        AllowEarlyExercise = grant.ALLOWEARLYEXERCISE == "y" && grant.OPTIONTYPECODE.ToLower() != "pnq",
                        BlockedFromExercise = grant.GRANTACTIONSETUPCODE == 4 && grant.GRANTACTIONSTATUSCODE != 2,
                        LastKnownGoodPrice = OracleFunctions.F_WRAP_GET_MARKET_PRICE(exerciseDate, grant.STOCKOPTIONPLANID ?? 0, "LASTKNOWNGOOD", 0)
                    })
                .Where(g =>
                    g.grant.STATUS.ToLower() == "a" &&
                    g.grant.EQUITYHOLDERID == equityHolderId &&
                    g.grant.COMPANYID == companyId);

            var awardsQry = this.context.V_EMS_ALL_AWARDS
                .Where(aw => aw.EQUITYHOLDERID == equityHolderId && aw.AWARDTYPE.ToLower() == "o")
                .LeftJoin(
                    context.V_EMS_ALL_AWARDS_CALCS.Where(calc => calc.EQUITYHOLDERID == equityHolderId),
                    aw => new { aw.GRANTID, aw.COMPANYID },
                    calc => new { calc.GRANTID, calc.COMPANYID },
                    (aw, calc) => new
                    {
                        EQUITYHOLDERID = aw.EQUITYHOLDERID.Value,
                        aw.COMPANYID,
                        aw.GRANTID,
                        aw.AWARDTYPE,
                        GRANTACCEPTED = aw.GRANTACCEPTED.ToLower() == "true",
                        ACCEPTANCEREQUIRED = aw.ACCEPTANCEREQUIRED.ToLower() == "true",
                        EXERCISED = calc != null ? calc.EXERCISED : null,
                        VESTED = calc != null ? calc.VESTED : null,
                        UNVESTED = calc != null ? calc.UNVESTED : null,
                    }
                );

            var rawGrants = grantsQry
                .Join(
                    awardsQry,
                    g => new { EQUITYHOLDERID = g.grant.EQUITYHOLDERID.Value, COMPANYID = g.grant.COMPANYID.Value, g.grant.GRANTID },
                    aw => new { aw.EQUITYHOLDERID, aw.COMPANYID, aw.GRANTID },
                    (grant, award) => new { award, grant })
                .Select(x => new
                {
                    x.grant.grant.GRANTID,
                    x.grant.grant.GRANTNUMBER,
                    x.grant.grant.STOCKOPTIONPLANID,
                    x.grant.grant.OPTIONTYPECODE,
                    x.grant.grant.STATUS,
                    x.grant.grant.GRANTDATE,
                    x.grant.grant.GRANTPRICE,
                    x.grant.grant.SHARESGRANTED,
                    x.grant.AllowEarlyExercise,
                    x.grant.IsoExerciseTaxedAsNqsoFlag,
                    x.grant.RequireExerciseApproval,
                    x.grant.BlockedFromExercise,
                    x.grant.ExerciseableShares,
                    x.grant.GrantPriceSplitFactor,
                    x.award.AWARDTYPE,
                    x.award.EXERCISED,
                    x.award.VESTED,
                    x.award.GRANTACCEPTED,
                    x.award.ACCEPTANCEREQUIRED,
                    x.award.UNVESTED,
                    x.grant.LastKnownGoodPrice,
                    PreClearanceGrantExists = context.PRECLEARANCE_REQUESTS
                        .Where(r => "P".Equals(r.STATUS) &&
                                    r.EQUITYHOLDERID == equityHolderId &&
                                    r.GRANTID == x.grant.grant.GRANTID)
                        .Select(r => r.GRANTID).Any()
                })
                .ToArray();

            List<PreclearanceGrant> grantsToExercise = new List<PreclearanceGrant>(rawGrants.Length);
            foreach (var grant in rawGrants)
            {

                var grantToExercise = new PreclearanceGrant
                {
                    GrantId = decimal.ToInt32(grant.GRANTID),
                    GrantPrice = decimal.ToDouble(Math.Round(grant.GRANTPRICE.GetValueOrDefault() / grant.GrantPriceSplitFactor.GetValueOrDefault(), 6)),
                    ExerciseableShares = decimal.ToInt32(grant.ExerciseableShares.GetValueOrDefault()),
                    GrantDate = grant.GRANTDATE.GetValueOrDefault(),
                    GrantNumber = grant.GRANTNUMBER,
                    OptionCode = grant.OPTIONTYPECODE,
                    SharesGranted = grant.SHARESGRANTED,
                    PreClearanceGrantExist = grant.PreClearanceGrantExists
                };
                grantsToExercise.Add(grantToExercise);
            }
            return grantsToExercise;
        }

        [Trace]
        private bool ValidateProcessPreclearanceRequest(ProcessPreclearanceRequestModel request, PRECLEARANCE_REQUEST entity, ISaveResult result)
        {
            var valid = true;

            if (entity.STATUS != PreclearanceRequestStatusPendingStr)
            {
                result.Errors.Add("Preclearance Request cannot be processed due status");
                valid = false;
            }

            if (request.IsApproved)
            {

                var preclearanceEndDate = entity.PRECLEARANCEENDDATE.HasValue ? entity.PRECLEARANCEENDDATE.Value : DateTime.Now;
                if (request.ApprovedEndDate.Date < DateTime.Now.Date || request.ApprovedEndDate.Date > preclearanceEndDate.Date)
                {
                    result.Errors.Add("\"Approved End Date\" cannot be in the past or after the \"Requested End Date\"");
                    valid = false;
                }

                if (request.SharesApproved <= 0 || request.SharesApproved > entity.SHARESREQUESTED)
                {
                    result.Errors.Add("\"Shares Approved\" cannot be zero or less and more then \"Shares Requested\"");
                    valid = false;
                }

                if (request.ApproverComment?.Length > MAX_APPROVER_COMMENT_LENGTH)
                {
                    result.Errors.Add("\"Approved Comment\" length cannot be more then " + MAX_APPROVER_COMMENT_LENGTH);
                    valid = false;
                }

            }

            return valid;
        }

        #endregion

        #region Classes
        private class LotWithMeta
        {
            public EMS_LONG_SHARES_LOT Lot { get; set; }
            public string GrantType { get; set; }
            public string GrantPayMethod { get; set; }
            public string TaxPayMethod { get; set; }
            public decimal? GrantId { get; set; }
            public string GrantNumber { get; set; }
            public string AwardNumber { get; set; }
            public decimal? OfferingPeriodId { get; set; }
            public string OfferingPeriodNum { get; set; }
            public decimal? PurchasePeriodNum { get; set; }
            public string EquityHoldeCode { get; set; }
            public string SecurityName { get; set; }
            public decimal? AwardId { get; set; }
            public string ShareElectionMethod { get; set; }
            public DateTime? AvailableSaleDate { get; set; }
            public IEnumerable<LotTransaction> Transactions { get; set; }
            public bool preClearanceLotExist { get; set; }
        }

        #endregion
    }
}
