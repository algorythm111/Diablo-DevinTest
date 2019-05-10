using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class AutomaticIsoSplit : BaseDiabloTempCompanyTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplate;
        private EquityHolder equityHolder;

        [SetUp]
        public void SetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddYears(1), 366 * 6, 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneMonth("One Month");
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void AutomaticIsoSplit_TC21851(bool allowAutoIsoSplit)
        {
            var sharesGranted = 10000;
            var grantPrice = 50;
            var expectedSplitIsoShares = 100000 / grantPrice;
            var expectedSplitNqsoShares = sharesGranted - expectedSplitIsoShares;

            var companyEntity = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            companyEntity.AUTO422ADJ = allowAutoIsoSplit ? "Y" : "N";
            Db.Database.SaveChanges();

            var newGrantDetails = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var newIsoGrantDetails = newGrantDetails.SelectIsoGrantType();
            newGrantDetails.SelectPlan(plan.PlanName);
            newGrantDetails.SelectVestingTemplate(vestingTemplate.ScheduleName);
            newGrantDetails.EnterGrantDate(DateTime.Now);
            newIsoGrantDetails.EnterSharesGranted(sharesGranted);
            newIsoGrantDetails.EnterGrantPrice(grantPrice);
            var newGrantConfirmation = newGrantDetails.Next();
            Assert.That(newGrantConfirmation.ValidateButtonEnabled, Is.True);
            Assert.That(newGrantConfirmation.Grantees.Single().ErrorMessage, Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            newGrantConfirmation.Validate();
            newGrantConfirmation.Create();

            GrantsList.Load().FilterReset().FilterByParticipantId(equityHolder.EquityHolderCode);
            var rows = GrantsList.Grid.GetData().AsEnumerable();

            if (allowAutoIsoSplit)
            {
                Assert.That(rows.Count, Is.EqualTo(2));
                var isoRow = rows.Single(r => r.EnumField<AwardType>(GrantsList.Column.GrantType) == AwardType.ISO);
                var nqsoRow = rows.Single(r => r.EnumField<AwardType>(GrantsList.Column.GrantType) == AwardType.NQSO);
                Assert.That(isoRow.IntegerField(GrantsList.Column.SharesGranted), Is.EqualTo(expectedSplitIsoShares));
                Assert.That(nqsoRow.IntegerField(GrantsList.Column.SharesGranted), Is.EqualTo(expectedSplitNqsoShares));
                Assert.That(nqsoRow.StringField(GrantsList.Column.GrantNumber), Is.EqualTo(isoRow.StringField(GrantsList.Column.GrantNumber) + "N"));
            }
            else
            {
                Assert.That(rows.Count, Is.EqualTo(1));
                Assert.That(rows.Single().EnumField<AwardType>(GrantsList.Column.GrantType), Is.EqualTo(AwardType.ISO));
                Assert.That(rows.Single().IntegerField(GrantsList.Column.SharesGranted), Is.EqualTo(sharesGranted));
            }
        }
    }
}
