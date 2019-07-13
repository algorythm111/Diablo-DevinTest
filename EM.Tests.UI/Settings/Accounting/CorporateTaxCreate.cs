using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.CorporateTaxEntities;

namespace EM.Tests.UI.Settings.Accounting
{
    public class CorporateTaxCreate : BaseDiabloTest
    {
        string code;
        string desc;

        [SetUp]
        public void SetUp()
        {
            code = StaticRandom.GetString().Substring(0, 10);
            desc = StaticRandom.GetString();
        }

        [TearDown]
        public void TearDown()
        {
            CorporateTaxEntities.Load().Grid.FilterClear();
            CorporateTaxEntities.FilterByCode(code);

            if (CorporateTaxEntities.Grid.Count > 0)
            {
                CorporateTaxEntities.SelectByCode(code);
                CorporateTaxEntities.DeleteSelectedAndConfirm();
            }
        }

        [Test]
        [Priority(4)]
        [Category(TestCategory.Bvt)]
        public void CreateNewCorporateTaxEntity_TC18045()
        {
            var grid = CorporateTaxEntities.Load().AddNew(code, desc, true).Grid;
            grid.FilterBy(Column.TaxEntityCode, code);
            var row = grid.GetRow(0);
            Assert.AreEqual(code, row[Column.TaxEntityCode]);
            Assert.AreEqual(desc, row[Column.TaxEntityDescription]);
        }

        [Test]
        [Priority(4)]
        public void CreateNewCorporateTaxEntityRate_TC18046()
        {
            CorporateTaxEntities.Load().AddNew(code, desc);
            CorporateTaxEntities.Grid.FilterBy(Column.TaxEntityCode, code);

            using (var modal = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                Assert.AreEqual(0, modal.Grid.Count);
                modal.AddNew(DateTime.Today, 10, true, true);
                Assert.AreEqual(1, modal.Grid.Count);
                Assert.AreEqual("10", modal.Grid.GetRow(0)["StatutoryTaxRate"]);
            }
        }

        [Test]
        [Priority(4)]
        public void DeleteCorporateTaxEntity_TC18132()
        {
            CorporateTaxEntities.Reload();
            CorporateTaxEntities.AddNew(code, desc);

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
            CorporateTaxEntities.SelectByCode(code);
            CorporateTaxEntities.DeleteSelectedAndConfirm();

            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.Zero);
        }
    }
}
