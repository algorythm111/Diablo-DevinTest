using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class BlackoutInsiders : BaseDiabloTempCompanyTest
    {
        private ParticipantDetailsEmpl participantDetailsEmpl;
        private EquityHolder equityHolder;
        private Security security;

        /// <summary>
        /// Create Equityholder and Security with blackout
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            participantDetailsEmpl = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);

            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var blackout = SecurityFactory.CreateBlackoutPeriod(security.SecurityName);
            blackout.BlackoutAssignment = new BlackoutAssignment { Insiders = true };
            ApiClient.CreateBlackout(security.Id, blackout);
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentUpdateAsBlackoutInsider_TC15728()
        {
            participantDetailsEmpl.Load();

            if (!participantDetailsEmpl.BlackoutInsider.Selected)
            {
                participantDetailsEmpl.BlackoutInsider.Select();
                participantDetailsEmpl.EnterBlackoutInsiderAsOfDate(equityHolder.AsOfDate);
                ParticipantDetailsActions.SaveAndExit();
                participantDetailsEmpl.Load();
                Assert.That(participantDetailsEmpl.BlackoutInsider.Selected);
            }

            var report = ReportsManager.RunStandard(ReportsEnum.EquityholdersInBlackoutPeriod);
            Assert.That(report.Contains(equityHolder.EquityHolderCode),
                "'Equityholders In Blackout Period' report contains " + equityHolder.EquityHolderCode);
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentRemoveAsBlackoutInsider_TC15733()
        {
            participantDetailsEmpl.Load();

            if (participantDetailsEmpl.BlackoutInsider.Selected)
            {
                participantDetailsEmpl.BlackoutInsider.Deselect();
                ParticipantDetailsActions.SaveAndExit();
                participantDetailsEmpl.Load();
                Assert.False(participantDetailsEmpl.BlackoutInsider.Selected);
            }

            var report = ReportsManager.RunStandard(ReportsEnum.EquityholdersInBlackoutPeriod);
            // Look on the specific section of the report
            Assert.That(report.Contains(equityHolder.EquityHolderCode), Is.False,
                "'Equityholders In Blackout Period' report contains " + equityHolder.EquityHolderCode);
        }
    }
}