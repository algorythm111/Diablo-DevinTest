using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class LongSharesLotRepository: ILongSharesLotRepository
    {
        private static readonly log4net.ILog Log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IOracleContext dbContext;
        private readonly IFeatureRepository featureRepository;
        private readonly TaxEnumTranslator taxEnumTranslator;
        private readonly LongSharesEnumTranslator lsEnumTranslator;

        public LongSharesLotRepository(IOracleContext dbContext, IFeatureRepository featureRepository,
            TaxEnumTranslator taxEnumTranslator, LongSharesEnumTranslator lsEnumTranslator)
        {
            this.dbContext = dbContext;
            this.taxEnumTranslator = taxEnumTranslator;
            this.lsEnumTranslator = lsEnumTranslator;
            this.featureRepository = featureRepository;
        }

        public ISaveResult RecalculateLotSharesForRSEvent(int rsEventId, int companyId)
        {
            if (!this.featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled)
            {
                return new SaveResult()
                {
                    Warnings = new List<string> { "LS Feature disabled" }
                };
            }

            RsLotRecalcData rsLotData = this.GetRsLotInformation(rsEventId);
            if (rsLotData == null || rsLotData.Lot == null)
            {
                return new SaveResult()
                {
                    Warnings = new List<string> { "Lot for RS event not found or lot is not in 'Created' state" }
                };
            }

            decimal newLotShares;
            switch (rsLotData.TaxPaymentMethod)
            {
                case TaxPaymentMethod.FromSaleProceeds:
                case TaxPaymentMethod.SellToCover:
                case TaxPaymentMethod.SellAll:
                    return new SaveResult()
                    {
                        Warnings = new List<string> { "STC and PROCEEDS RS Event lots cannot be recalculated" }
                    };

                case TaxPaymentMethod.WithholdToCover:
                    newLotShares = Math.Max(0, rsLotData.RsEventSharesTaxed - rsLotData.RsEventSharesWithheldForTax + rsLotData.DeuShares);
                    break;

                default:
                    newLotShares = Math.Max(0, rsLotData.RsEventSharesTaxed + rsLotData.DeuShares);
                    break;
            }

            var result = new SaveResult();

            rsLotData.Lot.NUMBEROFSHARES = newLotShares;
            result.RecordsChanged += this.dbContext.SaveChanges();

            return result;
        }

        public virtual RsLotRecalcData GetRsLotInformation(decimal rsEventId)
        {
            string createdLotStatus = this.lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            var lotData = this.dbContext.EMS_LONG_SHARES_LOTS
                .Where(l => l.RSTAXABLEEVENTID == rsEventId && l.STATUS == createdLotStatus)
                .Join(
                    this.dbContext.EMS_RS_TAXABLE_EVENTS.AsNoTracking(),
                    lot => lot.RSTAXABLEEVENTID.Value,
                    rs => rs.RSTAXABLEEVENTID,
                    (lot, rs) => new RsLotRecalcData
                    {
                        Lot = lot,
                        RsEventSharesTaxed = rs.SHARESTAXED ?? 0,
                        RsEventSharesWithheldForTax = rs.SHARESWITHHELDFORTAXES ?? 0,
                        DeuShares = rs.DESHARESTAXED ?? 0,
                        TaxPaymentMethodRaw = rs.TAXPAYMENTMETHOD
                    }
                )
                .FirstOrDefault();

            if (lotData == null)
            {
                return null;
            }

            lotData.TaxPaymentMethod = string.IsNullOrEmpty(lotData.TaxPaymentMethodRaw) ?
                TaxPaymentMethod.Undefined :
                this.taxEnumTranslator.TranslateTaxPaymentMethod(lotData.TaxPaymentMethodRaw);

            return lotData;
        }

        public void UpdateLotStatus(decimal lotId, LotStatus lotStatus)
        {
            var lot = this.dbContext.EMS_LONG_SHARES_LOTS.Find(lotId);
            if (lot == null) { return; }
            lot.STATUS = lsEnumTranslator.TranslateLotStatus(lotStatus);
            lot.LASTMODDATETIME = DateTime.Now;
        }
    }

    public class RsLotRecalcData
    {
        public EMS_LONG_SHARES_LOT Lot { get; set; }
        public decimal RsEventSharesTaxed { get; set; }
        public decimal RsEventSharesWithheldForTax { get; set; }
        public decimal DeuShares { get; set; }
        public string TaxPaymentMethodRaw { get; set; }
        public TaxPaymentMethod TaxPaymentMethod { get; set; }
    }
}
