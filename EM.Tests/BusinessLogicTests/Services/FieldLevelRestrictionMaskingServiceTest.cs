using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Services;
using EM.DTO.FieldLevelRestriction;
using EM.Entities.Results;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Interfaces;
using FluentValidation.Results;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    public class FieldLevelRestrictionMaskingServiceTest
    {
        private readonly Mock<IFieldLevelRestrictionMaskingRepository> _mockRepo;
        private readonly Mock<IMaskEntitiesValidationRepository> _mockValidationRepo;
        private readonly Mock<ILogiAccountService> _mockLogiAccountService;
        private readonly Mock<ILogiReportService> _mockLogiReportService;
        private readonly Mock<ILogiApiReportService> _mockLogiApiReportService;
        private readonly Mock<ILogiAPICallHelper> _mockLogiAPICallHelper;
        private readonly Mock<ILogiUserRepository> _mockLogiUserRepository;
        private readonly FieldLevelRestrictionMaskingService _service;

        public FieldLevelRestrictionMaskingServiceTest()
        {
            _mockRepo = new Mock<IFieldLevelRestrictionMaskingRepository>();
            _mockLogiAccountService = new Mock<ILogiAccountService>();
            _mockValidationRepo = new Mock<IMaskEntitiesValidationRepository>();
            _mockLogiReportService = new Mock<ILogiReportService>();
            _mockLogiUserRepository = new Mock<ILogiUserRepository>();
            _mockLogiApiReportService = new Mock<ILogiApiReportService>();
            _mockLogiAPICallHelper = new Mock<ILogiAPICallHelper>();
            _service = new FieldLevelRestrictionMaskingService(_mockRepo.Object, _mockValidationRepo.Object,
                _mockLogiAccountService.Object, _mockLogiReportService.Object, _mockLogiUserRepository.Object, _mockLogiApiReportService.Object, _mockLogiAPICallHelper.Object);
            
        }

        [Fact]
        public async Task CreateEntity_WithInvalidInput_ReturnsErrorResult()
        {
            // Arrange
            var maskEntitiesDTO = new MaskEntitiesDTO();
            var userId = 1;
            var validationErrors = new List<ValidationFailure>
            {
                new ValidationFailure("Mask Name", "'Mask Name' must not be empty."),
                new ValidationFailure("Company Id", "'Company Id' must not be empty.")
            };
            var validationResult = new ValidationResult(validationErrors);
            var validator = new MaskEntitiesValidator(_mockValidationRepo.Object);
            SetupMockRepoCreateEntity(new SaveResult());

            // Act
            var saveResult = await _service.CreateEntity(maskEntitiesDTO, userId);

            // Assert
            Assert.NotNull(saveResult);
            Assert.NotEmpty(saveResult.Errors);
            Assert.Contains("'Access Restriction Name' must not be empty.", saveResult.Errors);
            Assert.Contains("'Company Id' must not be empty.", saveResult.Errors);
        }

        private void SetupMockRepoCreateEntity(ISaveResult expectedResult)
        {
            _mockRepo.Setup(repo => repo.CreateEntity(It.IsAny<MaskEntitiesDTO>(), It.IsAny<int>())).ReturnsAsync(expectedResult);
        }
    }
}
