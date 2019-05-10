using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions.RestrictedTransactions
{
    public class RetirementEligibility : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(2)]
        public void ProcessRetirementEligibilityDate_TC17989()
        {
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var retirementEligibilityDate = DateTime.Today.AddMonths(-4);
            AwardType awardType = AwardType.RSU;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, null, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.RetirementEligibilityDate = retirementEligibilityDate;
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Days, 1);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Reload().CompleteEvent(RsEventTypes.RetirementEligibility, award.AwardNumber);

            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(transactionPage.EventType, Is.EqualTo(TransactionType.RSUREDate.GetDescription()));
        }

        [Test]
        [Priority(2)]
        public void VestWithDeferralAfterRetirementEligibility_TC17987()
        {
            var awardDate = DateTime.Today.AddYears(-2);
            var retirementEligibilityDate = DateTime.Today.AddMonths(-18);
            AwardType awardType = AwardType.RSU;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, null, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ((RSU)award).ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-6);
            award.RetirementEligibilityDate = retirementEligibilityDate;
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 60);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Reload().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.RetirementEligibilityWithDeferral);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            Assume.That(!ProcessRsEventsPage.NoRecordsDisplayed, "Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility");
            ProcessRsEventsPage.ProcessAllRecords();

            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(transactionPage.EventType, Is.EqualTo(TransactionType.RSUREVestWDef.GetDescription()));
        }
    }
}
