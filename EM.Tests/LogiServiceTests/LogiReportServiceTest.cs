using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Services.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Report.Interfaces;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiReportServiceTest : BaseTest
    {
        private readonly ILogiApiReportService _logiApiReportService;
        private readonly ILogiReportRepository _logiReportRepository;
        private readonly ILogiGroupRepository _logiGroupRepository;
        private readonly ILogiProjectService _logiProjectService;
        private readonly ILogiFileService _logiFileService;
        private readonly LogiReportService _logiReportService;
        private const int USER_ID = 1;
        private const string SESSIONID = "dsafg";
        private const int COMPANYID = 151300;
        private const int ROLEID = 22;

        public LogiReportServiceTest()
        {
            _logiApiReportService = Substitute.For<ILogiApiReportService>();
            _logiReportRepository = Substitute.For<ILogiReportRepository>();
            _logiGroupRepository = Substitute.For<ILogiGroupRepository>();
            _logiProjectService = Substitute.For<ILogiProjectService>();
            _logiFileService = Substitute.For<ILogiFileService>();
            _logiReportService = CreateInstance(_logiApiReportService, _logiReportRepository,
                _logiGroupRepository, _logiProjectService, _logiFileService);
        }


        [Fact]
        public async Task AssignReportRolePrivilegesSuccess()
        {
            // Arrange
            var logiReportResults = GetLogiRoleReportResult();
            _logiReportRepository.GetSystemGeneratedRoleReportsAsync().Returns(logiReportResults);
            var privileges = GetLogiPrivilegeDataDto();
            _logiApiReportService.GetPrivileges().Returns(new LogiAPIResponseDTO<IList<LogiPrivilegeDataDto>>() { IsSuccess = true, Result = privileges });
            var logiFileDataDto = GetFileDataDto();
            _logiApiReportService.GetFilePrivileges(Arg.Any<string>()).
                Returns(new LogiAPIResponseDTO<LogiFileDataDto>() { IsSuccess = true, Result = logiFileDataDto });
            _logiApiReportService.AssignRolePrivileges(Arg.Any<LogiSetPrivilegesOptionsDto>(), Arg.Any<string>()).
                Returns(new LogiAPIResponseDTO<bool>() { IsSuccess = true, Result = true });
            var saveResults = Substitute.For<ISaveResult>();
            saveResults.Successful.Returns(true);
            _logiReportRepository.UpdateSyncReportPrivilegeflag(Arg.Any<decimal>(), Arg.Any<List<decimal>>(), Arg.Any<decimal>()).
                Returns(saveResults);

            // Act
            var result = await _logiReportService.AssignReportRolePrivileges(USER_ID);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task AssignReportRolePrivilegesNotSuccess()
        {
            // Arrange
            var result = await _logiReportService.AssignReportRolePrivileges(USER_ID);

            // Assert
            Assert.False(result.IsSuccess);
        }

        [Fact]
        public void IsReportToRolePrivilegeAllocationSyncedToLogiSuccess()
        {
            //Arrange
            _logiReportRepository.IsReportToRolePrivilegeSyncToLogiNeeded().Returns(true);

            // Act
            var result = _logiReportService.IsReportToRolePrivilegeAllocationSyncedToLogi();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test Data for List of LogiRoleReportResult
        /// </summary>
        /// <returns></returns>
        private IList<LogiRoleReportResult> GetLogiRoleReportResult()
        {
            return new List<LogiRoleReportResult>() {
                        new LogiRoleReportResult(){LogiReportId="1", ReportId=1, RoleIds=new List<decimal>(){1,2,3 } },
                        new LogiRoleReportResult(){LogiReportId="2", ReportId=2, RoleIds=new List<decimal>(){1,2,3 } }
            };
        }
        /// <summary>
        /// Test Data for List of LogiPrivilegeDataDto
        /// </summary>
        /// <returns></returns>
        private IList<LogiPrivilegeDataDto> GetLogiPrivilegeDataDto()
        {
            return new List<LogiPrivilegeDataDto>() {
                        new LogiPrivilegeDataDto(){CategoryName="A",Id=Guid.NewGuid(), Name="A", DisplayName="A" },
                        new LogiPrivilegeDataDto(){CategoryName="B",Id=Guid.NewGuid(), Name="B", DisplayName="B" }
            };
        }
        /// <summary>
        /// Test Data for LogiFileDataDto
        /// </summary>
        /// <returns></returns>
        private LogiFileDataDto GetFileDataDto()
        {
            return new LogiFileDataDto()
            {
                Privileges = new List<LogiPrivilegeAssignmentDataDto>() {
                                    new LogiPrivilegeAssignmentDataDto(){
                                        Assignee=new LogiGetMemberInfoDto(){
                                            DisplayName="A", Id=Guid.NewGuid(), Name="A" },
                                    }
                }
            };
        }
        /// <summary>
        /// Create Instance
        /// </summary>
        /// <param name="reportService"></param>
        /// <param name="reportRepository"></param>
        /// <param name="logiGroupRepository"></param>
        /// <param name="logiProjectService"></param>
        /// <param name="logiFileService"></param>
        /// <returns></returns>
        private static LogiReportService CreateInstance(ILogiApiReportService reportService, ILogiReportRepository reportRepository,
            ILogiGroupRepository logiGroupRepository, ILogiProjectService logiProjectService, ILogiFileService logiFileService)
        {
            return new LogiReportService(reportService, reportRepository, logiGroupRepository, logiProjectService, logiFileService);
        }

        /// <summary>
        /// Test Data for LogiProjectDataDto
        /// </summary>
        /// <returns></returns>
        private LogiProjectDTO GetLogiProjectDto()
        {
            return new LogiProjectDTO(Guid.Empty);
        }

        [Fact]
        public async Task GetAllReportsFromManagedDashboard_Success()
        {
            // Arrange
            var result = await _logiReportService.GetAllReportsFromManagedDashboard(GetLogiProjectDto(), SESSIONID, USER_ID, COMPANYID, ROLEID);

            // Assert
            Assert.False(result.IsSuccess);
        }
    }
}
