using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExercisePnqBankingTests : BaseDiabloTest
    {
        PNQ award;
        GrantDetailsProfile grantDetailsProfile;

        [SetUp]
        public void SetUp()
        {
            var holder = ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien);
            var plan = ApiClient.GetPlanList().ToList().First(x => x.PlanName == TestData.PlanName.OptionPlan).Id;
            var vesting = ApiClient.GetVestingTemplates().ToList().First(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth).Id;
            var perfCycle = ApiClient.GetPerformanceCycleParameters().ToList().First(x => x.CycleScheduleName == TestData.PerformanceCycleName.OneMonthCycle).Id;
            var date = DateTime.Now.AddMonths(-3);

            award = new PNQ
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = plan,
                SharesGranted = 200,
                GrantPrice = 100,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = perfCycle,
                VestingTemplateId = vesting,
                AwardNumber = GetNextName(),
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };

            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }

        [Priority(2)]
        [TestCase(20728, 20, ExerciseStatus.Settled, -20, SoePayments.Loan, SoePayments.FromAccount, null)]
        [TestCase(20729, 120, ExerciseStatus.Settled, -20, SoePayments.FromAccount, SoePayments.PayrollWithholding, null)]
        [TestCase(20730, 20, ExerciseStatus.Settled, 20, SoePayments.Cashless, null, 10)]
        [TestCase(20731, 120, ExerciseStatus.Settled, 0, SoePayments.SellToCover, SoePayments.CashOrCheck, 10)]
        [TestCase(20732, 120, ExerciseStatus.Transacted, -20, SoePayments.Cashless, null, 10)]
        public void ExercisePnqBanking(int TC, int performanceFactor, ExerciseStatus exerciseStatus, int fmvDelta, 
            string awardPaymentMethod, string taxPaymentMethod, decimal? salePrice)
        {
            DateTime exerciseDate = DateTime.Today;
            int sharesToExercise = 10;
            decimal fmvForExerciseDate = award.GrantPrice + fmvDelta;

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.EnterFmvForExerciseDate(fmvForExerciseDate);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);

            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (salePrice != null) exercisePage.EnterSalePrice((decimal)salePrice);

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmvForExerciseDate));

            var details = exercisePage.SaveExercise();
            Assert.That(details.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
            if (taxPaymentMethod != null) Assert.That(details.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
            Assert.That(details.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmvForExerciseDate));
            Assert.That(details.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
            Assert.That(details.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
        }
    }
}
