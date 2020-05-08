using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess
{
    public class LongSharesQueryFactory : ILongSharesQueryFactory
    {
        private readonly IOracleContext context;
        private readonly LongSharesEnumTranslator lsEnumTranslator;

        public LongSharesQueryFactory(IOracleContext context, LongSharesEnumTranslator lsEnumTranslator)
        {
            this.context = context;
            this.lsEnumTranslator = lsEnumTranslator;
        }

        public IQueryable<HasLongShareLotDetails> GetHasLsLotsQry(LotSource lotSourceCode)
        {
            var createLotStatus = lsEnumTranslator.TranslateLotStatus(LotStatus.Created).ToUpper();
            var lotStatusesToQry = new[] { LotStatus.Created, LotStatus.Queued, LotStatus.Pending, LotStatus.Active, LotStatus.InActive }
                .Select(s => lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToArray();
            string lotSource = lsEnumTranslator.TranslateLotSource(lotSourceCode).ToUpper();
            return context.EMS_LONG_SHARES_LOTS
                .AsNoTracking()
                .Where(lot =>
                    lotStatusesToQry.Contains(lot.STATUS.ToUpper()) &&
                    lot.ACQUISITIONSOURCE.ToUpper() == lotSource)
                .Select(l => new HasLongShareLotDetails
                {
                    LOTID = l.LOTID,
                    ACQUISITIONSOURCE = l.ACQUISITIONSOURCE,
                    EMPLOYEETRANSACTIONID = l.EMPLOYEETRANSACTIONID,
                    EQUITYHOLDERID = l.EQUITYHOLDERID,
                    EXERCISEID = l.EXERCISEID,
                    RSTAXABLEEVENTID = l.RSTAXABLEEVENTID,
                    HasLongSharesLots = l.STATUS != createLotStatus,
                    HasCreatedLongSharesLots = l.STATUS == createLotStatus
                });
        }
    }
}
