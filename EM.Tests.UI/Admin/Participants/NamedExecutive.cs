using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class NamedExecutive : BaseDiabloTest
    {
        private FiscalPeriod fiscalPeriod;
        private EquityHolder equityHolder;
        private ISO award;
        private ParticipantDetailsEmpl page;

        /// <summary>
        /// Create
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            page = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);

            // create fiscal period
            fiscalPeriod = new FiscalPeriod
            {
                StartDate = new DateTime(2017, 1, 1),
                EndDate = new DateTime(2017, 12, 31),
                FiscalPeriodCode = "NamedEx",
                FiscalPeriodFrequency = FiscalPeriodFrequency.Yearly,
                CompanyId = CompanyId
            };

            fiscalPeriod.Id = FixtureTemporaryEntities.CreateFiscalPeriod(fiscalPeriod);

            award = AwardFactory.CreateISO(equityHolder.Id, awardDate: new DateTime(2017, 1, 2));
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission);
        }

        [Test]
        [Priority(2)]
        public void UpdateParticipantProxyReports_TC15727()
        {
            var participantName = equityHolder.LastName + ", " + equityHolder.FirstName;

            page.Load().SelectNamedExecutive().EnterNamedExecutiveAsOfDate(equityHolder.AsOfDate);
            ParticipantDetailsActions.SaveAndExit();
            Assert.True(page.Load().IsNamedExecutive, "IsNamedExecutive");

            // participant appears on the Proxy Table reports
            var report = ReportsManager.RunStandard(ReportsEnum.ExecutiveCompensationDetailTable);
            Assume.That(report.Contains(participantName), "Bug 30520:UX - Executive Compensation Detail Table does not show Named Executive participants");
            report.Dispose();

            report = ReportsManager.RunStandard(ReportsEnum.ExecutiveSummaryCompensationTable);
            Assert.That(report.Contains(participantName), "ExecutiveSummaryCompensationTable Contains: " + participantName);
            report.Dispose();
        }

        [Test]
        [Priority(2)]
        public void UpdateParticipantRemoveAsExecutive_TC15732()
        {
            var participantCode = equityHolder.EquityHolderCode;
            var participantName = equityHolder.LastName + ", " + equityHolder.FirstName;

            page.Load().DeselectNamedExecutive();
            ParticipantDetailsActions.SaveAndExit();
            page.Load();
            Assert.False(page.IsNamedExecutive, "IsNamedExecutive");

            // participant does not appear on the Proxy Table reports
            var report = ReportsManager.RunStandard(ReportsEnum.ExecutiveCompensationDetailTable);
            Assert.False(report.Contains(participantCode), "ExecutiveCompensationDetailTable report contains: " + participantCode);
            Assert.False(report.Contains(participantCode), "ExecutiveCompensationDetailTable report contains: " + participantName);
            report.Dispose();

            report = ReportsManager.RunStandard(ReportsEnum.ExecutiveSummaryCompensationTable);
            Assert.False(report.Contains(participantCode), "ExecutiveSummaryCompensationTable report contains: " + participantCode);
            Assert.False(report.Contains(participantCode), "ExecutiveSummaryCompensationTable report contains: " + participantName);
            report.Dispose();
        }
    }
}