using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Users;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class ConfirmationText : BaseDiabloTest
    {
        EquityHolder equityHolder;
        UserAccount userAccount;
        NQSO award;

        PortalTest portalTest;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            userAccount = FixtureTemporaryEntities.CreatePortalUser(equityHolder);

            var date = DateTime.Now.AddDays(-1);
            award = new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                OptionExpirationDate = date.AddYears(10),
            };
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // create transaction
            var ex = new ExerciseSubmission
            {
                AwardId = award.Id,
                EquityHolderId = equityHolder.Id,
                CompanyId = CompanyId,

                ExerciseDate = DateTime.Now,
                SharesToExercise = 11m,
                ExerciseStatus = ExerciseStatus.Transacted,
                AwardPaymentMethod = AwardPaymentMethod.CashCheck,
                TaxPaymentMethod = TaxPaymentMethod.CashCheck,
                FMVforExerciseDate = 12m,
                Take83bElection = false,

                AdvisorId = 0,
                BrokerId = 0,
                BypassAutomaticExecution = false,
                ElectionDateFor83b = null,
                FMVforSharePayment = 13m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = OrderActionType.None,
                SalePrice = 0m,
                SellRemaining = false,
                ShareElectionMethod = ShareElectionMethod.HoldAll,
                StockSwapMethod = StockSwapMethod.Surrender,
                SurrenderedShares = 15m,
            };
            ApiClient.SubmitNewExercise(ex);
        }

        [SetUp]
        public void SetUp()
        {
            portalTest = new PortalTest(Driver, userAccount);
        }

        [Priority(1)]
        [TestCase(20108, "Testing the Initial Tax Election Confirmation Text")]
        [TestCase(20109, "Testing the Change Tax Election Confirmation Text")]
        [TestCase(20110, "Testing the Submit Tax Election Confirmation Text")]
        public void ConfirmationTextCases(int TC, string message)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowTransactionsTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.PaymentInstructionsForEmployeeExercise = message;
            ApiClient.UpdateCompany(company);

            portalTest.Dashboard.Reload();
            portalTest.Transactions.Load();

            var transaction = new WebDriverWait(Driver, TimeSpan.FromSeconds(10))
                .Until(d => portalTest.Transactions.Transactions.FirstOrDefault(t => t.GrantNumber == award.AwardNumber));

            var exPage = transaction.PayInfo();
            Assert.That(exPage.PaymentInstructions, Is.EqualTo(message));
        }
    }
}
