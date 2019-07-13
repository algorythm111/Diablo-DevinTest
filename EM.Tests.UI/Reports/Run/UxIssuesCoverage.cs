using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;

namespace EM.Tests.UI.Reports.Run
{
    public class UxIssuesCoverage : BaseDiabloTest
    {
        /// <summary>
        /// 1. Select a grant that has multiple exercises.  
        /// 2. Reports > Run Reports > Participant Summary
        /// 3. Filter for the grant that was identified in step 1:
        /// Result: Exercises on the report need to match exactly what is in the transaction.
        /// </summary>
        [Test]
        [Priority(1)]
        public void RunParticipantSummaryReportMultipleExercisesOnGrant_TC28569()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = new ISO
            {
                GrantDate = DateTime.Now.AddDays(-5),
                VestingStartDate = DateTime.Now.AddDays(-5),
                AccountingCreateDate = DateTime.Now.AddDays(-5),
                EquityHolder = equityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 100,
                GrantPrice = 100,
                OptionExpirationDate = DateTime.Now.AddYears(10),
                VestingTemplateId = TestData.VestingTemplateId.Cliff
            };

            var grantId = ApiClient.CreateAwardWithAutoNumber(award).CheckSuccess().CreatedIds.Single();
            ApiClient.ActivatePendingOption(grantId);

            ProcessTransaction(grantId, DateTime.Now.AddDays(-3));
            ProcessTransaction(grantId, DateTime.Now.AddDays(-2));
            ProcessTransaction(grantId, DateTime.Now.AddDays(-1));

            var page = ReportsManager.Load(ReportsEnum.ParticipantSummary);
            page.AddParticipantToFilter(equityHolder.LastName);
            using (var launcher = ReportLaunchActions.RunStandard())
            {
                var list = launcher.GetReportCells();
                var sublist3 = list.FindAll(x => x.Text == DiabloHelper.Date(DateTime.Now.AddDays(-3)));
                var sublist2 = list.FindAll(x => x.Text == DiabloHelper.Date(DateTime.Now.AddDays(-2)));
                var sublist1 = list.FindAll(x => x.Text == DiabloHelper.Date(DateTime.Now.AddDays(-1)));
                Assert.That(sublist1, Has.Exactly(1).Items);
                Assert.That(sublist2, Has.Exactly(1).Items);
                Assert.That(sublist3, Has.Exactly(1).Items);
            }
        }


        TransactionDetails ProcessTransaction(int grantId, DateTime date)
        {
            new GrantDetailsProfile(Driver, output, "ISO", grantId.ToString(), SecuredPage).Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.EnterExerciseDate(date);
            newExPage.EnterSharesToExercise(10);
            newExPage.SelectExcersiceMode(ExerciseMode.Transacted);
            newExPage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            newExPage.EnterFmvForExerciseDate(50);
            newExPage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            return newExPage.SaveExercise();
        }

        /// <summary>
        /// 1. Filter for Report Title: All Awards – Expense Accrual – by Subsidiary
        /// 2. Report Date Range: 7/2/2017 to 8/26/2017, Monthly/Quarterly/Yearly: Monthly; Award Date Range: 10/1/2016 to 10/1/2016
        /// 3. Actions > Run Standard
        /// Result: Notice that the award numbers are not links, and clicking on one does not do anything
        /// </summary>
        [Test]
        [Priority(1)]
        public void TC27552()
        {
            var page = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            page.SelectPeriod(PeriodType.Monthly);
            using (var launcher = ReportLaunchActions.RunStandard())
            {
                var list1 = launcher.GetReportColumnValues(2);
                foreach (var item in list1)
                {
                    item.Click();
                }
                var list2 = launcher.GetReportColumnValues(2);
                Assert.AreEqual(list1.Count, list2.Count);
            }
        }
    }
}