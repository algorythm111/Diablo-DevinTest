using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Transactions;
using EM.Entities.Awards;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Functions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class GrantDal : IGrantDal
    {
        private readonly IAwardEnumTranslator _awardEnumTranslator;

        public GrantDal(IAwardEnumTranslator awardEnumTranslator)
        {
            _awardEnumTranslator = awardEnumTranslator;
        }

        public Expression<Func<EMS_RS_AWARD, AwardType>> RsAwardAwardTypeSelector()
        {
            var awardTypeSelector = this.AwardTypeSelector();
            return x => awardTypeSelector.Invoke(x.RESTRICTEDSTOCKTYPECODE).Value;
        }

        public Expression<Func<EMS_RS_AWARD, DateTime, GrantStatus?>> RsAwardGrantStatus()
        {
            Expression<Func<EMS_RS_AWARD, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_EMS_RS_SHARE_BALANCE(g.RSAWARDID, asOfDate, "N", "N");
            Expression<Func<string, decimal, GrantStatus?>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS, balanceSelector.Invoke(g, asOfDate));
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, AwardType>> StockOptionAwardTypeSelector()
        {
            var awardTypeSelector = this.AwardTypeSelector();
            return x => awardTypeSelector.Invoke(x.OPTIONTYPECODE).Value;
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, DateTime, GrantStatus?>> StockOptionGrantStatus()
        {
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(g.GRANTID, asOfDate);
            Expression<Func<string, decimal, GrantStatus?>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS, balanceSelector.Invoke(g, asOfDate));
        }

        private Expression<Func<string, decimal, GrantStatus?>> GrantStatusSelector()
        {
            return (status, shareBalance) =>
               shareBalance > 0 && status != "R" && status != "P" ? GrantStatus.Active :
               shareBalance <= 0 && status != "R" && status != "P" ? GrantStatus.Inactive :
               status == "V" ? GrantStatus.Replaced :
               status == "R" ? GrantStatus.Repriced :
               status == "P" ? GrantStatus.Pending :
               status == "C" ? GrantStatus.Cancelled :
               status == "A" ? GrantStatus.Active :
               status == "X" ? GrantStatus.Terminated :
               status == "I" ? GrantStatus.Inactive :
               (GrantStatus?)null;
        }

        private Expression<Func<string, AwardType?>> AwardTypeSelector()
        {
            return this.GetAwardTypeEnumTranslator(_awardEnumTranslator);
        }

        private Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator(IAwardEnumTranslator awardEnumTranslator)
        {
            return GetAwardTypeEnumTranslator<AwardType?>(awardEnumTranslator,
                () => null,
                x => () => x);
        }

        private Expression<Func<string, T>> GetAwardTypeEnumTranslator<T>(IAwardEnumTranslator awardEnumTranslator,
            Expression<Func<T>> defaultVal,
            Func<AwardType, Expression<Func<T>>> selector)
        {
            Expression<Func<string, T>> translator = x => defaultVal.Invoke();

            IEnumerable<AwardType> awardTypeTranslation = Enum.GetValues(typeof(AwardType))
                .OfType<AwardType>();

            foreach (AwardType awardType in awardTypeTranslation)
            {
                if (awardEnumTranslator.AwardTypeDbValues.TryGetValue(awardType, out List<string> dbValues))
                {
                    foreach (string dbValue in dbValues)
                    {
                        Expression<Func<T>> awardTypeString = selector(awardType);
                        Expression<Func<string, T>> inner = x => x == dbValue ? awardTypeString.Invoke() : translator.Invoke(x);
                        translator = inner.Expand();
                    }
                }
            }

            return translator;
        }
    }
}
