using EM.BusinessLogic.Workflow.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class WorkflowEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateJobPriorityToEnumTest()
        {
            var translator = new WorkflowEnumTranslator();
            var code = "Run immediately";
            var result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.Immediate, result);

            code = "Run ASAP";
            result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.ASAP, result);

            code = "Run with normal priority and is the dafault for job queue";
            result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.Normal, result);

            code = "Run with low priority for rpts submitted from Batch Console";
            result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.LowForBRSReports, result);

            code = "Run with low priority";
            result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.Low, result);

            code = "Run with lowest priority";
            result = translator.TranslateJobPriority(code);
            Assert.Equal(JobPriority.Lowest, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateJobPriorityFromEnumTest()
        {
            var translator = new WorkflowEnumTranslator();
            var code = JobPriority.Immediate;
            var result = translator.TranslateJobPriority(code);
            Assert.Equal("Run immediately", result);

            code = JobPriority.ASAP;
            result = translator.TranslateJobPriority(code);
            Assert.Equal("Run ASAP", result);

            code = JobPriority.Normal;
            result = translator.TranslateJobPriority(code);
            Assert.Equal("Run with normal priority and is the dafault for job queue", result);

            code = JobPriority.LowForBRSReports;
            result = translator.TranslateJobPriority(code);
            Assert.Equal("Run with low priority for rpts submitted from Batch Console", result);

            code = JobPriority.Low;
            result = translator.TranslateJobPriority(code);
            Assert.Equal("Run with low priority", result);

            code = JobPriority.Lowest;
            result = translator.TranslateJobPriority(code);
            Assert.Equal("Run with lowest priority", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateImportErrorTypeToEnumTest()
        {
            var translator = new WorkflowEnumTranslator();
            var code = ImportErrorType.MissingMandatoryValue;
            var result = translator.TranslateImportErrorType(code);
            Assert.Equal("M", result);

            code = ImportErrorType.ParentRecordNotFound;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("F", result);

            code = ImportErrorType.FieldContainsUnallowedValues;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("A", result);

            code = ImportErrorType.DatatypeInvalid;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("D", result);

            code = ImportErrorType.RecordNotFound;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("R", result);

            code = ImportErrorType.CustomErrorMessage;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("E", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateImportErrorTypeFromEnumTest()
        {
            var translator = new WorkflowEnumTranslator();
            var code = ImportErrorType.MissingMandatoryValue;
            var result = translator.TranslateImportErrorType(code);
            Assert.Equal("M", result);

            code = ImportErrorType.ParentRecordNotFound;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("F", result);

            code = ImportErrorType.FieldContainsUnallowedValues;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("A", result);

            code = ImportErrorType.DatatypeInvalid;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("D", result);

            code = ImportErrorType.RecordNotFound;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("R", result);

            code = ImportErrorType.CustomErrorMessage;
            result = translator.TranslateImportErrorType(code);
            Assert.Equal("E", result);
        }
    }
}
