using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Users;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Securities;
using EM.Services.Controllers;
using EM.Tests.BusinessObjectTests.Securities.Mocks;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Xunit;
using Assert = Xunit.Assert;

#pragma warning disable IDE0059
// ReSharper disable RedundantAssignment

namespace EM.Tests.APIControllerTests
{
    /// <summary>
    /// Unit tests for the <see cref="SeedCapitalController"/> API controller.
    /// </summary>
    /// <inheritdoc cref="BaseTest"/>
    public class SeedCapitalControllerTests : BaseTest
    {
        public const int DefaultCompanyId = MockSeedCapitalTransactionRepository.DefaultCompanyId;
        private static readonly CancellationTokenSource _cancellationTokenSource
            = new CancellationTokenSource();

        private readonly ISeedCapitalCalculatorService _calculatorService;
        private readonly ISeedCapitalPaymentsRepository _paymentsRepository;
        private readonly ISeedCapitalRepository _seedCapitalRepository;
        private readonly ISeedCapitalTransactionRepository _seedCapitalTransactionRepository;
        private readonly ITransactionRepository _transactionRepository;

        public SeedCapitalControllerTests()
        {
            AutomapperFixture.Initialize();
            _calculatorService = new SeedCapitalCalculatorService();

            _seedCapitalRepository = new MockSeedCapitalRepository();
            _seedCapitalTransactionRepository = new MockSeedCapitalTransactionRepository(_seedCapitalRepository);
            _paymentsRepository = new MockSeedCapitalPaymentsRepository(_seedCapitalTransactionRepository, _calculatorService);
            _transactionRepository = new MockTransactionRepository();
        }

        #region unit tests

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public async Task CanCreateSeedCapitalIssuancePaymentResource()
        {
            // Arrange
            const int companyId  = DefaultCompanyId;
            var       token      = _cancellationTokenSource.Token;
            var       payments   = await CreateNewSeedCapitalPaymentsDto(companyId, token);
            var       controller = CreateTestController(companyId);

            ISaveResult         result       = null;
            IHttpActionResult   actionResult = null;
            HttpResponseMessage response     = null;

            // Act
            actionResult = await controller.CreateSeedCapitalPayments(payments, token);
            response = await actionResult.ExecuteAsync(token);
            result = await response.Content.ReadAsAsync<ISaveResult>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(result);
            Assert.True(result.Successful);
            Assert.True(result.CreatedIds.Any());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CanCreateSeedCapitalResource()
        {
            // Arrange
            const int companyId = 2;
            var token = _cancellationTokenSource.Token;
            var security = CreateNewSeedCapitalDto(SecurityType.ConvertibleDebt, companyId);
            var controller = CreateTestController(companyId);

            SeedCapital seedCapital = null;
            ISaveResult result = null;
            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;

            // Act
            actionResult = await controller.CreateSeedCapital(security, token);
            response = await actionResult.ExecuteAsync(token);
            result = await response.Content.ReadAsAsync<ISaveResult>(token);
            seedCapital = result == null
                ? null
                : _seedCapitalRepository.GetSeedCapital(result.CreatedIds.FirstOrDefault(), companyId);
            
            // So equality assertion tests pass
            security.Id = seedCapital?.Id ?? 0;

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(result);
            Assert.NotNull(seedCapital);
            AssertEquality(seedCapital, security);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        [Description("Verifies that we can get a calculated accrued interest amount from the " +
                     "SeedCapitalController.CalculateAccruedInterest action method (not that the result is" +
                     "necessarily correct; use ConversionCalculatorTests for that)")]
        public async Task CanGetAccruedInterestAmountForSeedCapitalTransaction()
        {
            // Arrange
            var asofDate              = DateTime.Now.AddDays(7);
            var companyId             = MockSeedCapitalTransactionRepository.DefaultCompanyId;
            var interestStartDate     = new DateTime(2018, 1, 1);
            var now                   = DateTime.Now;
            var token                 = _cancellationTokenSource.Token;
            var transactionRepository = _seedCapitalTransactionRepository as MockSeedCapitalTransactionRepository;
            
            Assert.NotNull(transactionRepository);  // just in case

            var transaction = (await transactionRepository.Get(companyId, 100, 1, token: token))
                .First(t => t.SeedCapitalId == 2);

            Assert.NotNull(transaction);    // just in case

            transaction.InterestStartDate = interestStartDate;

            var seedCapital = _seedCapitalRepository.GetSeedCapital(transaction.SeedCapitalId,
                transaction.CompanyId);

            Assert.NotNull(seedCapital);    // just in case
            var interestRate = (transaction.InterestRate ?? seedCapital.InterestRate ?? 0m) / 100;

            var currentAccuedInterest = seedCapital.InterestCompounding
                ? _calculatorService.CalculateCompoundingInterestAccruedToDate(transaction.PrincipalIssued,
                    transaction.InterestStartDate.Value, now,
                    interestRate, seedCapital.AccrualDays, seedCapital.InterestCalculationFrequency,
                    seedCapital.InterestPaymentMethod)
                : _calculatorService.CalculateSimpleInterestAccruedToDate(transaction.PrincipalIssued,
                    transaction.InterestStartDate.Value, now,
                    interestRate, seedCapital.AccrualDays, seedCapital.InterestCalculationFrequency,
                    seedCapital.InterestPaymentMethod);

            var controller = CreateTestController(transaction.CompanyId);

            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;
            CalculateInterestResponse result = null;

            // Act
            actionResult = await controller.CalculateAccruedInterest(transaction.Id, asofDate, token);
            response = await actionResult.ExecuteAsync(token);
            result = await response.Content.ReadAsAsync<CalculateInterestResponse>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.NotNull(result);
            Assert.Equal(transaction.Id, result.Id);
            Assert.True(currentAccuedInterest < result.Interest);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CanGetSeedCapitalResourcesByCompany()
        {
            // Arrange
            var token = _cancellationTokenSource.Token;
            var security = GetRandomSeedCapital(_seedCapitalRepository);
            var controller = CreateTestController(security.CompanyId);
            
            MetaData<List<SeedCapitalDto>> metaData = null;
            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;

            // Act
            actionResult = await controller.GetSeedCapitalList(token);
            response = await actionResult.ExecuteAsync(token);
            metaData = await response.Content.ReadAsAsync<MetaData<List<SeedCapitalDto>>>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(metaData);
            Assert.Equal(response.StatusCode, metaData.StatusCode);
            Assert.True(metaData.ReturnedResults > 0);
            Assert.NotEmpty(metaData.Data);
            Assert.Equal(metaData.ReturnedResults, metaData.Data.Count);

            foreach (var dto in metaData.Data) {
                AssertEquality(_seedCapitalRepository.GetSeedCapital(dto.Id, dto.CompanyId), dto);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CanGetSeedCapitalOptions()
        {
            // Arrange
            const int             companyId    = 1;
            var                   token        = _cancellationTokenSource.Token;
            var                   controller   = CreateTestController(companyId);
            SeedCapitalOptionsDto model        = null;
            IHttpActionResult     actionResult = null;
            HttpResponseMessage   response     = null;
            SeedCapitalOptions    options      = _seedCapitalRepository.GetSeedCapitalOptions(companyId);

            // Act
            actionResult = await controller.GetSeedCapitalOptions(token);
            response = await actionResult.ExecuteAsync(token);
            model = await response.Content.ReadAsAsync<SeedCapitalOptionsDto>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(model);
            Assert.NotNull(model.ConversionSecurities);
            Assert.NotNull(model.EquityHolders);
            Assert.NotNull(model.GrantPackageCodes);
            Assert.NotNull(model.SeedCapitalSecurities);
            Assert.Equal(options.ConversionSecurities.Count, model.ConversionSecurities.Count);
            Assert.Equal(options.EquityHolders.Count, model.EquityHolders.Count);
            Assert.Equal(options.GrantPackageCodes.Count, model.GrantPackageCodes.Count);
            Assert.Equal(options.SeedCapitalSecurities.Count, model.SeedCapitalSecurities.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CanGetSeedCapitalTransactionsList()
        {
            // Arrange
            const int companyId = 154526;   // CapCo
            const int pageSize = 10;
            const int pageNumber = 1;
            const string sortColumn = "ISSUEDATE";
            var sortInfo = new SortDTO
                           {
                               SortColumn = sortColumn,
                               SortDescending = false
                           };
            var sortJson = JsonConvert.SerializeObject(sortInfo);

            var token      = _cancellationTokenSource.Token;
            var controller = CreateTestController(companyId);

            MetaData<List<SeedCapitalIssuanceDto>> model = null;
            IHttpActionResult   actionResult   = null;
            HttpResponseMessage response       = null;

            // Act
            actionResult = await controller.GetSeedCapitalTransactions(pageSize, pageNumber, null, sortJson, token);
            response = await actionResult.ExecuteAsync(token);
            model = await response.Content.ReadAsAsync<MetaData<List<SeedCapitalIssuanceDto>>>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(model);
            Assert.Equal(pageNumber, model.Page);
            Assert.True(pageSize >= model.PageSize);
            Assert.True(model.Data.Count > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CanGetSingleSeedCapitalResource()
        {
            // Arrange
            var token = _cancellationTokenSource.Token;
            var security = GetRandomSeedCapital(_seedCapitalRepository);
            var controller = CreateTestController(security.CompanyId);
            
            SeedCapitalDto seedCapitalDto = null;
            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;

            // Act
            actionResult = await controller.GetSeedCapital(security.Id, token);
            response = await actionResult.ExecuteAsync(token);
            seedCapitalDto = await response.Content.ReadAsAsync<SeedCapitalDto>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.True(response.IsSuccessStatusCode);
            Assert.NotNull(seedCapitalDto);
            AssertEquality(security, seedCapitalDto);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CannotCreateSeedCapitalPaymentResourceWhenInvalid()
        {
            // Arrange
            const int companyId  = DefaultCompanyId;
            var       token      = _cancellationTokenSource.Token;
            var       payments   = await CreateNewSeedCapitalPaymentsDto(companyId, token);
            var       controller = CreateTestController(companyId);

            ISaveResult         result       = null;
            IHttpActionResult   actionResult = null;
            HttpResponseMessage response     = null;

            // Act
            payments.PayCurrentInterestAccrued = true;
            payments.PayPartialInterestAccrued = true;
            payments.PartialInterestFixedAmount = 2.5m;
            payments.PartialInterestPercentageAmount = 85.6m;

            actionResult = await controller.CreateSeedCapitalPayments(payments, token);
            response = await actionResult.ExecuteAsync(token);
            result = await response.Content.ReadAsAsync<ISaveResult>(token);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.False(response.IsSuccessStatusCode);
            Assert.NotNull(result);
            Assert.Equal(3, result.Errors.Count);
            Assert.False(result.Successful);
            Assert.False(result.CreatedIds.Any());
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CannotCreateSeedCapitalResourceWhenInvalid()
        {
            // Arrange
            const int companyId = 2;
            var token = _cancellationTokenSource.Token;
            var seedCapitalDto = CreateNewSeedCapitalDto(SecurityType.ConvertibleDebt, companyId);
            seedCapitalDto.AccrualDays = null;
            seedCapitalDto.AdditionalConversionCost = 9999999.9999m;
            seedCapitalDto.SeedCapitalStartingNumber = 0;
            var controller = CreateTestController(companyId);

            SeedCapital createdSeedCapital = null;
            ISaveResult result = null;
            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;

            // Act
            actionResult = await controller.CreateSeedCapital(seedCapitalDto, token);
            response = await actionResult.ExecuteAsync(token);
            result = await response.Content.ReadAsAsync<ISaveResult>(token);
            createdSeedCapital = result == null
                ? null
                : _seedCapitalRepository.GetSeedCapital(result.CreatedIds.FirstOrDefault(), companyId);

            // Assert
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.False(response.IsSuccessStatusCode);
            Assert.NotNull(result);
            Assert.Null(createdSeedCapital);
            Assert.False(result.Successful);
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task NotFoundResultIsReturnedForNonExistentResource()
        {
            // Arrange
            const int id = -99999;
            const int companyId = 2;
            var token = _cancellationTokenSource.Token;
            var security = _seedCapitalRepository.GetSeedCapital(id, companyId);
            var controller = CreateTestController(companyId);
            
            IHttpActionResult actionResult = null;
            HttpResponseMessage response = null;

            // Act
            actionResult = await controller.GetSeedCapital(id, token);
            response = await actionResult.ExecuteAsync(token);

            // Assert
            Assert.Null(security);
            Assert.NotNull(actionResult);
            Assert.NotNull(response);
            Assert.False(response.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        #endregion

        #region test helpers

        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        private static void AssertEquality(SeedCapital seedCapital, SeedCapitalDto dto)
        {
            Assert.NotNull(seedCapital);
            Assert.NotNull(dto);

            Assert.Equal(seedCapital.AccrualDays.ToDbString(), dto.AccrualDays);
            Assert.Equal(seedCapital.AdditionalConversionCost, dto.AdditionalConversionCost);
            Assert.Equal(seedCapital.BoardApprovalDate, dto.BoardApprovalDate);
            Assert.Equal(seedCapital.CompanyId, dto.CompanyId);
            Assert.Equal(seedCapital.ConversionPrice, dto.ConversionPrice);
            Assert.Equal(seedCapital.ConversionSecurityId, dto.ConversionSecurityId);
            Assert.Equal(seedCapital.ConvertAccruedInterest, dto.ConvertAccruedInterest);
            Assert.Equal(seedCapital.DebtMaturityDate, dto.DebtMaturityDate);
            Assert.Equal(seedCapital.DiscountPercentage, dto.DiscountPercentage);
            Assert.Equal(seedCapital.FractionalSharePayoutMethod.ToDbString(), dto.FractionalSharePayoutMethod);
            Assert.Equal(seedCapital.Id, dto.Id);
            Assert.Equal(seedCapital.InterestCalculationFrequency.ToDbString(), dto.InterestCalculationFrequency);
            Assert.Equal(seedCapital.InterestCompounding, dto.InterestCompounding);
            Assert.Equal(seedCapital.InterestPaymentMethod.ToDbString(), dto.InterestPaymentMethod);
            Assert.Equal(seedCapital.InterestRate, dto.InterestRate);
            Assert.Equal(seedCapital.InterestRateVariesOverTime, dto.InterestRateVariesOverTime);
            Assert.Equal(seedCapital.MaxAuthorizedPrincipal, dto.MaxAuthorizedPrincipal);
            Assert.Equal(seedCapital.PostMoneyValuation, dto.PostMoneyValuation);
            Assert.Equal(seedCapital.PreMoneyValuation, dto.PreMoneyValuation);
            Assert.Equal(seedCapital.SecurityName, dto.SecurityName);
            Assert.Equal(seedCapital.SecurityType.GetDescription(), dto.SecurityType);
            Assert.Equal(seedCapital.SequenceNumber, dto.SequenceNumber);
            Assert.Equal(seedCapital.ValuationCap, dto.ValuationCap);
        }

        private static SeedCapitalDto CreateNewSeedCapitalDto(SecurityType securityType, int companyId = 0,
            int seedCapitalStartingNumber = 1)
        {
            var number = new Random().Next();
            var translator = new Entities.Helpers.SecurityEnumTranslator();

            var dto = new SeedCapitalDto
                      {
                          AccrualDays = AccrualDaysType.ThreeSixtyFive.ToDbString(),
                          AdditionalConversionCost = null,
                          BoardApprovalDate = DateTime.Now,
                          CompanyId = companyId,
                          ConversionPrice = 5.5m,
                          ConversionSecurityId = 6,
                          ConvertAccruedInterest = false,
                          DebtMaturityDate = DateTime.Now.AddYears(2),
                          DiscountPercentage = null,
                          FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout.ToDbString(),
                          MaxAuthorizedPrincipal = 100000m,
                          PostMoneyValuation = null,
                          PreMoneyValuation = null,
                          SecurityName = $"Test Seed Capital {number:D}",
                          SecurityType = securityType.GetDescription(),
                          SecurityTypeId = translator.TranslateSecurityType(securityType),
                          SeedCapitalStartingNumber = seedCapitalStartingNumber,
                          ValuationCap = null
                      };

            if (securityType == SecurityType.ConvertibleDebt) {
                dto.InterestCalculationFrequency = InterestCalculationFrequencyType.Monthly.ToDbString();
                dto.InterestCompounding = true;
                dto.InterestPaymentMethod = InterestPaymentMethodType.Accrued.ToDbString();
                dto.InterestRate = 3.45m;
                dto.InterestRateVariesOverTime = false;
            }

            return dto;
        }

        private async Task<NewSeedCapitalPaymentsDto> CreateNewSeedCapitalPaymentsDto(int companyId,
            CancellationToken token)
        {
            var issuance  = (await _seedCapitalTransactionRepository.Get(companyId, 10000, 1, token: token))
                .First(i => i.SeedCapitalSecurity.SecurityType.Equals(SecurityType.ConvertibleDebt));

            return new NewSeedCapitalPaymentsDto
                      {
                          CompanyId = companyId,
                          IssuanceIds = new List<int> { issuance.Id },
                          PartialInterestFixedAmount = 0m,
                          PartialInterestPercentageAmount = 0m,
                          PayCurrentInterestAccrued = true,
                          PaymentDate = DateTime.Now.Date,
                          PayPartialInterestAccrued = false
                      };
        }

        private SeedCapitalController CreateTestController(int companyId, int roleId = 22)
        {
            var suid = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(suid, roleId, companyId);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            context.Configuration = new HttpConfiguration();

            var sessionVariables = context.Request.Properties["SessionVars"] as SessionValues;
            if (sessionVariables == null) {
                throw new InternalTestFailureException("Unable to read session info from request");
            }

            sessionVariables.CompanyID = companyId;
            sessionVariables.RoleID = roleId;

            return new SeedCapitalController(_seedCapitalRepository, AnalyticsRepository, _transactionRepository,
                       _seedCapitalTransactionRepository, _calculatorService, _paymentsRepository)
                   {
                       ControllerContext = context
                   };
        }

        private static SeedCapital GetRandomSeedCapital(ISeedCapitalRepository repository)
        {
            var repo = repository as MockSeedCapitalRepository;
            if (repo == null) {
                return null;
            }

            var random = new Random();
            var companyIds = repo.GetCompanyIds();
            var companyId = companyIds[random.Next(0, companyIds.Count - 1)];

            return repo.GetSeedCapital(companyId).FirstOrDefault();
        }

        #endregion

        #region nested types

        internal sealed class CalculateInterestResponse
        {
            public int Id { get; set; }
            public decimal Interest { get; set; }
        }

        #endregion
    }
}