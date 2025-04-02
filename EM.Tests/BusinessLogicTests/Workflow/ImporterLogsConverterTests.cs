using AutoFixture;
using EM.BusinessLogic.Workflow;
using EM.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Workflow
{
    public class ImporterLogsConverterTests
    {
        private readonly Fixture fixtures = AutoFixtureHelper.GetFixture();

        [Theory]
        [InlineData("completed ", 0, "Completed")]
        [InlineData("COMPLETED", 1, "Completed With Errors")]
        [InlineData(null, 0, null)]
        [Trait("TestCategory", "UnitTest")]
        public void ConvertToStatusLog_ValidInput_ReturnsExpectedStatusLog(string status, int totalErrors, string expectedStatus)
        {
            var queryResult = fixtures.Create<ImportStatusLogQueryResult>();
            queryResult.Status = status ?? queryResult.Status;
            queryResult.TotalErrors = totalErrors;

            var result = ImportLogsConverter.ConvertToStatusLog(queryResult);

            result.Should().BeEquivalentTo(queryResult, options => options
                .Excluding(r => r.Status)
                .Excluding(r => r.TotalErrors));
            result.Status.Should().Be(expectedStatus ?? queryResult.Status);
            result.TotalErrors.Should().Be(totalErrors);
        }
    }
}
