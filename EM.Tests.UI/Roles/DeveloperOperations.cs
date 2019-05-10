using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Roles
{
    public class DeveloperOperations : BaseDiabloTempCompanyTest
    {
        public DeveloperOperations() :
            base(LoginRole.DeveloperOperations, true)
        { }

        [Test]
        public void RoleDeveloperOperationsDashboard()
        {
            DashboardPage.Load();
        }
    }
}
