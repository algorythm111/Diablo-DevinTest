using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Repositories.Validation;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ESPPValidationRepositoryUnitTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepositoryMock;

        private const int _multiCurrencyDisabledCompanyId = 1;
        private const int _multiCurrencyEnabledCompanyId = 2;

        private IESPPValidationRepository _esppValidationReppository;

        public ESPPValidationRepositoryUnitTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();

            _featureRepositoryMock = Substitute.For<IFeatureRepository>();
            _featureRepositoryMock.IsMulticurrencyEnabled(_multiCurrencyEnabledCompanyId).Returns(true);
            _featureRepositoryMock.IsMulticurrencyEnabled(_multiCurrencyDisabledCompanyId).Returns(false);
        }

        [Fact]
        public void IsMultiCurrencyEnabled_Test()
        {

            _esppValidationReppository = new ESPPValidationRepository(_dbContextMock, _featureRepositoryMock);

            bool res1 = _esppValidationReppository.IsMultiCurrencyEnabled(_multiCurrencyEnabledCompanyId);
            bool res2 = _esppValidationReppository.IsMultiCurrencyEnabled(_multiCurrencyDisabledCompanyId);

            Assert.True(res1 && !res2);
        }

        [Fact]
        public void IsValidPlanCurrency_ValidCurrency_Test()
        {
            MockData_IsValidPlanCurrencyTest();
            _esppValidationReppository = new ESPPValidationRepository(_dbContextMock, _featureRepositoryMock);

            string currency = "USD";
            bool res = _esppValidationReppository.IsValidPlanCurrency(currency, 1);

            Assert.True(res);
        }

        [Fact]
        public void IsValidPlanCurrency_InValidCurrency_Test()
        {
            MockData_IsValidPlanCurrencyTest();
            _esppValidationReppository = new ESPPValidationRepository(_dbContextMock, _featureRepositoryMock);

            string currency = "EUR";
            bool res = _esppValidationReppository.IsValidPlanCurrency(currency, 2);
            
            Assert.False(res);
        }

        [Fact]
        public void IsValidPlanCurrency_CurrencyNotExist_Test()
        {
            MockData_IsValidPlanCurrencyTest();
            _esppValidationReppository = new ESPPValidationRepository(_dbContextMock, _featureRepositoryMock);

            string currency = "AED";
            bool res = _esppValidationReppository.IsValidPlanCurrency(currency, 2);

            Assert.False(res);
        }

        private void MockData_IsValidPlanCurrencyTest()
        {
            _dbContextMock.WithMockData(x =>
                x.EMS_COMPANY_CURRENCIES, new List<EMS_COMPANY_CURRENCY>
                {
                    new EMS_COMPANY_CURRENCY
                    {
                        COMPANYID = 1,
                        ISOCURRENCYSYMBOL = "USD"
                    },
                    new EMS_COMPANY_CURRENCY
                    {
                        COMPANYID = 1,
                        ISOCURRENCYSYMBOL = "EUR"
                    },
                    new EMS_COMPANY_CURRENCY
                    {
                        COMPANYID = 2,
                        ISOCURRENCYSYMBOL = "USD"
                    },
                    new EMS_COMPANY_CURRENCY
                    {
                        COMPANYID = 2,
                        ISOCURRENCYSYMBOL = "INR"
                    }
                }
            );
        }

    }
}
