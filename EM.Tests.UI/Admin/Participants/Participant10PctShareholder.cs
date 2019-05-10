using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class Participant10PctShareholder : BaseDiabloTest
    {
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.EquityHolderCompanyInfo.OwnershipPercent = 50;
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(2)]
        public void CreateIsoCheckPrice_TC18917()
        {
            var plan = TestData.PlanName.OptionPlan;
            var date = "2/1/2016";
            var vestTemplate = TestData.VestingTemplateName.FourYear25;
            var shares = StaticRandom.GetInt(50, 500);

            var info = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            info.SelectIsoGrantType();
            info.SelectPlan(plan);
            info.EnterGrantDate(date);
            info.SelectVestingTemplate(vestTemplate);
            info.EnterSharesGranted(shares);

            var price1 = info.LoadMarketPrice();
            Assert.That(info.GrantPrice, Is.Not.EqualTo("0"));
            Assert.That(info.GrantPrice, Is.Not.Empty);
            var confirm = info.Next();
            var price2 = confirm.Grantees.Single().GrantPriceAsDecimal;
            Assert.That(price2, Is.EqualTo(price1 * 1.1m));

            var list = confirm.Create();
            list.FilterByParticipantId(equityHolder.EquityHolderCode).FilterBySharesGranted(shares.ToString());
            var grant = list.OpenByType(AwardType.ISO.GetDescription());
            Assert.That(grant.GrantPriceAsDecimal, Is.EqualTo(price2));
        }
    }
}
