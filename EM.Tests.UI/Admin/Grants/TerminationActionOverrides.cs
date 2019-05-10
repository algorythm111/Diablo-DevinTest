using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class TerminationActionOverrides : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        public void InheritanceFromPlan_TC15806(AwardType awardType)
        {
            TerminationType[] terminationTypes = {
                TerminationType.ForCause,
                TerminationType.Voluntary,
                TerminationType.Involuntary,
                TerminationType.Death,
                TerminationType.Disability,
                TerminationType.Retirement
            };

            // Create a plan.
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var terminationConfigurations = plan.TerminationConfigurations.Single(t => t.AwardType == awardType.StripPerformanceAwardType()).TerminationConfigurations;
            foreach (TerminationType terminationType in terminationTypes)
            {
                var terminationAction = terminationConfigurations.Single(c => c.TerminationType == terminationType);
                terminationAction.TerminationAction = TerminationAction.Forfeit;
                terminationAction.TerminationExercisePeriod = TerminationExercisePeriod.Days;
                terminationAction.TerminationExercisePeriodUnits = 10 + (int)terminationType;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            // Open the grant profile page
            var grantProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();

            // Change each override, refresh, and check if it's saved
            foreach (TerminationType terminationType in terminationTypes)
            {
                var planTerminationAction = terminationConfigurations.Single(c => c.TerminationType == terminationType);
                var action = TerminationAction.ContinueVest;

                if (awardType.IsOptionGrant())
                {
                    var terminationActionFromPlan = grantProfilePage.TerminationAction(terminationType.ToTermReason());
                    var terminationExercisePeriodFromPlan = grantProfilePage.TerminationExercisePeriod(terminationType.ToTermReason());
                    var terminationPeriodUnitsFromPlan = grantProfilePage.TerminationPeriodUnits(terminationType.ToTermReason());
                    Assert.That(terminationActionFromPlan, Is.EqualTo(planTerminationAction.TerminationAction));
                    Assert.That(terminationExercisePeriodFromPlan, Is.EqualTo(planTerminationAction.TerminationExercisePeriod));
                    Assert.That(terminationPeriodUnitsFromPlan, Is.EqualTo(planTerminationAction.TerminationExercisePeriodUnits));

                    var period = TerminationExercisePeriod.Months;
                    var units = 30 + (int)terminationType;
                    grantProfilePage.SelectTerminationAction(terminationType.ToTermReason(), action, period, units);
                    grantProfilePage.SaveAndRefresh();
                    var terminationAction = grantProfilePage.TerminationAction(terminationType.ToTermReason());
                    var terminationExercisePeriod = grantProfilePage.TerminationExercisePeriod(terminationType.ToTermReason());
                    var terminationPeriodUnits = grantProfilePage.TerminationPeriodUnits(terminationType.ToTermReason());
                    Assert.That(terminationAction, Is.EqualTo(action));
                    Assert.That(terminationExercisePeriod, Is.EqualTo(period));
                    Assert.That(terminationPeriodUnits, Is.EqualTo(units));
                }
                else
                {
                    var terminationActionFromPlan = grantProfilePage.TerminationAction(terminationType.ToTermReason());
                    Assert.That(terminationActionFromPlan, Is.EqualTo(planTerminationAction.TerminationAction));

                    grantProfilePage.SelectTerminationAction(terminationType.ToTermReason(), action);
                    grantProfilePage.SaveAndRefresh();
                    var terminationAction = grantProfilePage.TerminationAction(terminationType.ToTermReason());
                    Assert.That(terminationAction, Is.EqualTo(action));
                }
            }
        }

        [Test]
        [Priority(1)]
        public void InheritanceOfProrateWithContinueToVestFromPlan_TC31854()
        {
            var awardType = AwardType.PSUM;
            var terminationType = TerminationType.Voluntary;
            var terminationAction = TerminationAction.ProrateWithContinueVest;

            // Create a plan.
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the Termination tab in plan settings and set termination action
            var planDetailsPage = PlansList.Load().OpenPlan(plan.PlanName);
            var planTerminationPage = PlanDetailsTabBar.OpenTermination();
            planTerminationPage.Psu().Set(terminationType.ToTermReason(), terminationAction);
            Driver.DismissModalMessage();
            PlanDetailsActions.SaveAndExit();

            // Create an equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            // Open the grant profile page check that the temunation action is correct
            var grantProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var terminationActionFromPlan = grantProfilePage.TerminationAction(terminationType.ToTermReason());
            Assert.That(terminationActionFromPlan, Is.EqualTo(TerminationAction.ProrateWithContinueVest));
        }
    }
}
