using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class RestrictedStockDeferrals : BaseDiabloTest
    {
        ParticipantDetailsProfile ppt;
        EquityHolder equityHolder;

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            ppt = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
        }


        private void TestMethod(string grantDate, string releaseDateAfterDeferral, bool releaseAtTermination)
        {
            // add security prices
            ApiClient.CreateMarketPrices(TestData.SecurityId.OptionShares, DiabloHelper.ParseDate(grantDate).AddDays(3));

            var grantPrice = StaticRandom.GetIntAsString(10, 50);
            var grantShares = StaticRandom.GetIntAsString(100, 500);
            var termDate = DateTime.Now.AddDays(-10);

            // select participant
            var Grid = NewGrantParticipant.Load().Grid;
            Grid.FilterBy(GrantsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Grid.SelectRow(0);

            // create grant
            var basic = NewGrantParticipant.Next();
            var details = basic.SelectRsuGrantType();

            basic.SelectPlan(TestData.PlanName.OptionPlan);
            basic.EnterGrantDate(grantDate);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);

            details.SetMarketPriceAtGrant(grantPrice);
            details.EnterSharesGranted(grantShares);
            details.EnterReleaseDateAfterDeferral(releaseDateAfterDeferral); // param
            details.SetReleaseAtTermination(releaseAtTermination); // param

            basic.Next().Create();

            // activate
            GrantsList.Load()
                .FilterByParticipantId(equityHolder.EquityHolderCode)
                .FilterBySharesGranted(grantShares)
                .SelectFirst(GrantsList.Column.GrantType, "RSU");
            var grantPage = GrantsListActions.ActivateSelectedPendingAndConfirm().OpenFirst();
            var grantNumber = grantPage.GrantNumber;

            // vest shares
            ProcessRsEventsPage.Load()
                .SelectEventType(ProcessRsEventsPage.RsEventTypes.VestWithDeferral)
                .EnterGrantNumber(grantNumber)
                .SetVestDateRanges("01/01/2001", "01/01/2030")
                .ViewRecords()
                .Grid.SelectAll();
            ProcessEventsActions.ProcessSelectedAndConfirm();

            // terminate participant
            ppt.Load().Terminate(termDate, TermReason.Voluntary);

            // release event
            ProcessRsEventsPage.Load()
                .SelectEventType(ProcessRsEventsPage.RsEventTypes.DeferredRelease)
                .EnterGrantNumber(grantNumber)
                .ViewRecords()
                .Grid.SelectAll();
            ProcessEventsActions.ProcessSelectedAndConfirm();

            // open transaction
            EquityTransactionsList.Load()
                .FilterByGrantNumber(grantNumber)
                .Grid.ClickRowWhere(EquityTransactionsList.Column.EventType, "Deferred Release");
            var page = new TransactionDetails(Driver).Load();

            // assert
            var expectedEventDate = releaseAtTermination ? DiabloHelper.Date(termDate) : releaseDateAfterDeferral;
            Assert.That(page.EventDate, Is.EqualTo(expectedEventDate));
        }

        /// <summary>
        /// Restricted Stock Deferrals Release Term Selection On Termination
        /// 
        /// Select On Termination	
        /// Create RSU with Deferral and vested shares
        /// Terminate Employee
        /// Create Release Event for Stock Deferral 
        /// 
        /// Verify Release date is on Termination Date
        /// </summary>
        [Test]
        [Priority(1)]
        public void ReleaseTermSelectionOnTermination_TC20111()
        {
            var grantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1));
            TestMethod(grantDate, "", true);
        }

        /// <summary>
        /// Restricted Stock Deferrals Release Term Selection On Date 12/01/2016
        /// 
        /// Select On Termination	
        /// Create RSU with Deferral and vested shares
        /// Terminate Employee
        /// Create Release Event for Stock Deferral 
        /// 
        /// Verify Release date is on 12/01/2016
        /// </summary>
        [Test]
        [Priority(1)]
        public void ReleaseTermSelectionOnDate_TC20112()
        {
            var grantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1));
            TestMethod("8/30/2016", "12/01/2016", false);
        }

        /// <summary>
        /// Restricted Stock Deferrals Release Term Selection In 2 years
        /// 
        /// Select On Termination	
        /// Create RSU with Deferral and vested shares grant date 11/01/2014	
        /// Terminate Employee
        /// Create Release Event for Stock Deferral 
        /// 
        /// Verify Release date is on 11/01/2016
        /// </summary>
        [Test]
        [Priority(1)]
        public void ReleaseTermSelectionIn2Years_TC20113()
        {
            TestMethod("11/01/2014", "11/01/2016", false);
        }
    }
}
