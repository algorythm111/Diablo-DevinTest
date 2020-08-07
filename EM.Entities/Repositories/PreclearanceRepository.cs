using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Preclearance;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;

namespace EM.Entities.Repositories
{
    public class PreclearanceRepository : SessionInfoRepository, IPreclearanceRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IOracleContext _dbContext;
        private readonly IFeatureRepository _featureRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly BlackoutPeriodElectionTranslator _blackoutElectionTranslator;
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly PreclearanceEnumTranslator _preclearanceEnumTranslator;

        public const string PRECLEARANCE_FEATURE_DISABLED = "PreclearanceFeatureDisabled";
        public const string PRECLEARANCE_INVALID_REQUEST = "PreclearanceInvalidRequest";

        public PreclearanceRepository(
            IOracleContext dbContext,
            IFeatureRepository featureRepository,
            LongSharesEnumTranslator longSharesEnumTranslator,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            AwardEnumTranslator awardEnumTranslator,
            PreclearanceEnumTranslator preclearanceEnumTranslator
        ) : base(dbContext)
        {
            _dbContext = dbContext;
            _featureRepository = featureRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
            _blackoutElectionTranslator = blackoutElectionTranslator;
            _awardEnumTranslator = awardEnumTranslator;
            _preclearanceEnumTranslator = preclearanceEnumTranslator;
        }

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
                Log.Error("Unable to get precleareance shares list for sale.", ex);
                return new GetPreclearanceSharesForSaleResult()
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        public bool PreclearanceFeatureEnabledForParticipant(decimal companyId)
        {
            return _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, (int)companyId).Enabled;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        public virtual List<PreclearanceLot> GetPreclearanceSharesRaw(int companyId, int roleId, int? equityHolderId,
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
                    };
                    var source = GetLotSourceId(
                    dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                    var availableshares = dto.sourceevent != "ESPP" ? dto.numberofshares : 0;
                    return new PreclearanceLot()
                    {
                        LotId = dto.lotid,
                        CostBasis = dto.costbasis,
                        DateAcquired = dto.lotdate,
                        LongShares = availableshares
                    };
                })
                .ToList();
            return result;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        private IQueryable<LotWithMeta> GetLotDataWithMetaQry(int companyId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
            var sellAllMethodValue = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

            var statusValues = (statusEqualsFilter ?? Enumerable.Empty<LotStatus>())
                .Distinct()
                .Select(s => _lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToList();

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
                        offeringPeriodId = espp == null ? (decimal?)null : espp.OFFERINGPERIODID
                    }
                )
                .LeftJoin(
                    rsEventsAndAwards,
                    x => x.lot.RSTAXABLEEVENTID,
                    r => r.RSTAXABLEEVENTID,
                    (x, r) => new LotWithMeta
                    {
                        Lot = x.lot,
                        ShareElectionMethod = x.exercise.SHAREELECTION ?? null
                    }
                )
                .Where(x => x.Lot.COMPANYID == companyId && (equityHolderId == null || x.Lot.EQUITYHOLDERID == equityHolderId) &&
                            (x.ShareElectionMethod == null || !x.ShareElectionMethod.Equals(sellAllMethodValue)) &&
                            (!statusValues.Any() || statusValues.Contains(x.Lot.STATUS.ToUpper())));
            return lotWithMeta;
        }

        public string GetLotSourceId(string source, decimal? pp, string op, string grantNum, string awardNum)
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

        public async Task<ISaveResult> UpdatePreclearanceRequestStatusAsync(UpdatePreclearanceRequestStatus model, decimal equityHolderId, decimal companyId)
        {
            if (model == null)
            {
                Log.Warn($"{nameof(UpdatePreclearanceRequestStatusAsync)} invalid request for EquityholderId {equityHolderId}");
                var errorResult = new SaveResult();
                errorResult.AddError(PRECLEARANCE_INVALID_REQUEST);
                return errorResult;
            }

            // check for feature flag
            if (!this.PreclearanceFeatureEnabledForParticipant(companyId))
            {
                Log.Warn($"{nameof(UpdatePreclearanceRequestStatusAsync)} Preclearance feature disabled for EquityholderId {equityHolderId}");
                var errorResult = new SaveResult();
                errorResult.AddError(PRECLEARANCE_FEATURE_DISABLED);
                return errorResult;
            }
            
            var result = new SaveResult();

            var entity = await _dbContext.PRECLEARANCE_REQUESTS.FindAsync(model.PreclearanceRequestId);
            if (entity == null)
            {
                Log.Warn($"{nameof(UpdatePreclearanceRequestStatusAsync)} Preclearance not found for EquityholderId {equityHolderId}");
                var errorResult = new SaveResult();
                errorResult.AddError(PRECLEARANCE_INVALID_REQUEST);
                return errorResult;
            }

            entity.STATUS = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(model.Status);

            result.RecordsChanged += await _dbContext.SaveChangesAsync();

            return result;
        }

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
        }
    }
}
