using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
namespace EM.Tests.LogiSymphonyServiceTest
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiApiFileServiceTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiFileServiceTest()
        {
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task CheckOutFileTest()
        {
            // Arrange
            var id = Guid.NewGuid();
            var logiApiFileService = new LogiApiFileService(_logiAPICallHelper);
            var expectedResponse = new LogiAPIResponseDTO<LogiCheckOutResultDataDTO>();
            _logiAPICallHelper.PutAsync<Guid[], LogiCheckOutResultDataDTO>(Arg.Is<Guid[]>(ids => ids.Length == 1 && ids[0] == id), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(expectedResponse);

            // Act
            var response = await logiApiFileService.CheckOutFile(id);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task CheckInFileTest()
        {
            // Arrange
            var id = Guid.NewGuid();
            var logiApiFileService = new LogiApiFileService(_logiAPICallHelper);
            var expectedResponse = new LogiAPIResponseDTO<LogiCheckOutResultDataDTO>();
            _logiAPICallHelper.PostAsync<LogiCheckInOptionsDTO, LogiCheckOutResultDataDTO>(Arg.Is<LogiCheckInOptionsDTO>(options => options.Comments == "Refresh Cube Automatically"), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(expectedResponse);

            // Act
            var response = await logiApiFileService.CheckInFile(id);

            // Assert
            Assert.Equal(expectedResponse, response);
        }
    }
}
