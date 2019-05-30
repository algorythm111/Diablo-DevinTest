using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Transactions.Enums;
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
    public class ExerciseNqsoBankingSo : BaseDiabloTest
    {
        NQSO award;
        GrantDetailsProfile grantDetailsProfile;

        [SetUp]
        public void SetUp()
        {
            var holder = ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien);
            var plan = ApiClient.GetPlanList().Single(x => x.PlanName == TestData.PlanName.OptionPlan).Id;
            var vesting = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth).Id;

            var date = DateTime.Now.AddMonths(-3);

            award = new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = plan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = vesting,
                AwardNumber = GetNextName(),
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };

            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }

        [Priority(2)]
        [TestCase(20733, -20, SoePayments.FromAccount, SoePayments.PayrollWithholding)]
        [TestCase(20734, -20, SoePayments.CashOrCheck, SoePayments.FromAccount)]
        [TestCase(20735, 20, SoePayments.WithholdToCover, SoePayments.CashOrCheck)]
        public void ExerciseNqsoBanking(int tc, int fmvDelta, string awardPaymentMethod, string taxPaymentMethod)
        {
            ExerciseStatus exerciseStatus = ExerciseStatus.Settled;
            DateTime exerciseDate = DateTime.Today;
            int sharesToExersice = 10;
            decimal fmvForExerciseDate = award.GrantPrice + fmvDelta;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExersice);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.EnterFmvForExerciseDate(fmvForExerciseDate);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmvForExerciseDate));

            var details = exercisePage.SaveExercise();

            Assert.That(details.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
            Assert.That(details.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
            Assert.That(details.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmvForExerciseDate));
            Assert.That(details.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
            Assert.That(details.SharesExercisedAsDecimal, Is.EqualTo(sharesToExersice));
        }
    }
}
