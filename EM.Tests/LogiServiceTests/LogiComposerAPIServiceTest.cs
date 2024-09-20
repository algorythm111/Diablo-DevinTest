using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Composer.Services;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiComposerAPIServiceTest : BaseTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly string _sessionId = Guid.NewGuid().ToString();
        private readonly ComposerByName _customAttribute;
        private readonly Dictionary<string, IEnumerable<string>> _headers;

        public LogiComposerAPIServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _customAttribute = new ComposerByName
            {
                Content = new List<LogiComposerGetByNameDto>
                {
                    new LogiComposerGetByNameDto
                    {
                        Id = "89gl156bf65ed107d1202asd",
                        Name = "Test"
                    }
                }
            };
            _headers = new Dictionary<string, IEnumerable<string>>
            {
                { "Content-Type", new List<string> { "application/json" } },
                { "Accept", new List<string> { "application/xml" } }
            };
        }

        [Fact]
        public async Task GetLogiComposerByName_Success()
        {
            var svc = CreateServiceInstance(_logiAPICallHelper);
            _logiAPICallHelper.GetAuthHeader(_sessionId).Returns(_headers);
            _logiAPICallHelper.GetAsync<string>(Arg.Any<string>(), _headers).Returns(new LogiAPIResponseDTO<string> { IsSuccess = true, Result = _sessionId });
            _logiAPICallHelper.GetAsync<ComposerByName>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), LogiServiceTypeEnum.Composer).Returns(new LogiAPIResponseDTO<ComposerByName> {IsSuccess = true, Result = _customAttribute});
            var res = await svc.GetLogiComposerByName("Test",_sessionId);
            Assert.NotNull(res);
            Assert.True(res.IsSuccess);
        }

        private static LogiApiComposerService CreateServiceInstance(ILogiAPICallHelper logiAPICallHelper)
        {
            return new LogiApiComposerService(logiAPICallHelper);
        }

    }
}
