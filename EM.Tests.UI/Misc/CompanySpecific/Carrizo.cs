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
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class Carrizo : BaseDiabloTest
    {
        public Carrizo() : base(LoginRole.StockOptionAdmin, true, "Carrizo Oil & Gas, Inc.", 106811)
        {
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.Unstable)] // Carrizo is suspended as of 23 Apr 2019
        public void ProcessingRsEvent_TC24314()
        {
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.SetVestDateRanges(DateTime.Today.AddYears(-10), DateTime.Today.AddYears(10));
            ProcessRsEventsPage.ViewRecords();
        }
    }
}
