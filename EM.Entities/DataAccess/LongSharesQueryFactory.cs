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

        public IQueryable<EMS_LONG_SHARES_LOT> GetActiveLotsQueryUntracked(LotSource lotSourceCode)
        {
            var activeLotStatuses = new[] { LotStatus.Queued, LotStatus.Pending, LotStatus.Active, LotStatus.InActive }
                .Select(s => lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToArray();
            string lotSource = lsEnumTranslator.TranslateLotSource(lotSourceCode).ToUpper();
            return context.EMS_LONG_SHARES_LOTS
                .AsNoTracking()
                .Where(lot =>
                    activeLotStatuses.Contains(lot.STATUS.ToUpper()) &&
                    lot.ACQUISITIONSOURCE.ToUpper() == lotSource);
        }
    }
}
