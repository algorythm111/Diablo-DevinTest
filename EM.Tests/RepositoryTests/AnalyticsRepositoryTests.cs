using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "IntegrationTest")]
    public class AnalyticsRepositoryTests : BaseTest, IDisposable
    {
        private static readonly string companyName = "AAA Demo Company"; // id: 111751, different per environment?
        private static readonly string loginId = "ENGR"; // id: 5376304, but may be different per environment?

        private readonly string uniqueEntityName = Guid.NewGuid().ToString();

        private readonly int companyId;
        private readonly int userId;

        public AnalyticsRepositoryTests()
        {
            companyId = (int)Database.BS__EMS_COMPANIES.First(x => x.COMPANYNAME == companyName).COMPANYID;
            userId = (int)Database.BS__EMS_USERS.First(x => x.LOGINID == loginId).USERID;
        }

        public new void Dispose()
        {
            AnalyticsRepository.GetManagementCarveOutList(companyId)
                .Where(x => x.CarveOutName == uniqueEntityName).ToList()
                .ForEach(x => AnalyticsRepository.DeleteManagementCarveOut(x.Id, companyId));

            AnalyticsRepository.GetOutcomeScenarioList(companyId)
                .Where(x => x.Name == uniqueEntityName).ToList()
                .ForEach(x => AnalyticsRepository.DeleteOutcomeScenarios(new[] { x.ScenarioId }, companyId, userId));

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
        public void CreateAndUpdateManagementCarveOutTest()
        {
            var model = CreateCarveOut(PayoutBasis.DistributableEquity, CarveOutBasis.FixedAmount);
            model.CarveOutName = Guid.NewGuid().ToString();
            var saveRes = model.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);
            var id = saveRes.CreatedIds.Single();

            var carveOut = AnalyticsRepository.GetManagementCarveOut(id);
            Assert.NotNull(carveOut);

            var newCarveOutName = Guid.NewGuid().ToString();
            var newRateOrAmount = 90;
            carveOut.CarveOutName = newCarveOutName;
            carveOut.CarveOutBasis = CarveOutBasis.FixedRate;
            carveOut.RateOrAmount = newRateOrAmount;
            carveOut.PayoutBasis = PayoutBasis.EnterpriseValue;

            var result = carveOut.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId, id);

            var updatedCarveOut = AnalyticsRepository.GetManagementCarveOut(id);

            Assert.True(result.Successful);
            Assert.Equal(1, result.RecordsChanged);
            Assert.Equal(newCarveOutName, updatedCarveOut.CarveOutName);
            Assert.Equal(newRateOrAmount, updatedCarveOut.RateOrAmount);
            Assert.Equal(CarveOutBasis.FixedRate, updatedCarveOut.CarveOutBasis);
            Assert.Equal(PayoutBasis.EnterpriseValue, updatedCarveOut.PayoutBasis);
        }

        [Fact]
        public void CreateAndUpdateManagementCarveOutWithDetailsTest()
        {
            var model = CreateCarveOut(PayoutBasis.DistributableEquity, CarveOutBasis.VariableAmount);
            model.CarveOutName = Guid.NewGuid().ToString();
            model.Details.Clear();
            model.Details.Add(new ManagementCarveOutDetail()
            {
                EndValue = 100,
                StartValue = 0,
                Range = 1
            });
            model.Details.Add(new ManagementCarveOutDetail()
            {
                EndValue = 200,
                StartValue = 101,
                Range = 2
            });

            var saveRes = model.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId);
            var id = saveRes.CreatedIds.Single();

            var carveOut = AnalyticsRepository.GetManagementCarveOut(id);
            Assert.NotNull(carveOut);
            Assert.Equal(2, carveOut.Details.Count);

            carveOut.Details.First().StartValue = 1000;
            carveOut.Details.First().EndValue = 2000;
            carveOut.Details.First().Range = 15;

            carveOut.Details.RemoveAt(1);

            carveOut.Details.Add(new ManagementCarveOutDetail()
            {
                EndValue = 3000,
                StartValue = 2001,
                Range = 5
            });

            var result = carveOut.Save(AnalyticsRepository, AnalyticsValidator, companyId, userId, id);

            var updatedCarveOut = AnalyticsRepository.GetManagementCarveOut(id);

            Assert.True(result.Successful);
            Assert.Equal(4, result.RecordsChanged);
            Assert.Equal(2, updatedCarveOut.Details.Count);
            Assert.Equal(1000, updatedCarveOut.Details.ElementAt(0).StartValue);
            Assert.Equal(2000, updatedCarveOut.Details.ElementAt(0).EndValue);
            Assert.Equal(15, updatedCarveOut.Details.ElementAt(0).Range);

            Assert.Equal(2001, updatedCarveOut.Details.ElementAt(1).StartValue);
            Assert.Equal(3000, updatedCarveOut.Details.ElementAt(1).EndValue);
            Assert.Equal(5, updatedCarveOut.Details.ElementAt(1).Range);
        }


        [Fact]
        public void CreateCarveOutWithDuplicateName()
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

        [Fact]
        public void CreateAndGetOutcomeScenarioTest()
        {
            var outcomeScenario = CreateOutcomeScenario();
            var result = AnalyticsRepository.CreateOutcomeScenario(outcomeScenario, companyId, userId);
            Assert.True(result.Successful);
            var id = result.CreatedIds.Single();

            var createdOutcomeScenario = AnalyticsRepository.GetOutcomeScenario(id, companyId);
            Assert.Equal(outcomeScenario.Name, createdOutcomeScenario.Name);
            Assert.Equal(outcomeScenario.CompanyId, createdOutcomeScenario.CompanyId);
            Assert.Equal(outcomeScenario.ExitDate, createdOutcomeScenario.ExitDate);
            Assert.Equal(outcomeScenario.EnterpriseValue, createdOutcomeScenario.EnterpriseValue);
            Assert.Empty(outcomeScenario.Links);
            Assert.NotEmpty(outcomeScenario.ScenarioAdjustmentList);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void CreateOutcomeScenarioWithSecurityLinkTest(int numberOfSecurityLinks)
        {
            var securities = Enumerable.Range(0, numberOfSecurityLinks).Select(i =>
            {
                var security = CreateProposedSecurity(companyId);
                var securityResult = SecuritiesRepository.SaveSecurity(security, userId, 22, 0, false);
                security.Id = securityResult.CreatedIds.Single();
                return security;
            });

            var links = securities.Select(x => new ProposedSeries()
            {
                Id = x.Id,
                Name = x.SecurityName,
                ProposedSeriesType = ProposedSeriesType.Security
            });

            var outcomeScenario = CreateOutcomeScenario();
            outcomeScenario.Links.AddRange(links);
            var result = AnalyticsRepository.CreateOutcomeScenario(outcomeScenario, companyId, userId);
            Assert.True(result.Successful);
            var id = result.CreatedIds.Single();

            var createdOutcomeScenario = AnalyticsRepository.GetOutcomeScenario(id, companyId);

            Assert.Equal(outcomeScenario.Name, createdOutcomeScenario.Name);
            Assert.Equal(outcomeScenario.CompanyId, createdOutcomeScenario.CompanyId);
            Assert.Equal(outcomeScenario.ExitDate, createdOutcomeScenario.ExitDate);
            Assert.Equal(outcomeScenario.EnterpriseValue, createdOutcomeScenario.EnterpriseValue);
            Assert.Equal(outcomeScenario.Links.Count, createdOutcomeScenario.Links.Count);

            outcomeScenario.Links.OrderBy(x => x.Id)
                .Zip(createdOutcomeScenario.Links.OrderBy(x => x.Id), (expected, actual) => new { expected, actual })
                .ToList().ForEach(x =>
                {
                    Assert.Equal(x.expected.Id, x.actual.Id);
                    Assert.Equal(x.expected.Name, x.actual.Name);
                    Assert.Equal(x.expected.ProposedSeriesType, x.actual.ProposedSeriesType);
                });
        }

        [Fact]
        public void UpdateOutcomeScenarioWithSecurityLinkTest()
        {
            // Get options
            var options = AnalyticsRepository.GetOutcomeScenarioOptions(companyId);
            var series = options.ProposedSeries.Take(1);

            // Create
            var outcomeScenario = CreateOutcomeScenario();
            outcomeScenario.Links.AddRange(series);
            var createResult = AnalyticsRepository.CreateOutcomeScenario(outcomeScenario, companyId, userId);
            Assert.True(createResult.Successful);
            var id = createResult.CreatedIds.Single();

            // Update
            outcomeScenario.Links.Clear();
            var updateResult = AnalyticsRepository.UpdateOutcomeScenario(id, outcomeScenario, companyId, userId);
            Assert.True(updateResult.Successful);

            // Get and verify
            var createdOutcomeScenario = AnalyticsRepository.GetOutcomeScenario(id, companyId);
            Assert.Equal(outcomeScenario.Name, createdOutcomeScenario.Name);
            Assert.Equal(outcomeScenario.CompanyId, createdOutcomeScenario.CompanyId);
            Assert.Equal(outcomeScenario.ExitDate, createdOutcomeScenario.ExitDate);
            Assert.Equal(outcomeScenario.EnterpriseValue, createdOutcomeScenario.EnterpriseValue);
            Assert.Equal(outcomeScenario.Links.Count, createdOutcomeScenario.Links.Count);
        }

        [Fact]
        public void DeleteLinkedSecurity()
        {
            // Create Security
            var security = CreateProposedSecurity(companyId);
            var securityResult = SecuritiesRepository.SaveSecurity(security, userId, 22, 0, false);
            security.Id = securityResult.CreatedIds.Single();

            // Create proposed series
            var series = new ProposedSeries()
            {
                Id = security.Id,
                Name = security.SecurityName,
                ProposedSeriesType = ProposedSeriesType.Security,
            };

            // Create outcome scenario
            var outcomeScenario = CreateOutcomeScenario();
            outcomeScenario.Links.Add(series);
            var createResult = AnalyticsRepository.CreateOutcomeScenario(outcomeScenario, companyId, userId);
            Assert.True(createResult.Successful);
            outcomeScenario.ScenarioId = createResult.CreatedIds.Single();

            // Delete security
            var deleteResult = SecuritiesRepository.DeleteProposedSecurity(series.Id, companyId, userId);
            Assert.True(deleteResult.Successful);

            // See what happens
            var updatedOutcomeScenario = AnalyticsRepository.GetOutcomeScenario(outcomeScenario.ScenarioId, companyId);
            Assert.Empty(updatedOutcomeScenario.Links);
        }

        private OutcomeScenario CreateOutcomeScenario()
        {
            var outcomeScenario = new OutcomeScenario()
            {
                CompanyId = companyId,
                Name = uniqueEntityName,
                ExitDate = DateTime.Today.AddYears(1),
                EnterpriseValue = 0m,
                ScenarioAdjustmentList = new List<ScenarioAdjustment>()
                {
                    new ScenarioAdjustment()
                    {
                        AdjustmentAmount = 0,
                        AdjustmentName = "AdjustmentName",
                    }
                }
            };

            return outcomeScenario;
        }

        private ManagementCarveOut CreateCarveOut(PayoutBasis payoutBasis, CarveOutBasis carveOutBasis)
        {
            var carveOut = new ManagementCarveOut()
            {
                CarveOutBasis = carveOutBasis,
                CarveOutName = uniqueEntityName,
                CreatedBy = loginId,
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

        public static Security CreateProposedSecurity(int companyId)
        {
            var security = new Security
            {
                CompanyId = companyId,
                SecurityType = SecurityType.CommonStock,
                SecurityName = Guid.NewGuid().ToString(),
                OriginalPrice = 100,
                GeneralBasis = GeneralBasis.Average,
                PrinicipalSum = 10m,
                InterestRate = 2.2m,
                TermMonths = 3,
                IncludeInBrokerInterface = false,
                DateCreated = DateTime.Now.AddYears(-3),
                ParticipationCapMultiple = 1,
                IsProposed = true,
            };

            return security;
        }
    }
}
