using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Reports.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class ParticipantEmployment : BaseDiabloTest
    {
        private EquityHolder equityHolder;
        private ParticipantDetailsEmpl participantEmployment;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            participantEmployment = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentUpdateAsDirector_TC15726()
        {
            participantEmployment.Reload();
            participantEmployment.Director.Select();
            participantEmployment.EnterDirectorAsOfDate(equityHolder.AsOfDate);
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.True(participantEmployment.IsDirector);

            // verify on Name & Address Report.
            var nameAddressReport = ReportsManager.Load(ReportsEnum.NameAndAddress);
            nameAddressReport.SelectReportType(ReportResponseFormat.Html);
            nameAddressReport.SelectParticipantEmploymentInfo("Director");
            var report = ReportLaunchActions.RunStandard();
            Assert.True(report.Contains(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentRemoveAsDirector_TC15731()
        {
            participantEmployment.Reload();
            participantEmployment.Director.Deselect();
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.False(participantEmployment.IsDirector);

            // verify on Name & Address Report
            var nameAddressReport = ReportsManager.Load(ReportsEnum.NameAndAddress);
            nameAddressReport.SelectReportType(ReportResponseFormat.Html);
            nameAddressReport.SelectParticipantEmploymentInfo("Director");
            var report = ReportLaunchActions.RunStandard();
            Assert.False(report.Contains(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentUpdateAsSection16insider_TC15729()
        {
            participantEmployment.Reload();
            participantEmployment.Section16Insider.Select();
            participantEmployment.EnterSection16InsiderAsOfDate(equityHolder.AsOfDate);
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.True(participantEmployment.IsSection16Insider);

            // verify on Name & Address Report.
            var nameAddressReport = ReportsManager.Load(ReportsEnum.NameAndAddress);
            nameAddressReport.SelectReportType(ReportResponseFormat.Html);
            nameAddressReport.SelectParticipantEmploymentInfo("Section 16 Insider");
            var report = ReportLaunchActions.RunStandard();
            Assert.True(report.Contains(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentRemoveAsSection16insider_TC15734()
        {
            participantEmployment.Reload();
            participantEmployment.Section16Insider.Deselect();
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.False(participantEmployment.IsSection16Insider);

            // verify on Name & Address Report.
            var nameAddressReport = ReportsManager.Load(ReportsEnum.NameAndAddress);
            nameAddressReport.SelectReportType(ReportResponseFormat.Html);
            nameAddressReport.SelectParticipantEmploymentInfo("Section 16 Insider");
            var report = ReportLaunchActions.RunStandard();
            Assert.False(report.Contains(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentUpdateAs10Shareholder_TC15730()
        {
            participantEmployment.Reload();
            participantEmployment.Over10PercentOwner.Select();
            participantEmployment.EnterOver10PercentOwnerAsOfDate(equityHolder.AsOfDate);
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.True(participantEmployment.IsOver10PercentOwner);

            // verify granting ISO requires grant price to be 10% higher than market
            var basic = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var details = basic.SelectIsoGrantType();
            basic.EnterGrantDate("2/2/2016");
            basic.SelectPlan(TestData.PlanName.OptionPlan);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            details.EnterSharesGranted("100");
            details.ClickLoadMarketPrice();
            var marketPrice = details.GrantPriceAsDecimal;
            Assert.That(marketPrice, Is.GreaterThan(0));
            var grantee = basic.Next().Grantees.First();
            Assert.That(grantee.GrantPriceAsDecimal, Is.EqualTo(marketPrice * 1.1m));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentRemoveAs10Shareholder_TC15735()
        {
            participantEmployment.Reload();
            participantEmployment.Over10PercentOwner.Deselect();
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();
            Assert.False(participantEmployment.IsOver10PercentOwner);

            // Issue Iso as of or after effective date with grant price equal to market price
            var basic = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var details = basic.SelectIsoGrantType();
            basic.EnterGrantDate("2/2/2016");
            basic.SelectPlan(TestData.PlanName.OptionPlan);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            details.EnterSharesGranted("100");
            details.ClickLoadMarketPrice();
            var marketPrice = details.GrantPriceAsDecimal;
            Assert.That(marketPrice, Is.GreaterThan(0));
            var grantee = basic.Next().Grantees.First();
            Assert.That(grantee.GrantPriceAsDecimal, Is.EqualTo(marketPrice));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentTaxEntityCode_22251()
        {
            var taxEntity = AccountingFactory.CreateTaxEntity(null, GetNextName());
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            participantEmployment.Reload();
            Assert.That(participantEmployment.TaxEntityCodes, Does.Contain(taxEntity.TaxEntityDescription));
            participantEmployment.SelectTaxEntityCode(taxEntity.TaxEntityDescription, equityHolder.AsOfDate);
            ParticipantDetailsActions.Save();

            participantEmployment.Reload();
            Assert.That(participantEmployment.TaxEntityCode, Is.EqualTo(taxEntity.TaxEntityDescription));
            Assert.That(participantEmployment.TaxEntityCodeAsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentExperienceGroup_18924()
        {
            var lookup = LookupFactory.CreateLookup(LookupCategory.ExperienceGroup, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            participantEmployment.Reload();
            Assert.That(participantEmployment.ExperienceGroups, Does.Contain(lookup.Value));
            participantEmployment.SelectExperienceGroup(lookup.Value, equityHolder.AsOfDate);
            ParticipantDetailsActions.Save();

            participantEmployment.Reload();
            Assert.That(participantEmployment.ExperienceGroup, Is.EqualTo(lookup.Value));
            Assert.That(participantEmployment.ExperienceGroupAsOf, Is.Not.Empty);
            Assert.That(participantEmployment.ExperienceGroupAsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));

            var modal = participantEmployment.OpenExperienceGroupHistory();
            Assert.Multiple(() =>
            {
                Assert.That(modal.Items.Count, Is.EqualTo(1));
                var item = modal.Items.Single();
                Assert.That(item.ItemValue, Is.EqualTo(lookup.Value));
                Assert.That(item.AsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
            });
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentBlackoutInsider_18925()
        {
            var asOfDate = DateTime.Today;

            participantEmployment.Reload();
            participantEmployment.BlackoutInsider.Select();
            participantEmployment.EnterBlackoutInsiderAsOfDate(asOfDate);
            ParticipantDetailsActions.Save();

            participantEmployment.Reload();
            var modal = participantEmployment.OpenBlackoutInsiderHistory();
            Assert.Multiple(() =>
            {
                Assert.That(modal.Items.Count, Is.EqualTo(2));
                var item = modal.Items.Last();
                Assert.That(item.ItemCheckbox.Selected);
                Assert.That(item.AsOfAsDateTime, Is.EqualTo(asOfDate));
            });
        }

        [Test]
        [Priority(2)]
        public void ParticipantEmploymentDepartmentSectionSubsidiary_TC23049()
        {
            var asOfDate = DateTime.Today;

            var departmentLookup = LookupFactory.CreateLookup(LookupCategory.Department, GetNextName(), GetNextName());
            var sectionLookup = LookupFactory.CreateLookup(LookupCategory.Section, GetNextName(), GetNextName());
            var subsidiaryLookup = LookupFactory.CreateLookup(LookupCategory.SubsidiaryCode, GetNextName(), GetNextName());

            departmentLookup.Id = TestTemporaryEntities.CreateLookup(departmentLookup);
            sectionLookup.Id = TestTemporaryEntities.CreateLookup(sectionLookup);
            subsidiaryLookup.Id = TestTemporaryEntities.CreateLookup(subsidiaryLookup);

            participantEmployment.Reload();
            participantEmployment.SelectDepartment(departmentLookup.Value, asOfDate);
            participantEmployment.SelectSection(sectionLookup.Value, asOfDate);
            participantEmployment.SelectSubsidiary(subsidiaryLookup.Value, asOfDate);
            ParticipantDetailsActions.Save();

            participantEmployment.Reload();
            Assert.That(participantEmployment.Department, Is.EqualTo(departmentLookup.Value));
            Assert.That(participantEmployment.DepartmentAsOfAsDateTime, Is.EqualTo(asOfDate));
            Assert.That(participantEmployment.Section, Is.EqualTo(sectionLookup.Value));
            Assert.That(participantEmployment.SectionAsOfAsDateTime, Is.EqualTo(asOfDate));
            Assert.That(participantEmployment.Subsidiary, Is.EqualTo(subsidiaryLookup.Value));
            Assert.That(participantEmployment.SubsidiaryAsOfAsDateTime, Is.EqualTo(asOfDate));
        }
    }
}
