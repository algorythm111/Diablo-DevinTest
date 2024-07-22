using NSubstitute;
using System;
using System.Net.Http;
using System.Net;
using Xunit;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Services.Controllers;
using System.Web.Http;

namespace EM.Tests.APIControllerTests
{
    public class BatchJobStatusControllerTests
    {       
        private readonly BatchJobStatusController _sut;
        private readonly IBatchJobStatusRepository _sutRepository;

        public BatchJobStatusControllerTests() {
            _sutRepository = Substitute.For<IBatchJobStatusRepository>();
            _sut = new BatchJobStatusController(_sutRepository)
            {
                Request = new HttpRequestMessage(),
                Configuration = new HttpConfiguration()
            };
        }
        
        [Fact]
        public void GetBatchReportData_ReturnsReportString()
        {
            // Arrange
            decimal batchNo = 123m;
            int companyId = 1;
            string expectedReport = "Report data";

            // Mock the SessionVars
            SessionVars.CompanyID = companyId;

            _sutRepository.GetBatchReportStringData(batchNo, companyId).Returns(expectedReport);

            // Act
            HttpResponseMessage response = _sut.GetBatchReportData(batchNo);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var actualContent = response.Content.ReadAsStringAsync().Result;
            Assert.NotEmpty(actualContent);
        }

        [Fact]
        public void GetBatchReportData_HandlesException()
        {
            // Arrange
            decimal batchNo = 0;
            int companyId = 0;

            // Mock the SessionVars
            SessionVars.CompanyID = companyId;

            _sutRepository.GetBatchReportStringData(batchNo, companyId).Returns(x => { throw new Exception(); });

            // Act
            HttpResponseMessage response = _sut.GetBatchReportData(batchNo);

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            var errorContent = response.Content.ReadAsAsync<HttpError>().Result;
            Assert.Equal("Something went wrong. Please try again after some time.", errorContent.Message);
        }

    }
    public static class SessionVars
    {
        public static int CompanyID { get; set; }
    }
}
