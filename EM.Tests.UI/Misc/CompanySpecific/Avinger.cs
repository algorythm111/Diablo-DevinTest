using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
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

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class Avinger : BaseDiabloTest
    {
        public Avinger() : base(LoginRole.StockOptionAdmin, true, "Avinger, Inc.", 115832)
        {
        }

        [Test]
        [Priority(2)]
        public void HiddenFromParticipantField_TC22953()
        {
            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantType(AwardType.ISO);
            var grantProfile = GrantsList.Open(0);

            Assert.That(grantProfile.HiddenFromParticipantVisible);
        }
    }
}
