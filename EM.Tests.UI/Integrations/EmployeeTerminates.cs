using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.TestBase;
using System;
using NUnit.Framework;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class EmployeeTerminates : BaseDiabloTest
    {
        EquityHolder equityHolder;
        ParticipantDetailsProfile ParticipantDetailsProfile;

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            ParticipantDetailsProfile = new ParticipantDetailsProfile(Driver, output, equityHolder.Id.ToString(), SecuredPage);
        }

        [Test]
        [Priority(1)]
        public void EmployeeTerminatesCancelsGrantsUnTerminatesGrantsActive_TC20481_TC20482()
        {
            var rsuCreator = GetGrant();
            var rsaCreator = GetGrant();

            rsuCreator.CreateRsu().ActivateAndOpen();
            rsaCreator.CreateRsa().ActivateAndOpen();

            ParticipantDetailsProfile.Load().Terminate();

            var rsu = rsuCreator.Open();
            Assert.That(rsu.GrantStatus, Is.EqualTo("Cancelled").IgnoreCase);
            Assert.True(rsu.VestedBalanceAsInt > 0, "Some Shares must be Vested :: rsu.VestedBalanceAsInt > 0");

            var rsa = rsaCreator.Open();
            Assert.That(rsa.GrantStatus, Is.EqualTo("Cancelled").IgnoreCase);
            Assert.True(rsa.VestedBalanceAsInt > 0, "Some Shares must be Vested :: rsa.VestedBalanceAsInt > 0");

            // Unterminate
            var historyModal = ParticipantDetailsProfile.Load().OpenStatusHistory();
            foreach (var record in historyModal.Items)
            {
                if (record.DeleteEnabled) record.Delete();
            }
            historyModal.Save();
            ParticipantDetailsActions.Save();
            Assert.That(rsuCreator.Open().GrantStatus, Is.EqualTo("Active").IgnoreCase);
            Assert.That(rsaCreator.Open().GrantStatus, Is.EqualTo("Active").IgnoreCase);
        }

        [Test]
        [Priority(1)]
        public void EmployeeTerminatedCancelsGrantsAtDate_TC20483()
        {
            var terminationDate = DateTime.Today.AddDays(-1);

            var grantCreatores = new[]
            {
                GetGrant().CreateRsu(),
                GetGrant().CreateRsa(),
                GetGrant().CreateIso(),
                GetGrant().CreateNqso(),
            };

            foreach (var grant in grantCreatores)
            {
                grant.ActivateAndOpen();
            }

            ParticipantDetailsProfile.Load().Terminate(terminationDate, TermReason.Voluntary);

            foreach (var grant in grantCreatores)
            {
                var profile = grant.Open();
                /*
                Assert.All(GrantDetailsTabBar.OpenCancellations().Items,
                    i => Assert.AreEqual(terminationDate, i.CancellationDateAsDateTime));
                    */
                Assert.That(GrantDetailsTabBar.OpenCancellations().Items.Select(i => i.CancellationDateAsDateTime), Is.All.EqualTo(terminationDate));
            }
        }

        private GrantManager GetGrant()
        {
            var creator = new GrantManager(Driver, output, SecuredPage)
            {
                SharesGranted = (4 * StaticRandom.GetInt(10, 100)).ToString(),
                EquityHolderCode = equityHolder.EquityHolderCode.ToString(),
                GrantDate = DiabloHelper.Date(DateTime.Today.AddYears(-2)),
                VestingTemplate = TestData.VestingTemplateName.FourYear25
            };
            return creator;
        }
    }
}
