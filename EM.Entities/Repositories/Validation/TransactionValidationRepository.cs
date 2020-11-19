using System;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    public class TransactionValidationRepository : SessionInfoRepository, ITransactionValidationRepository
    {
        private readonly ITransactionRepository _transRepo;

        public TransactionValidationRepository(IOracleContext dbContext, ITransactionRepository transRepo) : base(dbContext)
        {
            _transRepo = transRepo;
        }


        [Transaction]
        public bool IsGrantExpired(int awardId, DateTime exerciseDate)
        {
            var expDate = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == awardId)?.EXPIRATIONDATE ?? DateTime.Now.Date;
            if (expDate == null) throw new NullReferenceException("Cannot locate grant");
            return expDate < exerciseDate;
        }

        [Transaction]
        public decimal MaxSharesForExercise(int awardId, int equityHolderId, int companyId, DateTime exerciseDate)
        {
            var maxShares = context.Database.SqlQuery<decimal?>("SELECT F_WRAP_MAX_SHARES_FOR_EXERCISE(:grantid,:exerdate) FROM DUAL",awardId,exerciseDate.Date).FirstOrDefault();
            return maxShares ?? 0;
        }

        [Transaction]
        public decimal GetGrantPriceForExercise(int awardId)
        {
            var result = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == awardId)?.GRANTPRICE ?? 0;
            return result;
        }

        [Transaction]
        public bool EquityHolderInBlackout(int awardId, int equityHolderId, DateTime exerciseDate,
            AwardPaymentMethod awardPaymentMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var securityId =
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => x.BS__EMS_STOCK_OPTION_PLAN.SECURITYID)
                    .FirstOrDefault() ?? 0;

            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            var oracleParams = new[]
            {
                new OracleParameter("equityholderid",OracleDbType.Decimal).Value = equityHolderId,
                new OracleParameter("securityid",OracleDbType.Decimal).Value = securityId,
                new OracleParameter("asofdate",OracleDbType.Decimal).Value = exerciseDate,
                new OracleParameter("gpm",OracleDbType.Decimal).Value = awardTranslator.TranslateAwardPaymentMethod(awardPaymentMethod),
                new OracleParameter("tpm",OracleDbType.Decimal).Value = taxTranslator.TranslateTaxPaymentMethod(taxPaymentMethod),
                new OracleParameter("se",OracleDbType.Decimal).Value = awardTranslator.TranslateShareElectionMethod(shareElectionMethod),
            };

            var result = context.Database.SqlQuery<string>("select f_ems_is_eqh_in_blackoutperiod(:equityholderid, :securityid, 's', :asofdate, NULL, :gpm, :tpm, :se) from dual", oracleParams).FirstOrDefault();
            return result?.ToUpper() == "Y";
        }

        [Transaction]
        public OptionExercise GetPreChangedExercise(int companyId,int exerciseId)
        {
            // pass through to the real repo for use in a validation setting
            return _transRepo.GetExercise(companyId, exerciseId);
        }

        [Transaction]
        public bool IsCertNumberUsed(int companyId, decimal? certNumber, string certPrefix)
        {
            var count = context.BS__EMS_SECURITY_ISSUES.Count(x=>x.COMPANYID == companyId && x.CERTIFICATENUMBER == certNumber 
                                                                                          && x.BS__EMS_SECURITIES.CERTIFICATEPREFIX == certPrefix);
            return count > 0;
        }

        [Transaction]
        public bool IsSeedCapitalCertNumberUsed(int companyId, decimal? certNumber)
        {
            var count = context.EMS_SEEDCAPITAL_SEC_ISSUE.Count(x => x.COMPANYID == companyId && x.CERTIFICATENUMBER == certNumber);
            return count > 0;
        }

        [Transaction]
        public bool ExerciseIsAgainstVestedSharesOnly(int grantId, decimal sharesToExercise, DateTime exerciseDate)
        {
            // Vested calculations are based on in v_ems_all_awards_calc view - f_ems_get_shares_vested(g2.grantid, 'O', sysdate, 'Y', 'N', 'Y')
            decimal? sharesVested = this.context.BS__EMS_OPTION_GRANTS.AsNoTracking()
                .Where(g => g.GRANTID == grantId)
                .Select(g => OracleFunctions.F_EMS_GET_SHARES_VESTED(g.GRANTID, "O", exerciseDate, "Y", "N", "Y"))
                .FirstOrDefault();

            return Math.Max(0, sharesVested.GetValueOrDefault()) >= sharesToExercise;
        }
    }
}
