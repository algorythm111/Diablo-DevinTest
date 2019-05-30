using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class Integration : BaseDiabloTest
    {
        [Priority(1)]
        [TestCase(30599, new[] { AwardType.NQSO, AwardType.RSU }, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(30600, new[] { AwardType.NQSO, AwardType.RSU }, null, null)]
        [TestCase(30602, new[] { AwardType.ISO, AwardType.RSU }, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        public void CreatePptLoginChangePasswordExercise(int TC, AwardType[] awardTypes, AwardPaymentMethod? awardPaymentMethod, TaxPaymentMethod? taxPaymentMethod)
        {
            var hireDate = DateTime.Today.AddMonths(-13);
            var awardDate = hireDate.AddDays(1);
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCompanyInfo.HireDate = hireDate;
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var awards = awardTypes.AsParallel().Select(awardType =>
            {
                var award = AwardFactory.CreateAward(awardType, equityHolder.Id, null, TestData.VestingTemplateId.OneYear, null, awardDate);
                award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
                award.GrantPackageCode = grantPackageCode;
                award.GrantActionStatus = GrantActionStatus.Pending;
                award.AwardNumber = GetNextName();
                award = TestTemporaryEntities.CreateAndGetAward(award, true);
                return award;
            }).ToList();

            var awardNumbers = awards.Select(x => x.AwardNumber);

            // Release Package
            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.ReleaseGrantsInPackageForViewing(grantPackageCode, awardNumbers.ToArray());

            var portal = new PortalTest(Driver2, account);
            var portfolio = portal.Portfolio.Load();
            Assert.That(portfolio.Grants.Count, Is.EqualTo(awardTypes.Length));

            foreach (var awardNumber in awardNumbers)
            {
                portfolio.Load().Accept(awardNumber, equityHolder.LastName);
            }

            var award1Number = awardNumbers.First();
            var step2 = portal.ExerciseWizard.Load().SelectGrant(award1Number).Next();
            var sharesToExercise = step2.ExercisableAsInt / 2;
            step2.EnterSharesToExercise(sharesToExercise);
            var step3 = step2.Next();

            if (awardPaymentMethod == null && taxPaymentMethod == null)
            {
                step3.SelectCashless();
                Assert.False(step3.GrantPricePaymentMethodDisplayed);
                Assert.False(step3.TaxesDuePaymentMethodDisplayed);
            }
            else
            {
                step3.SelectOtherExerciseElection();
                step3.SelectGrantPricePaymentMethod(awardPaymentMethod.Value);
                step3.SelectTaxesDuePaymentMethod(taxPaymentMethod.Value);
            }

            var reminder = step3.Next();
            var finalStep = reminder.CloseWindow();
            var exerciseDetail = finalStep.Continue();
            exerciseDetail.ElectToExercise();

            var details = EquityTransactionsList.Load().OpenTransaction(award1Number);
            Assert.That(details.GrantNumber, Is.EqualTo(award1Number));
            Assert.That(details.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
        }
    }
}
