using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class OptionExerciseMisc : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void OptionExerciseSelectParticipantAndViewGrants_TC24316()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var awards = new List<StockOption>()
            {
                AwardFactory.CreateISO(equityHolder.Id),
                AwardFactory.CreateNQSO(equityHolder.Id),
                AwardFactory.CreateSSAR(equityHolder.Id),
            };

            awards = awards.Select(x => TestTemporaryEntities.CreateAndGetAward(x, true)).ToList();

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var grants = NewOptionExercisePage.Items;

            Assert.That(grants.Select(x => x.GrantNumber), Is.EquivalentTo(awards.Select(x => x.AwardNumber)));
        }

        [Priority(1)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)] // no grant on 
        public void WithholdTransactionForCompletedGrant_TC27571(AwardType awardType)
        {
            string country = TestData.Country.UnitedStates;
            string state = TestData.State.California;
            var grantDate = DateTime.Today.AddYears(-2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, country, state);
            equityHolder.WithAddress(AddressType.Work, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (StockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, null, null, null, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award.GrantPrice = 1;
            if (award is ISO) ((ISO)award).TaxAsNQSO = true;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            if (award is PNQ)
            {
                //TODO grant is missing on process performance event page. Bug? 04/30/2018
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
            }

            // Ensure there are taxes associated with the participant and the equity type.
            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName()).AddRate(new DateTime(2010, 1, 1), 2.345m);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Complete an exercise for the grant use Withhold to Cover for Both the Grant Payment and the Taxes withheld. 
            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(DateTime.Today);
            exercisePage.EnterSharesToExercise(100);
            exercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            exercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.WithholdToCover);
            exercisePage.EnterFmvForExerciseDate(200);

            exercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            exercisePage.EnterFmvForSharePayment(50);

            var transactionDetails = exercisePage.SaveExercise();

            var totalGrantPrice = transactionDetails.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Grant Price");
            var totalTaxesDue = transactionDetails.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due");

            log.Debug(totalGrantPrice.Focus());
            Assert.That(totalGrantPrice.ShareValue, Is.Not.Empty);
            //Assert.True(totalGrantPrice.ShareValueAsDecimal > 0, "totalGrantPrice.ShareValueAsInt > 0"); // todo check why there is no tax item applied

            log.Debug(totalTaxesDue.Focus());
            Assert.That(totalGrantPrice.ShareValue, Is.Not.Empty);
            //Assert.True(totalTaxesDue.ShareValueAsDecimal > 0, "totalTaxesDue.ShareValueAsInt > 0");
        }
    }
}
