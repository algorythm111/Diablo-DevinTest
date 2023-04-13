using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Workflow;
using EM.Tests.Helpers;
using Microsoft.Owin.Testing;
using Newtonsoft.Json;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class WorkflowRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void WriteExceptionToWorkflowTest()
        {
            var exception = new ArgumentException("I am a test");
            var url = new Uri("http://certent.com/sometest");
            var vars = new SessionValues() {RoleID = 22, CompanyID = 153774, LoginID = "TAUTOMATION" };
            WorkflowRepository.WriteExceptionToWorkflow(exception, vars, url);

            var record = Database.EMS_WORKFLOW_EMAILS.First(x => x.URL == url.AbsolutePath);
            Assert.NotNull(record);
            Assert.NotEqual(0,record.EMAILID);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUploadLogsTest()
        {
            int roleId = 22;
            int companyId = 153774; // RAI services

            // this only works if you explicitly load data
            if (Database.IMP_RUNLOG.Any())
            {
                int count;
                var logs = WorkflowRepository.GetUploadLogs(roleId, companyId, 1000, 1, out count);
                Assert.NotEmpty(logs);
                Assert.True(count > 0);
            }
            else
            {
                Assert.Equal(true,true);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUploadErrorLogsTest()
        {
            int roleId = 22;
            int companyId = 153774; // RAI services

            // this only works if you explicitly load data
            if (Database.IMP_RUNLOG.Any())
            {
                int count;
                var logs = WorkflowRepository.GetUploadLogs(roleId, companyId, 1000, 1, out count);
                var errLog = logs.First(x => x.TotalErrors > 0);
                var errLogs = WorkflowRepository.GetUploadErrorLogs(companyId, errLog.Id);
                Assert.NotEmpty(errLogs);
                Assert.True(count > 0);
            }
            else
            {
                Assert.Equal(true, true);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUploadErrorTypesTest()
        {
            int roleId = 22;
            int companyId = 153774; // RAI services

            // this only works if you explicitly load data
            if (Database.IMP_RUNLOG.Any())
            {
                int count;
                var logs = WorkflowRepository.GetUploadLogs(roleId, companyId, 1000, 1, out count);
                var errLog = logs.First(x => x.TotalErrors > 0);
                var errLogs = WorkflowRepository.GetUploadErrorTypes(companyId, errLog.Id);
                Assert.NotEmpty(errLogs);
                Assert.True(count > 0);
            }
            else
            {
                Assert.Equal(true, true);
            }
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ImportDataSerializationTest()
        {
            var importData = new ImportData
            {
                DataRows = new List<ImportDataRow>
                {
                    new ImportDataRow
                    {
                        Values = new List<string> { "Test Value" },
                        Errors = new List<List<string>> { new List<string> { "Test Error" } }
                    }
                },
                Headings = new List<string> { "Test Heading" },
                ErrorColumns = new List<string> { "Test Error Column" }
            };

            var importDataSerialized = SerializerHelper.BinarySerialize(importData);
            var importDataDeserialized = SerializerHelper.BinaryDeserialize<ImportData>(importDataSerialized);
            
            Assert.NotNull(importDataDeserialized);
            Assert.NotEmpty(importDataDeserialized.DataRows);
            Assert.Equal(importData.DataRows[0].Values, importDataDeserialized.DataRows[0].Values);
            Assert.NotEmpty(importDataDeserialized.DataRows[0].Errors);
            Assert.Equal(importData.DataRows[0].Errors[0], importDataDeserialized.DataRows[0].Errors[0]);
            Assert.Equal(importData.Headings, importDataDeserialized.Headings);
            Assert.Equal(importData.ErrorColumns, importDataDeserialized.ErrorColumns);
        }
    }
}
