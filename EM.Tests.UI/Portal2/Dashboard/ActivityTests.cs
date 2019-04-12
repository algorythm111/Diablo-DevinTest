using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Portal2.Dashboard
{
    public class ActivityTests : BasePortal2Test
    {
        [Test]
        public void ActivityExercised()
        {
            // Exercised '||sharesexercised||' shares from Grant No. '||grantnumber activity
            //TODO
        }

        [Test]
        public void ActivityRsTax()
        {
            // 'RS Taxed '||sharestaxed||' shares of Grant No. '||grantnumber activity,
            //TODO
        }

        [Test]
        public void TasksCase3()
        {
            // stock certificates issued
            // Received '||numberofshares||' shares of '||securityname||
            //TODO
        }

        [Test]
        public void TasksCase4()
        {
            // Treasury-Repurchases Performed
            // numberofshares||' shares of '||securityname|| repurchased.
            //TODO
        }

        [Test]
        public void TasksCase5()
        {
            // grant acceptances
            // GrantAction||' Grant No. '||grantnumber activity,
            //TODO
        }
    }
}
