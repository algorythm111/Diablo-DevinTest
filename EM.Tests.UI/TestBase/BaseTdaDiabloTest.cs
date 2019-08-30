using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;

namespace EM.Tests.UI.TestBase
{
    public class BaseTdaDiabloTest : BaseDiabloTest
    {
        protected static string TdaClientCompanyName = EnvironmentManager.Instance.TestingDataSource.CompanyTda;
        protected static int TdaClientCompanyId => EnvironmentManager.Instance.TestingDataSource.CompanyTdaId;

        public BaseTdaDiabloTest() : base(LoginRole.StockOptionAdmin, true, TdaClientCompanyName, TdaClientCompanyId)
        {
        }
    }
}
