using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class BannerCorporation : BaseDiabloTest
    {
        public BannerCorporation() : base(LoginRole.StockOptionAdmin, true, "Banner Corporation", 153814)
        {
        }

        [Test]
        [Priority(1)]
        public void CreatingDeu_TC34392()
        {
            var dividendName = GetNextName();

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendName);
            NewDividend.EnterRecordDate(new DateTime(2018, 7, 10));
            NewDividend.EnterPaymentIssueDate(new DateTime(2018, 7, 19));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuCashPaymentMethod();
            NewDividend.SelectDeuGrantType(AwardType.PSU);
            NewDividend.EnterCashPaymentAmountPerUnit(0.35m);
            NewDividend.SelectDeuPlan("Banner Corporation; 2014 Omnibus Incentive Plan");
            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.Positive);
            dividendPreviewPage.ProcessAll();

            // Find the created DEU on the Summary page
            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));

            // Delete the DEU
            DividendsAndDeusSummary.Grid.SelectAllWhere(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            DividendsAndDeusSummaryActions.DeleteSelectedAndConfirm();
        }
    }
}
