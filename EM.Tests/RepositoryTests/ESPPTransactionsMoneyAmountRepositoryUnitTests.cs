using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Connectors;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Repositories;
using EM.Entities.Securities;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ESPPTransactionsMoneyAmountRepositoryUnitTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepositoryMock;
        private readonly IOracleFunctions _oracleFunctions;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepositoryMock;


        private const int _multiCurrencyDisabledCompanyId = 1;
        private const int _multiCurrencyEnabledCompanyId = 2;
        private ESPPTransactionsMoneyAmountRepository _esppTransactionsMoneyAmountRepository;
        public ESPPTransactionsMoneyAmountRepositoryUnitTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepositoryMock = Substitute.For<IFeatureRepository>();
            _featureRepositoryMock.IsMulticurrencyEnabled(_multiCurrencyEnabledCompanyId).Returns(true);
            _featureRepositoryMock.IsMulticurrencyEnabled(_multiCurrencyDisabledCompanyId).Returns(false);
            _fieldLevelRestrictionFilterRepositoryMock = Substitute.For<IFieldLevelRestrictionFilterRepository>();
            _oracleFunctions = Substitute.For<IOracleFunctions>();
            _oracleFunctions.F_WRAP_PAYROLL_SITE_ID.Returns((x1, x2) => x2.ToString());
        }
        [Fact]
        public void PlanSecurityCurrency_EnableTest()
        {
            MockData_PlanSecurityCurrencyTest(_multiCurrencyEnabledCompanyId);
            ESPPTransactionsMoneyAmount transaction = null;
            _esppTransactionsMoneyAmountRepository = new ESPPTransactionsMoneyAmountRepository(_dbContextMock, _featureRepositoryMock, _oracleFunctions, _fieldLevelRestrictionFilterRepositoryMock);
            var events = _esppTransactionsMoneyAmountRepository.GetTransactionsAmounts(_multiCurrencyEnabledCompanyId, 100, 1);
            if (events != null)
            {
                transaction = events.FirstOrDefault();
            }
            Assert.NotNull(transaction.PlanSecurityCurrency);
            Assert.NotEmpty(transaction.PlanSecurityCurrency);
        }
        [Fact]
        public void PlanSecurityCurrency_DisableTest()
        {
            MockData_PlanSecurityCurrencyTest(_multiCurrencyDisabledCompanyId);
            ESPPTransactionsMoneyAmount transaction = null;
            _esppTransactionsMoneyAmountRepository = new ESPPTransactionsMoneyAmountRepository(_dbContextMock, _featureRepositoryMock, _oracleFunctions, _fieldLevelRestrictionFilterRepositoryMock);
            var events = _esppTransactionsMoneyAmountRepository.GetTransactionsAmounts(_multiCurrencyDisabledCompanyId, 100, 1);
            if (events != null)
            {
                transaction = events.FirstOrDefault();
            }
            Assert.Null(transaction.PlanSecurityCurrency);
        }
        private void MockData_PlanSecurityCurrencyTest(int companyId)
        {
            _dbContextMock.WithMockData(
    context => context.ESPP_EMPLOYEE_TRANSACTIONS,
    new List<ESPP_EMPLOYEE_TRANSACTION>
    {
        new ESPP_EMPLOYEE_TRANSACTION
        {
            EQUITYHOLDERID = 1,
            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
            {
                FIRSTNAME = "Walter",
                LASTNAME = "White",
                OWNERNAME = "Walter White",
                EQUITYHOLDERCODE = "WW001",
                BS__EMS_COMPANY = new BS__EMS_COMPANY
                {
                    COMPANYID = companyId
                }
            },
            ESPP_PURCHASE_PERIOD = new ESPP_PURCHASE_PERIOD
            {
                ESPP_OFFERING_PERIOD = new ESPP_OFFERING_PERIOD
                {
                    COMPANYID = companyId,
                    ESPP_PLAN = new ESPP_PLAN
                    {
                        ESPPPLANID = 1,
                        ESPPPLANNAME = "Plan A",
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                        {
                            STOCKEXCHANGECURRENCY = "USD"
                        }
                    }
                },
                FAIRMARKETVALUEATGRANTDATE = null,
                PERIODBEGINDATE = DateTime.Now.AddDays(-30),
                PERIODENDDATE = DateTime.Now.AddDays(30)
            },
            TRANSACTIONDATE = DateTime.Now,
            TRANSACTIONTYPECODE = "PURCHASE",
            TRANSACTIONAMOUNTUS = (decimal)500.0,
            TRANSACTIONSHARES = 10,
            PURCHASEPRICE = (decimal)50.0,
            ESPP_PURCHASE = new ESPP_PURCHASE
            {
                FMVONPURCHDATE =(decimal) 100.0
            }
        }
    }
).WithMockData(context => context.EMS_CONNECTOR_KEYS, new List<EMS_CONNECTOR_KEY>());
        }
    }
}
