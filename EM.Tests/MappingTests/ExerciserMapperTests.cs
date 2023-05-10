using System;
using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using EM.Tests.Fixtures;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class ExerciserMapperTests
    {
        public ExerciserMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void FixOrderFromDtoMappingTest()
        {
            var dto = new FixOrderDTO
            {
                BrokerStatus = "FILLED",
                OrderType = "New Order",
                Price = 158.35M,
                StatusMessage = "FILLED",
                TransactionDate = new DateTime(2017, 11, 05)
            };

            var bo = Mapper.Map<FixOrder>(dto);
            Assert.Equal(OrderType.NewOrder, bo.OrderType);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void FixOrderToDtoMappingTest()
        {
            var bo = new FixOrder
            {
                Id = 1,
                BrokerStatus = "FILLED",
                OrderType = OrderType.NewOrder,
                Price = 158.35M,
                StatusMessage = "FILLED",
                TransactionDate = new DateTime(2017, 11, 05)
            };

            var dto = Mapper.Map<FixOrderDTO>(bo);
            Assert.Equal("New Order", dto.OrderType);
        }
    }
}