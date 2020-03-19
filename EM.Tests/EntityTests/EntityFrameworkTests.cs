using System;
using System.Data.Entity;
using System.Linq;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities;
using EM.Entities.Exercises;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.EntityTests
{
    public class EntityFrameworkTests
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidModelTest()
        {
            // tests to verify that the model is valid.
            using (var context = new OracleContext())
            {
                // grab all the roles as it is a small table. This will trigger the model build.
                var testQuery = context.BS__EMS_ROLES.AsNoTracking().ToList();

                // if we have data and it didn't explode during the model build, the model is fine
                Assert.NotEmpty(testQuery);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ViewConfigurationTest()
        {
            using (var context = new OracleContext())
            {
                var ems_doc_link = context.V_EMS_P_DOC_LINK.Take(100).ToList();
                var ems_all_status_awards = context.V_EMS_ALL_STATUS_AWARDS.Take(100).ToList();
                var ems_all_awards = context.V_EMS_ALL_AWARDS.Take(100).ToList();
                var ems_all_awards_calc = context.V_EMS_ALL_AWARDS_CALCS.Take(100).ToList();

                Assert.NotEmpty(ems_doc_link);
                Assert.NotEmpty(ems_all_status_awards);
                Assert.NotEmpty(ems_all_awards);
                Assert.NotEmpty(ems_all_awards_calc);
            }
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderInBlackoutTest()
        {
            using (var context = new OracleContext())
            {
                var today = DateTime.Now;
                var grantWithCalcs = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Where(e =>
                        e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID != null &&
                        e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID != null)
                    .Select(e => new
                    {
                        e.EXERCISEID,
                        e.GRANTID,
                        e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                        InBlackout = OracleFunctions.F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD(
                            e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID ?? 0,
                            e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID ?? 0,
                            "s",
                            today,
                            null,
                            e.GRANTPRICEPAYMENTMETHOD,
                            e.TAXPAYMENTMETHOD,
                            e.SHAREELECTION)
                    })
                    .FirstOrDefault();

                Assert.NotNull(grantWithCalcs);
                Assert.NotNull(grantWithCalcs.InBlackout);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardsViewAwardTypeColumnTest()
        {
            // Following statements should not throw any exceptions
            using (var context = new OracleContext())
            {
                var whereOAward = context.V_EMS_ALL_AWARDS.FirstOrDefault(a => a.AWARDTYPE == "o");
                var firstAwardType = context.V_EMS_ALL_AWARDS.Select(a => a.AWARDTYPE).First();
            }
        }

        [Fact(Skip = "DEV only")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FuncWrapGetMarketPrice()
        {
            var planIds = new[] { 14656m, 56841m };
            var asOfDate = DateTime.Now;
            var secEnumTranslator = new SecurityEnumTranslator();
            var opTaxComp = secEnumTranslator.TranslateMarketPriceTransactionType(MarketPriceTransactionType.OptionTaxableCompensation);
            var sar = secEnumTranslator.TranslateMarketPriceTransactionType(MarketPriceTransactionType.SARAppreciation);
            var lastKnownGood = secEnumTranslator.TranslateMarketPriceTransactionType(MarketPriceTransactionType.LastKnownGood);
            // Following statements should not throw any exceptions
            using (var context = new OracleContext())
            {
                var fmvs = context.BS__EMS_STOCK_OPTION_PLANS
                    .Where(p => planIds.Contains(p.STOCKOPTIONPLANID))
                    .Select(p => new
                    {
                        p.STOCKOPTIONPLANID,
                        opTaxComp = OracleFunctions.F_WRAP_GET_MARKET_PRICE(asOfDate, p.STOCKOPTIONPLANID, opTaxComp, 0),
                        sar = OracleFunctions.F_WRAP_GET_MARKET_PRICE(asOfDate, p.STOCKOPTIONPLANID, sar, 0),
                        lastKnownGood = OracleFunctions.F_WRAP_GET_MARKET_PRICE(asOfDate, p.STOCKOPTIONPLANID, lastKnownGood, 0)
                    })
                    .ToList();
                Assert.Equal(planIds.Length, fmvs.Count);
            }
        }

        [Fact(Skip ="DEV only")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExerciseTrx()
        {
            using (var context = new OracleContext())
            {
                var testTrxId = 0;
                int numOfTestExercises = 5;
                context.Database.ExecuteSqlCommand("DELETE FROM EMS_EXERCISE_TRANSACTION WHERE ID = :testTrxId", testTrxId);

                var testExerciseIds = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Where(e => e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID == 4176061)   // balonzo in tda
                    .Select(e => e.EXERCISEID)
                    .Take(numOfTestExercises)
                    .ToArray();
                
                var transactions = testExerciseIds
                    .Select(exerciseId => new EMS_EXERCISE_TRANSACTION
                    {
                        ID = testTrxId,
                        EXERCISEID = exerciseId,
                        CREATEDDATE = DateTime.Now
                    });

                context.EMS_EXERCISE_TRANSACTIONS.AddRange(transactions);
                context.SaveChanges();

                var utxExercises = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .AsNoTracking()
                    .Where(e => e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID == 4176061)   // balonzo in tda
                    .Join(
                        context.EMS_EXERCISE_TRANSACTIONS.AsNoTracking(),
                        e => e.EXERCISEID,
                        et => et.EXERCISEID,
                        (e, et) => new
                        {
                            TrxId = et.ID,
                            Exercise = e
                        }
                    )
                    .GroupBy(x => x.TrxId)
                    .ToDictionary(grp => grp.Key, grp => grp.Select(x => x.Exercise).ToArray());
                Assert.Single(utxExercises);
                var exercises = utxExercises[testTrxId];
                Assert.Equal(testExerciseIds.Length, exercises.Length);
            }
        }
    }
}
