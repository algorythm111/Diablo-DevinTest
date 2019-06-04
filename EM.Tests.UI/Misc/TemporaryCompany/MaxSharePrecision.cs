using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using EM.Tests.Core;
using EM.Tests.UI.Flows;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class MaxSharePrecision : BaseDiabloTempCompanyTest
    {
        [Test]
        public void ChangingMaxSharePrecision()
        {
            var sharesGranted = StaticRandom.GetDecimal(50, 100);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == FixtureEntityBin.Plan.Id);
            planEntity.SHAREPRECISION = 0;
            Db.Database.SaveChanges();

            LoginPage.Load();

            var roundingSettingsPage = new PlanDetailsRounding(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
            roundingSettingsPage.SetSharePrecision(5);
            PlanDetailsActions.Save();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = FixtureEntityBin.Plan.PlanName,
                EquityHolderCode = FixtureEntityBin.EquityHolder.EquityHolderCode,
                VestingTemplate = FixtureEntityBin.VestingTemplateOneMonth.ScheduleName,
                SharesGranted = sharesGranted.ToString(CultureInfo.InvariantCulture)
            };
            grantManager.CreateRsa();

            var awardDetails = grantManager.Open();
            Assert.That(awardDetails.SharesGrantedAsDecimal, Is.EqualTo(Math.Round(sharesGranted, 5, MidpointRounding.AwayFromZero)));

            var grantsList = grantManager.FilterGrant();
            Assert.That(grantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesGranted).Single(), Is.EqualTo(Math.Round(sharesGranted, 5, MidpointRounding.AwayFromZero)));

            NewPlanGeneral.Load();
            NewPlanGeneral.EnterPlanName(GetNextName());
            NewPlanGeneral.SelectSecurity(FixtureEntityBin.Security.SecurityName);
            NewPlanGeneral.EnterEffectiveOn(DateTime.Today.AddYears(-1));
            NewPlanGeneral.EnterExpiresInYears("10");
            NewPlanGeneral.EnterPlanNumber("101");
            //NewPlanGeneral.AddReserveShares(DateTime.Today.AddYears(-1), reserveShares, GetNextName());
            roundingSettingsPage = PlanDetailsTabBar.OpenRounding();
            roundingSettingsPage.SetSharePrecision(8);
            PlanDetailsTabBar.OpenGeneral().Actions.SaveOnCreate();

            awardDetails = grantManager.Open();
            Assert.That(awardDetails.SharesGrantedAsDecimal, Is.EqualTo(Math.Round(sharesGranted, 8, MidpointRounding.AwayFromZero)));

            grantsList = grantManager.FilterGrant();
            Assert.That(grantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesGranted).Single(), Is.EqualTo(Math.Round(sharesGranted, 8, MidpointRounding.AwayFromZero)));
        }
    }
}
