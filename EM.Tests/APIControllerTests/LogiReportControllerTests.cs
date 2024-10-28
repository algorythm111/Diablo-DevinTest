using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Services.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi;
using EM.DTO.Reports;
using EM.Entities.Repositories;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Services.Controllers.LogiApiControllers;
using EM.Services.Providers;
using EM.Tests.APIControllerTests;
using EM.Tests.Fixtures;
using NSubstitute;
using NSubstitute.Core;
using System;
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

        private const string SUID = "dfshsd", logiReportId = "b8aa1929-f0e6-4135-93c2-c84737d9f411";
        private const int RoleId = 22, CompanyId = 151300, UserId = 6929701, ReportId = 1;

        public LogiReportControllerTest()
        {
            AutomapperFixture.Initialize();
            _logiReportRepository = Substitute.For<ILogiReportRepository>();
            _logiReportService = Substitute.For<ILogiReportService>();
            _logiAccountService = Substitute.For<ILogiAccountService>();
        }

        [Trait("TestCategory", "UnitTest")]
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
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task Test_GetInfoForLogiReport_WithLogiReportId()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiReportRepository, _logiReportService, _logiAccountService);
            _logiReportRepository.GetLogiReportDetails(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>())
                .Returns(new LogiReport { ReportId = 1, LogiReportId = logiReportId, Name = "Name and Address",
                    CompanyId = CompanyId, Role = BusinessLogic.Enums.RoleEnum.Stock_Option_Admin });
            //Act
            var response = ctrl.GetInfoForLogiReport(logiReportId);
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task Test_GetAllLogiReports()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiReportRepository, _logiReportService, _logiAccountService);

            _logiReportRepository.GetLogiReportDetails(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>())
                .Returns(new LogiReport { LogiReportId = "", CompanyId = CompanyId, Role = (BusinessLogic.Enums.RoleEnum)RoleId, ReportId = 1 });
            //Act
            var response = ctrl.GetAllLogiReports();
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task Test_UpdateFavoriteReport()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiReportRepository, _logiReportService, _logiAccountService);
            LogiReportDTO logiReport = new LogiReportDTO()
            {
                UserId = UserId,
                CompanyId = CompanyId,
                Role = (int)BusinessLogic.Enums.RoleEnum.Stock_Option_Admin,
                ReportId = ReportId,
                IsFavorite = true
            };
            _logiReportRepository.UpdateFavoriteReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>())
                .Returns(new SaveResult { RecordsChanged = 1 });

            //Act
            var response = ctrl.UpdateFavoriteReport(logiReport);
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task Test_GetAllReportsFromManagedDashboard()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiReportRepository, _logiReportService, _logiAccountService);
            LogiProjectDataDto logiProjectDataDto = new LogiProjectDataDto { Id = new System.Guid("81b91ebc-5906-474a-b679-ef14524dd6d6") };
            _logiAccountService.GetDefaultProject()
                .Returns(logiProjectDataDto);

            //Act
            var response = await ctrl.GetAllReportsFromManagedDashboard();
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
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
            ctrl.Request.Properties.Add("SessionVars", new SessionValues { LogiSessionId = logiSessionId, SUID = SUID, RoleID = RoleId, CompanyID = CompanyId, UserID = UserId });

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
