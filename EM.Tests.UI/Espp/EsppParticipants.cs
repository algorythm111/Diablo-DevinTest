using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppParticipants : BaseDiabloTest
    {
        public EsppParticipants()
            : base(LoginRole.ESPPPlanAdmin, true) { }

        [Test]
        [Priority(1)]
        public void EsppParticipantsDetailPage_TC29077()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            ParticipantDetailsTabBar.OpenContact();
            ParticipantDetailsTabBar.OpenEmployment();
            ParticipantDetailsTabBar.OpenTax();
            ParticipantDetailsTabBar.OpenProfile();
            ParticipantDetailsTabBar.OpenCompensation();
        }

        [Test]
        [Priority(1)]
        public void EsppParticipantCreate()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);

            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(equityHolder.FirstName);
            NewParticipantProfile.EnterLastName(equityHolder.LastName);
            NewParticipantProfile.EnterParticipantId(equityHolder.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(equityHolder.EquityHolderCompanyInfo.HireDate.Value);
            var profile = ParticipantDetailsActions.Save<ParticipantDetailsProfile>();
            var id = profile.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeleteEquityHolder(id));

            Assert.That(profile.FirstName, Is.EqualTo(equityHolder.FirstName));
            Assert.That(profile.LastName, Is.EqualTo(equityHolder.LastName));
            Assert.That(profile.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(1)]
        public void EsppParticipantDelete()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = ApiClient.CreateEquityHolder(equityHolder).CheckSuccess().CreatedEquityHolderId;

            var filter = new Dictionary<string, string[]>()
            {
                {ParticipantsList.Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
            };

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(filter);
            var selected = ParticipantsList.Grid.SelectAllWhere(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(selected, Is.EqualTo(1));
            ParticipantsList.Actions.DeleteSelectedAndConfirm();

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(filter);
            Assert.That(ParticipantsList.Grid, Has.Count.Zero);
        }
    }
}
