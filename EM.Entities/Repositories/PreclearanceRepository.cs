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

namespace EM.Entities.Repositories
{
    public class PreclearanceRepository : SessionInfoRepository, IPreclearanceRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly BlackoutPeriodElectionTranslator _blackoutElectionTranslator;
        private readonly AwardEnumTranslator _awardEnumTranslator;

        public PreclearanceRepository(
            IOracleContext dbContext,
            LongSharesEnumTranslator longSharesEnumTranslator,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            AwardEnumTranslator awardEnumTranslator
        ) : base(dbContext)
        {
            _lsEnumTranslator = longSharesEnumTranslator;
            _blackoutElectionTranslator = blackoutElectionTranslator;
            _awardEnumTranslator = awardEnumTranslator;
        }

        public IGetPreclearanceSharesForSaleResult GetPreclearanceSharesForSale(int companyId, int roleId, int equityHolderId)
        {
            try
            {
                if (!PreclearanceFeatureEnabledForParticipant(companyId))
                {
                    Log.Warn($"{nameof(GetPreclearanceSharesForSale)} PC feature disabled for eqid {equityHolderId}");
                    return new GetPreclearanceSharesForSaleResult();
                }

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
            bool enabled = context.EMS_COMPANY_EXTENDED
                .AsNoTracking()
                .Where(ce => ce.COMPANYID == companyId && ce.PPT_PRT_SHOWLONGSHARES.ToUpper() == "Y")
                .Join(
                    context.EMS_FEATURE_PARTNER_ISSUERS.AsNoTracking().Where(fpi => fpi.ENABLED.ToUpper() == "Y"),
                    ce => ce.COMPANYID,
                    fpi => fpi.COMPANYID,
                    (ce, fpi) => fpi
                )
                .Join(
                    context.EMS_FEATURE_PARTNERS.AsNoTracking().Where(fp => fp.ENABLED.ToUpper() == "Y"),
                    fpi => new { fpi.FEATUREID, fpi.PARTNERID },
                    fp => new { fp.FEATUREID, fp.PARTNERID },
                    (fpi, fp) => fp.FEATUREID
                )
                .Join(
                    context.EMS_FEATURES.AsNoTracking().Where(f => f.FEATURECODE.ToUpper() == FeatureCode.EnablePreClearance.ToString().ToUpper()),
                    fp => fp,
                    f => f.FEATUREID,
                    (fp, f) => true
                )
                .FirstOrDefault();

            return enabled;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        public virtual List<PreclearanceLot> GetPreclearanceSharesRaw(int companyId, int roleId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter, bool checkForBlackouts)
        {
            List<PreclearanceLot> result = null;
            string blackoutLsTrxType = _blackoutElectionTranslator.TranslateTransactionType(BlackoutTransactionType.LongShares);
            var lotDtos = GetLotDataWithMetaQry(companyId, equityHolderId, statusEqualsFilter)
                .Select(x => new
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
                })
                .OrderByDescending(x => x.lotdate)
                .ToList();
            result = new List<PreclearanceLot>(lotDtos.Count);
            // in-memory calculations
            foreach (var dto in lotDtos)
            {

                var source = GetLotSourceId(
                    dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                var availableshares = dto.sourceevent != "ESPP" ? dto.numberofshares : 0;

                result.Add(new PreclearanceLot()
                {
                    LotId = dto.lotid,
                    CostBasis = dto.costbasis,
                    DateAcquired = dto.lotdate,
                    LongShares = availableshares
                });
            }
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
