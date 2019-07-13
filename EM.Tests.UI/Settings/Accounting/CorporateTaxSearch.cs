using EM.Tests.UI.TestBase;
using NUnit.Framework;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.CorporateTaxEntities;

namespace EM.Tests.UI.Settings.Accounting
{
    public class CorporateTaxSearch : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void CorporateTaxFilterByName_TC18044()
        {
            CorporateTaxEntities.Load().Grid.FilterClear();
            var grid = CorporateTaxEntities.Grid;
            var code = grid.GetRow(0)[Column.TaxEntityCode];
            grid.FilterBy(Column.TaxEntityCode, code);
            Assert.AreEqual(1, grid.Count);
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxFilterByDescription_TC18044()
        {
            CorporateTaxEntities.Load().Grid.FilterClear();
            var grid = CorporateTaxEntities.Grid;
            var desc = grid.GetRow(0)[Column.TaxEntityDescription];
            grid.FilterBy(Column.TaxEntityDescription, desc);
            Assert.That(grid.Count, Is.GreaterThan(0));
        }
    }
}
