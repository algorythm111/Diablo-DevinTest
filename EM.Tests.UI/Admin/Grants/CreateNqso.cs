using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateNqso : BaseDiabloTest
    {
        private string today;
        private string futureDate;
        private string dayBefore;
        private string dayAfter;
        private string price;

        private GrantManager grant;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            // Data Setup
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Now.AddDays(10));
            dayBefore = DiabloHelper.Date(DateTime.Now.AddDays(9));
            dayAfter = DiabloHelper.Date(DateTime.Now.AddDays(11));
            price = StaticRandom.GetIntAsString(10, 99);
        }

        /// <summary>
        /// http://tfs15.certent.com:8080/tfs/EM/EM/_workitems?_a=edit&id=15773
        /// Test to Create a new NQSO with a grant date in the future
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantCreateNQSOWithFutureGrantDate_TC15773()
        {
            grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = futureDate,
                GrantPrice = price
            };
            var page = grant.CreateNqso().Open();

            // check date
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Test to Create a new NQSO with a vesting date in the future
        /// Plain vanilla, vesting date in the future. saved
        /// 
        /// May fail due to the dates/timezones bug in easiadmin
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCreateNQSOWithFutureVestingDate_TC15774()
        {
            grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = today,
                VestingStartDate = futureDate,
                GrantPrice = price
            };
            var page = grant.CreateNqso().Open();

            // check date
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Test to create a new NQSO with a Accounting Creation Date set in the future
        /// 
        /// May fail due to the dates/timezones bug in easiadmin
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCreateNQSOWithFutureAccountingCreateDate_TC15775()
        {
            grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = today,
                AccountingStartDate = futureDate,
                GrantPrice = price
            };
            var page = grant.CreateNqso().Open();

            // check date
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }
    }
}
