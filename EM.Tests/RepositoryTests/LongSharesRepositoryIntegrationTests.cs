using EM.BusinessLogic.Enums;
using EM.DTO.LongShares;
using EM.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LongSharesRepositoryIntegrationTests : BaseTest
    {
        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void CancelOrderLiveDbDevTest()
        {
            decimal orderId = 1072457;
            decimal equityHolderId = 4176061;
            decimal companyId = 108791;
            RoleEnum role = RoleEnum.Employee;

            var result = LongSharesRepository.CancelLongShareSaleOrderByParticipant(orderId, equityHolderId, companyId, role);

            Assert.True(result.Successful);
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void ChangeLimitOrderLiveDbDevTest()
        {
            decimal orderId = 1072458;
            decimal equityHolderId = 4176061;
            decimal companyId = 108791;
            decimal newLimitPrice = 15;
            RoleEnum role = RoleEnum.Employee;
            string host = "http://localhost";
            string suid = "4EA7135A38373F4C94AE29AD46199758";
            var dto = new UpdateLongSharesOrderDto()
            {
                NewLimitPrice = newLimitPrice,
                OrderId = orderId
            };

            var result = LongSharesRepository.UpdateLongSharesOrder(dto, equityHolderId, companyId, role, host, suid);

            Assert.True(result.Successful);
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void ESPPDDQD()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LongSharesRepository.CompleteSoldLongShareSales(108791, new List<decimal> { 1000244 });
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void GetLotsForSale_DDQD()
        {
            var lots = LongSharesRepository.GetLongSharesForSale(108791, 2, 4176061);
            Assert.NotNull(lots);
            Assert.NotEmpty(lots.LongShares);
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void GetDisqualifyingDateForLotLkp()
        {
            var lotsToLookup = new[]
            {
                1000603m,   // iso
                1000604,    // nq
                1000609,    // espp
                363,        // dividend
                1000583,    // rsa
                1000545     // transfer in
            };
            var lkp = ((LongSharesRepository)LongSharesRepository).GetLotsDisqualifyingBeforeDatesLookup(lotsToLookup);

            Assert.NotEmpty(lkp);
            Assert.Equal(lotsToLookup.Length, lkp.Keys.Count);
            Assert.True(lkp.Values.All(v => v.Year > 0));
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void CreateLotFromExercise()
        {
            ((LongSharesRepository)LongSharesRepository).CreateLotForOptionExercise(153966, 4018161, 5642053);
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void CompleteSoldLongShareSalesRefactor()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //LongSharesRepository.CompleteSoldLongShareSales(113852, new List<decimal> { 8576, 9486, 9632 });
            LongSharesRepository.CompleteSoldLongShareSales(113852, new List<decimal> { 8576 });
        }

        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void CompleteUnprocessedSoldLsTransactions()
        {
            LongSharesBackgroundJobs.CompleteUnprocessedSoldLsTransactions();
        }

        [Fact/*(Skip = "DevTest")*/]
        [Trait("TestCategory", "DevTest")]
        public void GetUnsettledExerciseIds()
        {
            //var companyId = 152943; // 152943 - QA-TDA BOOMI QA TEST
            //var equityHolderId = 4383338; // 4383338 - EQCODE = 106000075
            
            var companyId = 113852; // 113852 Cardlytics, Inc.
            var equityHolderId = 5074926; // EQUITYHOLDERCODE = 'CDLX47'

            var ids = ((LongSharesRepository)LongSharesRepository).GetUnsettledExerciseIds(companyId, equityHolderId);
        }

        [Fact/*(Skip = "DevTest")*/]
        [Trait("TestCategory", "DevTest")]
        public void HasCashBalance()
        {
            var companyId = 113852; // 113852 Cardlytics, Inc.
            var equityHolderId = 5074926; // EQUITYHOLDERCODE = 'CDLX47'
            var exerciseId = 5174419;

            var ids = ((LongSharesRepository)LongSharesRepository).HasCashBalance(companyId, equityHolderId, exerciseId);
        }
    }
}
