using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Crsu : BaseDiabloTest
    {
        GrantManager creator;

        [TearDown]
        public void TearDown()
        {
            creator?.Delete();
        }

        /// <summary>
        /// CRSU: Tax Payment Method: Payroll Withholding: Transacted
        /// 
        /// 1. CRSU: Tax Payment Method: Payroll Withholding: Transacted
        /// 2. FMV=GP 
        /// </summary>
        [Test] // Bug 30521:UX - grant list on Process RS Events page never loads
        [Priority(1)]
        [Category("Duplicate")]
        public void CrsuPayoutRelease_TC17926()
        {
            creator = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Lorgana,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1)),
                SharesGranted = StaticRandom.GetString(101, 1001),
                VestingTemplate = TestData.VestingTemplateName.Cliff
            };

            var grantNumber = creator.CreateCrsu().ActivateAndOpen().GrantNumber;
            var rsEvent = ProcessRsEventsPage.Load()
                .Process(grantNumber, RsEventTypes.CrsuPayoutWithRelease)
                .OpenTransaction(grantNumber);
            Assert.AreEqual(creator.SharesGranted, rsEvent.VestedReleased);
        }
    }
}
