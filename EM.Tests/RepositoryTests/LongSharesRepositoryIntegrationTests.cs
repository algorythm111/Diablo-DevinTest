using EM.BusinessLogic.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LongSharesRepositoryIntegrationTests : BaseTest
    {
        [Fact(Skip = "Dev Test")]
        [Trait("Category", "Dev Test")]
        public void CancelOrderLiveDbDevTest()
        {
            decimal orderId = 1072457;
            decimal equityHolderId = 4176061;
            decimal companyId = 108791;
            RoleEnum role = RoleEnum.Employee;

            var result = LongSharesRepository.CancelLongShareSaleOrder(orderId, equityHolderId, companyId, role);

            Assert.True(result.Successful);
        }
    }
}
