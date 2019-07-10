using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrantMultipleEmployees : BaseDiabloTest
    {
        const int EQUITY_HOLDERS_NUM = 3;

        string[] equityHolderCodes;
        string equityHolderBaseName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolderBaseName = StaticRandom.GetString();

            equityHolderCodes = Enumerable.Range(0, EQUITY_HOLDERS_NUM).Select(i =>
            {
                var holder = EquityHolderFactory.CreateEquityHolder(CompanyId);
                holder.LastName = equityHolderBaseName + "_" + i;
                holder.EquityHolderCode = holder.FirstName + holder.LastName;
                FixtureTemporaryEntities.CreateEquityHolder(holder);
                return holder.EquityHolderCode;
            }).ToArray();
        }

        [Priority(2)]
        [TestCase(16441, AwardType.NQSO)]
        [TestCase(19631, AwardType.ISO)]
        [TestCase(19632, AwardType.RSA)]
        public void CreateGrantForGroup(int TC, AwardType awardType)
        {
            var page = NewGrantParticipant.Load();
            page.Grid.FilterBy(NewGrantParticipant.Column.ParticipantId, equityHolderBaseName);
            var selected = page.Grid.SelectAllWhere(NewGrantParticipant.Column.ParticipantId, equityHolderBaseName);
            Assert.That(selected, Is.EqualTo(equityHolderCodes.Length));
            var basic = page.Next();
            basic.SelectGrantType(awardType);
            basic.SelectPlan(TestData.PlanName.OptionPlan);
            basic.EnterGrantDate(DateTime.Today);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.FourYear25);
            basic.EnterSharesGranted(1);

            if (awardType.IsOptionGrant())
                basic.EnterGrantPrice(101);
            else
                basic.EnterMarketPrice(1);

            var confirm = basic.Next();
            Assert.That(confirm.Grantees.Count, Is.EqualTo(equityHolderCodes.Length));

            var list = confirm.Create();
            foreach (var code in equityHolderCodes)
            {
                list.Grid.FilterReset(new Dictionary<string, string[]>() {
                    { GrantsList.Column.ParticipantId, new[] { code } },
                    { GrantsList.Column.GrantType, new[] { awardType.GetDescription() } }
                });
                Assert.That(list.Grid.Count, Is.EqualTo(1));
            }
        }

        [Priority(100)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.RSA)]
        public void CreateGrantForGroupEnsurePrice(AwardType awardType)
        {
            var page = NewGrantParticipant.Load();
            page.Grid.FilterReset(NewGrantParticipant.Column.ParticipantId, equityHolderBaseName);
            var selected = page.Grid.SelectAllWhere(NewGrantParticipant.Column.ParticipantId, equityHolderBaseName);
            Assert.That(selected, Is.EqualTo(equityHolderCodes.Length));
            var basic = page.Next();
            basic.SelectGrantType(awardType);
            basic.SelectPlan(TestData.PlanName.OptionPlan);
            basic.EnterGrantDate(DateTime.Today);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.FourYear25);
            basic.EnterSharesGranted(1);

            if (awardType.IsOptionGrant())
                basic.EnterGrantPrice(1);
            else
                basic.EnterMarketPrice(1);

            var confirm = basic.Next();
            Assert.That(confirm.Grantees.Count, Is.EqualTo(equityHolderCodes.Length));

            var actualPrices = awardType.IsOptionGrant() ?
                    confirm.Grantees.Select(x => x.GrantPrice) :
                    confirm.Grantees.Select(x => x.MarketPrice);

            Assume.That(actualPrices.Distinct(), Has.Exactly(1).Items,
                "Bug 32223:UX - Grant Price is incorrect when creating grants for a group of participants");
        }

        [Priority(3)]
        [TestCase(15939, AwardType.RSA)]
        public void DefaultForMoreThanOneGrantee(int TC, AwardType type)
        {
            var grantees = NewGrantParticipant.Load();
            grantees.Grid.FilterBy(GrantsList.Column.ParticipantId, "utomatio");
            grantees.Grid.SelectAllWhere(GrantsList.Column.ParticipantId, "utomatio");
            var basic = grantees.Next();
            basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(DiabloHelper.Today());
            basic.SelectRsaGrantType()
                .EnterSharesGranted("187")
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff)
                .SetMarketPriceAtGrant("10");
            var confirmPage = basic.Next();

            Assert.That(confirmPage.Grantees.Count, Is.GreaterThan(1));
            Assert.That(confirmPage.CreateButtonEnabled);
        }
    }
}
