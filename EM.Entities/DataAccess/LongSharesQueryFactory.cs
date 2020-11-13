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

        public IQueryable<HasLongShareLotDetails> GetHasLsLotsQry(LotSource? lotSourceCode = null)
        {
            var createLotStatus = lsEnumTranslator.TranslateLotStatus(LotStatus.Created).ToUpper();
            var lotStatusesToQry = new[] { LotStatus.Created, LotStatus.Queued, LotStatus.Pending, LotStatus.Active, LotStatus.InActive, LotStatus.Imported }
                    .Select(s => lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                    .ToArray();
            var predicate = PredicateBuilder.True<EMS_LONG_SHARES_LOT>();
            if (lotSourceCode != null)
            {
                string lotSource = lsEnumTranslator.TranslateLotSource((LotSource)lotSourceCode).ToUpper();
                predicate = predicate.And(x => lotStatusesToQry.Contains(x.STATUS.ToUpper()));
                predicate = predicate.And(x => x.ACQUISITIONSOURCE.ToUpper() == lotSource);
            }
            else
            {
                predicate = predicate.And(x => lotStatusesToQry.Contains(x.STATUS.ToUpper()));
            }

            return context.EMS_LONG_SHARES_LOTS
                .AsNoTracking()
                .AsExpandable()
                .Where(predicate)
                .Select(l => new HasLongShareLotDetails
                {
                    LOTID = l.LOTID,
                    ACQUISITIONSOURCE = l.ACQUISITIONSOURCE,
                    EMPLOYEETRANSACTIONID = l.EMPLOYEETRANSACTIONID,
                    COMPANYID = l.COMPANYID,
                    EQUITYHOLDERID = l.EQUITYHOLDERID,
                    EXERCISEID = l.EXERCISEID,
                    RSTAXABLEEVENTID = l.RSTAXABLEEVENTID,
                    HasLongSharesLots = l.STATUS != createLotStatus,
                    HasCreatedLongSharesLots = l.STATUS == createLotStatus
                });
        }
    }
}
