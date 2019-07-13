using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class Grants : BaseDiabloTest
    {
        /// <summary>
        /// Testing ISO Default Where Plan is NOT Approved by Shareholders (Uncheck Approved by Shareholders in Option Plan)
        /// 
        /// Settings Plans Profile Approved by Shareholders	
        /// Grant ISO To Employee	
        /// 4 yr 25% Vest
        /// Receive Error Plan is not Approved  
        /// 
        /// Verify Error Message
        /// </summary>
        [Test]
        [Category(TestCategory.ActiveBug)]//      [ActiveBug("Bug 22606: UX - Can create ISO using plan not approved by shareholders (1 test)")]
        [Priority(1)]
        public void CreateGrantWherePlanNotApprovedByShareholders_TC19623()
        {
            // Rec: Plan (not Approved by Shareholders)
            //TODO CreateGrantWherePlanNotApprovedByShareholders_TC19623
            throw new NotImplementedException();
        }

        /// <summary>
        /// Reserve Shares Less than Shares Granted
        /// 
        /// Reserve shares set to 1000	
        /// Create NQ Granted shares 10000	
        /// save
        /// Error stating insufficient reserve Shares
        /// </summary>
        [Test]
        [Priority(1)]
        public void ReserveSharesLessThanSharesGranted_TC19635()
        {
            var plan = TestData.PlanName.OptionPlan;
            var reservedShares = PlansList.Load().OpenPlan(plan).CurrentReserveSharesInt;

            var newGrantPage = NewGrantParticipant.Load();
            var pid = newGrantPage.SelectEmployee();
            var basic = newGrantPage.Next();
            var details = basic.SelectNqsoGrantType();
            basic.SelectPlan(plan);
            basic.EnterGrantDate(DiabloHelper.Today());
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);

            details.EnterSharesGranted((reservedShares + 1).ToString());
            details.EnterGrantPrice("1");

            var page = basic.Next();

            Assert.False(page.CreateButtonEnabled, "Create button must be disabled");
            Assert.That(page.Grantees.Select(g => g.ErrorMessage), Does.Contain("Insufficient reserve shares"));
        }
    }
}
