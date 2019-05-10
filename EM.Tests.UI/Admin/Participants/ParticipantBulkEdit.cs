using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Participants.ParticipantsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ParticipantBulkEdit : BaseDiabloTest
    {
        const int NUMBER_OF_EQUITY_HOLDERS = 3;

        List<ParticipantDetailsProfile> profiles = new List<ParticipantDetailsProfile>();
        List<ParticipantDetailsEmpl> employments = new List<ParticipantDetailsEmpl>();
        List<string> participantCodes = new List<string>();

        string code;
        IReadOnlyList<EquityHolder> EquityHolders;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            string name = StaticRandom.GetString();

            var equityHolders = new List<EquityHolder>(NUMBER_OF_EQUITY_HOLDERS);
            for (int i = 0; i < NUMBER_OF_EQUITY_HOLDERS; i++)
            {
                var equityHolder = GetEquityHolder(name);
                equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

                var receivedEquityHolder = ApiClient.GetEquityHolder(equityHolder.Id);
                equityHolders.Add(receivedEquityHolder);
            }
            EquityHolders = equityHolders.AsReadOnly();
        }

        private EquityHolder GetEquityHolder(string firstName)
        {
            var holder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder.FirstName = firstName;
            holder.EquityHolderCode = holder.FirstName + holder.LastName;
            return holder;
        }

        [SetUp]
        public void SetUp()
        {
            code = EquityHolders.First().FirstName;

            foreach (var eq in EquityHolders)
            {
                profiles.Add(new ParticipantDetailsProfile(Driver, eq.Id, SecuredPage));
                employments.Add(new ParticipantDetailsEmpl(Driver, eq.Id.ToString(), SecuredPage));
                participantCodes.Add(eq.EquityHolderCode);
            }
        }

        [Test]
        [Priority(1)]
        public void ParticipantBulkEdit_TC15759()
        {
            var saveAsOfDate = new DateTime(2018, 2, 1);
            var compensationSource = TestData.Country.UnitedStates;
            var annualSalary = 150000;

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(Column.ParticipantId, code);
            ParticipantsList.Grid.SelectAllWhere(Column.ParticipantId, code);
            var modal = ParticipantsListActions.BulkEdit();
            modal.EnterSaveAsOf(saveAsOfDate);
            modal.SelectCompensationSource(compensationSource);
            modal.EnterAnnualSalary(annualSalary);
            // TODO: Experience group (select default) 
            modal.Save();

            foreach (var profile in profiles)
            {
                var page = profile.Load();
                Assert.That(page.CompensationSource, Is.EqualTo(compensationSource));
                Assert.That(page.CompensationSourceAsOfAsDateTime, Is.EqualTo(saveAsOfDate));
                Assume.That(page.AnnualSalaryAsDecimal, Is.EqualTo(annualSalary), "Bug 33796:UX - Participant Annual Salary filed shows incorrect value");
                Assert.That(page.AnnualSalaryAsOfAsDateTIme, Is.EqualTo(saveAsOfDate));
            }
        }

        [Test]
        [Priority(1)]
        public void ParticipantBulkEdit_TC18923()
        {
            var saveAsOfDate = new DateTime(2018, 1, 5);

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(Column.ParticipantId, code);
            ParticipantsList.Grid.SelectAllWhere(Column.ParticipantId, code);

            var modal = ParticipantsListActions.BulkEdit();
            modal.EnterSaveAsOf(saveAsOfDate);
            modal.NamedExecutive.Select();
            modal.Section16Insider.Select();
            modal.Director.Select();
            modal.Save();

            foreach (var page in employments)
            {
                page.Load();
                Assert.True(page.NamedExecutive.Selected, "NamedExecutive.Selected");
                Assert.True(page.Section16Insider.Selected, "Section16Insider.Selected");
                Assert.True(page.Director.Selected, "Director.Selected");

                Assert.That(page.NamedExecutiveAsOfAsDateTime, Is.EqualTo(saveAsOfDate));
                Assert.That(page.Section16InsiderAsOfAsDateTime, Is.EqualTo(saveAsOfDate));
                Assert.That(page.DirectorAsOfAsDateTime, Is.EqualTo(saveAsOfDate));
            }
        }
    }
}