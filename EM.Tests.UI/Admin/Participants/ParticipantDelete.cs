using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ParticipantDelete : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void ParticipantDelete_TC15764()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = ApiClient.CreateEquityHolder(equityHolder).CheckSuccess().CreatedEquityHolderId;

            ParticipantsList.Load();
            ParticipantsList.FilterById(equityHolder.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.Count, Is.EqualTo(1));
            ParticipantsList.Select(0);
            ParticipantsListActions.DeleteSelectedAndConfirm();

            ParticipantsList.Load().FilterReset().FilterById(equityHolder.EquityHolderCode);
            Assert.That(ParticipantsList.Count, Is.Zero);
        }

        [Test]
        [Priority(100)]
        public void ParticipantDeleteMultiple()
        {
            var number = 3;
            var name = GetNextName();

            var equityHolders = Enumerable.Range(0, number)
                .Select(i => EquityHolderFactory.CreateEquityHolder(CompanyId, $"{name}-{i}")).ToList();
            equityHolders.ForEach(x => x.Id = ApiClient.CreateEquityHolder(x).CheckSuccess().CreatedEquityHolderId);

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(ParticipantsList.Column.ParticipantId, name);
            var selected = ParticipantsList.Grid.SelectAllWhere(ParticipantsList.Column.ParticipantId, name);
            Assert.That(selected, Is.EqualTo(number));
            ParticipantsListActions.DeleteSelectedAndConfirm();

            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset(ParticipantsList.Column.ParticipantId, name);
            Assert.That(ParticipantsList.Grid.Count, Is.Zero);
        }
    }
}