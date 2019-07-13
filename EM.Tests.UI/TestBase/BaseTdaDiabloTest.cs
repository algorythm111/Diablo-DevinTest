using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;

namespace EM.Tests.UI.TestBase
{
    public class BaseTdaDiabloTest : BaseDiabloTest
    {

        public BaseTdaDiabloTest() : base(LoginRole.StockOptionAdmin, true, "QA-TDA BOOMI QA TEST", 152943)
        {
        }
    }
}
