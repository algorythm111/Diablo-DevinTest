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
            return x => x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "I" ? AwardType.ISO :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "ISO" ? AwardType.ISO :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "N" ? AwardType.NQSO :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "NQSO" ? AwardType.NQSO :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "SSAR" ? AwardType.SSAR :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "CSAR" ? AwardType.CSAR :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PNQ" ? AwardType.PNQ :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "A" ? AwardType.RSA :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "RSA" ? AwardType.RSA :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "P" ? AwardType.RSP :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "RSP" ? AwardType.RSP :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "U" ? AwardType.RSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "RSU" ? AwardType.RSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSS" ? AwardType.PSS :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "CRSU" ? AwardType.CRSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSU" ? AwardType.PSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "CPSU" ? AwardType.CPSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "DSU" ? AwardType.DSU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSA" ? AwardType.PSA :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "UKU" ? AwardType.UKU :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "UKA" ? AwardType.UKA :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSS-B" ? AwardType.PSSB :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSS-M" ? AwardType.PSSM :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSU-B" ? AwardType.PSUB :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSU-M" ? AwardType.PSUM :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "CPSU-B" ? AwardType.CPSUB :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "CPSU-M" ? AwardType.CPSUM :
            x.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PIU" ? AwardType.PIU :
            ((AwardType?)null).Value;
        }

        public Expression<Func<EMS_RS_AWARD, DateTime, string>> RsAwardGrantStatusString()
        {
            Expression<Func<EMS_RS_AWARD, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_EMS_RS_SHARE_BALANCE(g.RSAWARDID, asOfDate, "N", "N");
            Expression<Func<string, decimal, string>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS, balanceSelector.Invoke(g, asOfDate));
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, AwardType>> StockOptionAwardTypeSelector()
        {
            return x => x.OPTIONTYPECODE.ToUpper() == "I" ? AwardType.ISO :
            x.OPTIONTYPECODE.ToUpper() == "ISO" ? AwardType.ISO :
            x.OPTIONTYPECODE.ToUpper() == "N" ? AwardType.NQSO :
            x.OPTIONTYPECODE.ToUpper() == "NQSO" ? AwardType.NQSO :
            x.OPTIONTYPECODE.ToUpper() == "SSAR" ? AwardType.SSAR :
            x.OPTIONTYPECODE.ToUpper() == "CSAR" ? AwardType.CSAR :
            x.OPTIONTYPECODE.ToUpper() == "PNQ" ? AwardType.PNQ :
            x.OPTIONTYPECODE.ToUpper() == "A" ? AwardType.RSA :
            x.OPTIONTYPECODE.ToUpper() == "RSA" ? AwardType.RSA :
            x.OPTIONTYPECODE.ToUpper() == "P" ? AwardType.RSP :
            x.OPTIONTYPECODE.ToUpper() == "RSP" ? AwardType.RSP :
            x.OPTIONTYPECODE.ToUpper() == "U" ? AwardType.RSU :
            x.OPTIONTYPECODE.ToUpper() == "RSU" ? AwardType.RSU :
            x.OPTIONTYPECODE.ToUpper() == "PSS" ? AwardType.PSS :
            x.OPTIONTYPECODE.ToUpper() == "CRSU" ? AwardType.CRSU :
            x.OPTIONTYPECODE.ToUpper() == "PSU" ? AwardType.PSU :
            x.OPTIONTYPECODE.ToUpper() == "CPSU" ? AwardType.CPSU :
            x.OPTIONTYPECODE.ToUpper() == "DSU" ? AwardType.DSU :
            x.OPTIONTYPECODE.ToUpper() == "PSA" ? AwardType.PSA :
            x.OPTIONTYPECODE.ToUpper() == "UKU" ? AwardType.UKU :
            x.OPTIONTYPECODE.ToUpper() == "UKA" ? AwardType.UKA :
            x.OPTIONTYPECODE.ToUpper() == "PSS-B" ? AwardType.PSSB :
            x.OPTIONTYPECODE.ToUpper() == "PSS-M" ? AwardType.PSSM :
            x.OPTIONTYPECODE.ToUpper() == "PSU-B" ? AwardType.PSUB :
            x.OPTIONTYPECODE.ToUpper() == "PSU-M" ? AwardType.PSUM :
            x.OPTIONTYPECODE.ToUpper() == "CPSU-B" ? AwardType.CPSUB :
            x.OPTIONTYPECODE.ToUpper() == "CPSU-M" ? AwardType.CPSUM :
            x.OPTIONTYPECODE.ToUpper() == "PIU" ? AwardType.PIU :
            ((AwardType?)null).Value;
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> StockOptionGrantStatusString()
        {
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(g.GRANTID, asOfDate);
            Expression<Func<string, decimal, string>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS, balanceSelector.Invoke(g, asOfDate));
        }

        private Expression<Func<string, decimal, string>> GrantStatusSelector()
        {
            return (status, shareBalance) =>
               shareBalance > 0 && status != "R" && status != "P" ? "Active" :
               shareBalance <= 0 && status != "R" && status != "P" ? "Inactive" :
               status == "V" ? "Replaced" :
               status == "R" ? "Repriced" :
               status == "P" ? "Pending" :
               status == "C" ? "Cancelled" :
               status == "A" ? "Active" :
               status == "X" ? "Terminated" :
               status == "I" ? "Inactive " :
               null;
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

        public Expression<Func<BS__EMS_OPTION_GRANT, DateTime, GrantStatus?>> StockOptionGrantStatus()
        {
            throw new NotImplementedException();
        }

        public Expression<Func<EMS_RS_AWARD, DateTime, GrantStatus?>> RsAwardGrantStatus()
        {
            throw new NotImplementedException();
        }
    }
}
