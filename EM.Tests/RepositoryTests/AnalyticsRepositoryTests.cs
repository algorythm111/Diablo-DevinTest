using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using System;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "IntegrationTest")]
    public class AnalyticsRepositoryTests : BaseTest, IDisposable
    {
        private readonly int companyId = 111751; // AAA Demo Company
        private readonly int userId = 5376304; // ENGR
        private readonly string LoginId = "ENGR"; // 5376304
        private readonly string carveOutName = Guid.NewGuid().ToString();

        public new void Dispose()
        {
            AnalyticsRepository.GetManagementCarveOutList(companyId)
                .Where(x => x.CarveOutName == carveOutName).ToList()
                .ForEach(x => AnalyticsRepository.DeleteManagementCarveOut(x.Id, companyId));

            base.Dispose();
        }

        [Theory]
        [InlineData(PayoutBasis.DistributableEquity, CarveOutBasis.FixedAmount)]
        [InlineData(PayoutBasis.DistributableEquity, CarveOutBasis.FixedRate)]
        [InlineData(PayoutBasis.DistributableEquity, CarveOutBasis.VariableAmount)]
        [InlineData(PayoutBasis.DistributableEquity, CarveOutBasis.VariableRates)]
        [InlineData(PayoutBasis.EnterpriseValue, CarveOutBasis.FixedAmount)]
        [InlineData(PayoutBasis.EnterpriseValue, CarveOutBasis.FixedRate)]
        [InlineData(PayoutBasis.EnterpriseValue, CarveOutBasis.VariableAmount)]
        [InlineData(PayoutBasis.EnterpriseValue, CarveOutBasis.VariableRates)]
        public void CreateAndGetManagementCarveOutTest(PayoutBasis payoutBasis, CarveOutBasis carveOutBasis)
        {
            var model = CreateCarveOut(payoutBasis, carveOutBasis);
            var saveResult = model.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);
            Assert.True(saveResult.Successful);
            Assert.True(saveResult.RecordsChanged >= 1);
            Assert.NotEmpty(saveResult.CreatedIds);
            var createdId = saveResult.CreatedIds.Single();
            var carveOut = AnalyticsRepository.GetManagementCarveOut(createdId);

            Assert.Equal(model.RateOrAmount, carveOut.RateOrAmount);
            Assert.Equal(model.CarveOutBasis, carveOut.CarveOutBasis);
            Assert.Equal(model.CarveOutName, carveOut.CarveOutName);
            //Assert.Equal(model.CreateDate, DateTime.Today);
            Assert.Equal(model.CreatedBy, carveOut.CreatedBy);
            Assert.Equal(model.IssueDate, carveOut.IssueDate);
            Assert.Equal(model.PayoutBasis, carveOut.PayoutBasis);
            Assert.Equal(createdId, carveOut.Id);

            for (int i = 0; i < carveOut.Details.Count; i++)
            {
                var detail = carveOut.Details[i];
                Assert.Equal(model.Details[i].StartValue, detail.StartValue);
                Assert.Equal(model.Details[i].EndValue, detail.EndValue);
                Assert.Equal(model.Details[i].Range, detail.Range);
            }
        }

        [Fact]
        public void CreateAndListManagementCarveOutTest()
        {
            var model = CreateCarveOut(PayoutBasis.DistributableEquity, CarveOutBasis.FixedAmount);
            var result = model.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);
            var id = result.CreatedIds.Single();

            var list = AnalyticsRepository.GetManagementCarveOutList(companyId);
            var m = list.Single(x => x.Id == id);

            Assert.Equal(model.CarveOutBasis, m.CarveOutBasis);
            Assert.Equal(model.CarveOutName, m.CarveOutName);
            //Assert.Equal(model.CreateDate, DateTime.Today);
            Assert.Equal(model.CreatedBy, m.CreatedBy);
            Assert.Equal(id, m.Id);
        }

        [Fact]
        public void CreateAndDeleteManagementCarveOutTest()
        {
            var model = CreateCarveOut(PayoutBasis.DistributableEquity, CarveOutBasis.FixedAmount);
            var id = model.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId).CreatedIds.Single();

            var result = AnalyticsRepository.DeleteManagementCarveOut(id, companyId);

            Assert.True(result.Successful);
            Assert.Equal(1, result.RecordsChanged);

            var list = AnalyticsRepository.GetManagementCarveOutList(companyId);
            Assert.Empty(list.Where(x => x.Id == model.Id));
        }

        [Fact]
        public void CreatecarveOutWithDuplicateName()
        {
            var model1 = CreateCarveOut(PayoutBasis.DistributableEquity, CarveOutBasis.FixedAmount);
            var model2 = CreateCarveOut(PayoutBasis.EnterpriseValue, CarveOutBasis.VariableAmount);

            var result1 = model1.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);
            var result2 = model2.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);

            Assert.True(result1.Successful);
            Assert.False(result2.Successful);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Contains("already exists", result2.Errors.Single());
        }

        private ManagementCarveOut CreateCarveOut(PayoutBasis payoutBasis, CarveOutBasis carveOutBasis)
        {
            var carveOut = new ManagementCarveOut()
            {
                CarveOutBasis = carveOutBasis,
                CarveOutName = carveOutName,
                CreatedBy = LoginId,
                IssueDate = DateTime.Today,
                PayoutBasis = payoutBasis,
            };

            if (carveOutBasis == CarveOutBasis.VariableAmount || carveOutBasis == CarveOutBasis.VariableRates)
            {
                carveOut.Details.Add(new ManagementCarveOutDetail()
                {
                    StartValue = 100,
                    EndValue = 200,
                    Range = 50,
                });
            }
            else
            {
                carveOut.RateOrAmount = 100;
            }

            return carveOut;
        }
    }
}
