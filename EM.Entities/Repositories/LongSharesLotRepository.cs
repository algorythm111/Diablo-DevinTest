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
                    Warnings = new List<string> { "Lot for RS WHTC event not found or lot is not in 'Created' state" }
                };
            }

            var result = new SaveResult();
            decimal newLotShares = Math.Max(0, rsLotData.RsEventSharesTaxed.GetValueOrDefault() - rsLotData.RsEventSharesWithheldForTax.GetValueOrDefault());

            rsLotData.Lot.NUMBEROFSHARES = newLotShares;
            result.RecordsChanged += this.dbContext.SaveChanges();

            return result;
        }

        public virtual RsLotRecalcData GetRsLotInformation(decimal rsEventId)
        {
            string whtcTpm = this.taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.WithholdToCover);
            string createdLotStatus = this.lsEnumTranslator.TranslateLotStatus(LotStatus.Created);

            var rsQry = this.dbContext.EMS_RS_TAXABLE_EVENTS
                .AsNoTracking()
                .Where(rs => rs.TAXPAYMENTMETHOD == whtcTpm)
                .Select(rs => new
                {
                    rs.RSTAXABLEEVENTID,
                    rs.SHARESTAXED,
                    rs.SHARESWITHHELDFORTAXES
                });

            return this.dbContext.EMS_LONG_SHARES_LOTS
                .Where(l => l.RSTAXABLEEVENTID == rsEventId && l.STATUS == createdLotStatus)
                .Join(
                    rsQry,
                    lot => lot.RSTAXABLEEVENTID.Value,
                    rs => rs.RSTAXABLEEVENTID,
                    (lot, rs) => new RsLotRecalcData
                    {
                        Lot = lot,
                        RsEventSharesTaxed = rs.SHARESTAXED,
                        RsEventSharesWithheldForTax = rs.SHARESWITHHELDFORTAXES
                    }
                )
                .FirstOrDefault();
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
        public decimal? RsEventSharesTaxed { get; set; }
        public decimal? RsEventSharesWithheldForTax { get; set; }
    }
}
