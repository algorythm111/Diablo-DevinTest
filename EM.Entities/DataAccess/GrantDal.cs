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
        public Expression<Func<EMS_RS_AWARD, DateTime, string>> RsAwardGrantStatusString()
        {
            Expression<Func<EMS_RS_AWARD, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_EMS_RS_SHARE_BALANCE(g.RSAWARDID, asOfDate, "N", "N");
            Expression<Func<string, decimal, string>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS.ToUpper(), balanceSelector.Invoke(g, asOfDate));
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> StockOptionGrantStatusString()
        {
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, decimal>> balanceSelector = (g, asOfDate) => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(g.GRANTID, asOfDate);
            Expression<Func<string, decimal, string>> subSelector = this.GrantStatusSelector();
            return (g, asOfDate) => subSelector.Invoke(g.STATUS.ToUpper(), balanceSelector.Invoke(g, asOfDate));
        }

        private Expression<Func<string, decimal, string>> GrantStatusSelector()
        {
            return (status, shareBalance) =>
               shareBalance > 0 && status != "R" && status != "P" ? nameof(GrantStatus.Active) :
               shareBalance <= 0 && status != "R" && status != "P" ? nameof(GrantStatus.Inactive) :
               status == "V" ? nameof(GrantStatus.Replaced) :
               status == "R" ? nameof(GrantStatus.Repriced) :
               status == "P" ? nameof(GrantStatus.Pending) :
               status == "C" ? nameof(GrantStatus.Cancelled) :
               status == "A" ? nameof(GrantStatus.Active) :
               status == "X" ? nameof(GrantStatus.Terminated) :
               status == "I" ? nameof(GrantStatus.Inactive) :
               null;
        }

        public Expression<Func<EMS_RS_AWARD, string>> RsAwardAwardTypeSelector()
        {
            var awardTypeSelector = this.AwardTypeSelector();
            return x => awardTypeSelector.Invoke(x.RESTRICTEDSTOCKTYPECODE.ToUpper());
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, string>> StockOptionAwardTypeSelector()
        {
            var awardTypeSelector = this.AwardTypeSelector();
            return x => awardTypeSelector.Invoke(x.OPTIONTYPECODE.ToUpper());
        }

        private Expression<Func<string, string>> AwardTypeSelector()
        {
            return x => x == "ALL" ? nameof(AwardType.ALL) :
                x == "I" ? nameof(AwardType.ISO) :
                x == "ISO" ? nameof(AwardType.ISO) :
                x == "N" ? nameof(AwardType.NQSO) :
                x == "NQSO" ? nameof(AwardType.NQSO) :
                x == "SSAR" ? nameof(AwardType.SSAR) :
                x == "CSAR" ? nameof(AwardType.CSAR) :
                x == "PNQ" ? nameof(AwardType.PNQ) :
                x == "A" ? nameof(AwardType.RSA) :
                x == "RSA" ? nameof(AwardType.RSA) :
                x == "P" ? nameof(AwardType.RSP) :
                x == "RSP" ? nameof(AwardType.RSP) :
                x == "U" ? nameof(AwardType.RSU) :
                x == "RSU" ? nameof(AwardType.RSU) :
                x == "PSS" ? nameof(AwardType.PSS) :
                x == "CRSU" ? nameof(AwardType.CRSU) :
                x == "PSU" ? nameof(AwardType.PSU) :
                x == "CPSU" ? nameof(AwardType.CPSU) :
                x == "DSU" ? nameof(AwardType.DSU) :
                x == "PSA" ? nameof(AwardType.PSA) :
                x == "UKU" ? nameof(AwardType.UKU) :
                x == "UKA" ? nameof(AwardType.UKA) :
                x == "PSS-B" ? nameof(AwardType.PSSB) :
                x == "PSS-M" ? nameof(AwardType.PSSM) :
                x == "PSU-B" ? nameof(AwardType.PSUB) :
                x == "PSU-M" ? nameof(AwardType.PSUM) :
                x == "CPSU-B" ? nameof(AwardType.CPSUB) :
                x == "CPSU-M" ? nameof(AwardType.CPSUM) :
                x == "PIU" ? nameof(AwardType.PIU) :
                null;
        }

    }
}
