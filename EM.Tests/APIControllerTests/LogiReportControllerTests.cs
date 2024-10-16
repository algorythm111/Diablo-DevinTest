using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Services.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi;
using EM.Services.Controllers;
using EM.Services.Controllers.LogiApiControllers;
using EM.Services.Providers;
using EM.Tests.APIControllerTests;
using EM.Tests.Fixtures;
using NSubstitute;
using NSubstitute.Core;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiReportControllerTest : BaseTest
    {
        private readonly ILogiReportRepository _logiReportRepository;
        private readonly ILogiReportService _logiReportService;
        private readonly ILogiAccountService _logiAccountService;

        private const string SUID = "dfshsd";
        private const int RoleId = 22, CompanyId = 151300;

        public LogiReportControllerTest()
        {
            AutomapperFixture.Initialize();
            _logiReportRepository = Substitute.For<ILogiReportRepository>();
            _logiReportService = Substitute.For<ILogiReportService>();
            _logiAccountService = Substitute.For<ILogiAccountService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task Test_GetInfoForLogiReport_WithoutLogiReportId()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiReportRepository, _logiReportService, _logiAccountService);

            LogiReport logiReport = new LogiReport() { SessionId = SUID, CompanyId = CompanyId, Role = BusinessLogic.Enums.RoleEnum.Stock_Option_Admin };

            //Act
            var response = ctrl.GetInfoForLogiReport();
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
            Assert.Equal(logiReport.CompanyId, responseData.ToList());//.FirstOrDefault(x=>x.CompanyId == CompanyId));
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public void AccountControllerFail()
        {
            //Arrange

            //var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider);
            //_logiAccountService.AccountSession(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            //{
            //    IsSuccess = false,
            //    Result = "Session not created"
            //});

            ////Act
            //var result = ctrl.LogiAccountSession();

            ////Assert
            Assert.NotNull(null);
            //Assert.Equal("Bad Request", result.ReasonPhrase);
        }


        private static LogiReportController CreateCtrlInstance(ILogiReportRepository logiReportRepository, ILogiReportService logiReportService, 
            ILogiAccountService logiAccountService, string logiSessionId = "")
        {
            var req = new System.Net.Http.HttpRequestMessage();
            var ctrl = new LogiReportController(logiReportRepository, logiReportService, logiAccountService)
            {
                Request = req,
                Configuration = new HttpConfiguration(),

            };
            ctrl.Request.Properties.Add("SessionVars", new SessionValues { LogiSessionId = logiSessionId, SUID = SUID, RoleID = RoleId, CompanyID = CompanyId });

            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );

            return ctrl;
        }

        private async Task<string> ParseResponseData(HttpResponseMessage response)
        {
            return await response.Content.ReadAsStringAsync();
        }
    }
}
