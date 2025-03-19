using EM.BusinessLogic.Connectors.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class ConnectorEnumTranslatorTests
    {
        [Theory]
        [InlineData("P", true, TransferType.ManualExport)]
        [InlineData("G", true, TransferType.ManualImport)]
        [InlineData("P", false, TransferType.Export)]
        [InlineData("G", false, TransferType.Import)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferTypeToEnumTest(string code, bool isManual, TransferType expected)
        {
            var result = ConnectorEnumTranslator.TranslateTransferType(code, isManual);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("Completed", false, TransferStatus.Successful)]
        [InlineData("Completed", true, TransferStatus.CompletedWithErrors)]
        [InlineData("Failed", false, TransferStatus.Failed)]
        [InlineData("Importing", false, TransferStatus.InProgress)]
        [InlineData("None", false, TransferStatus.Undefined)]
        [InlineData("Pending", false, TransferStatus.Pending)]
        [InlineData("PreImporting", false, TransferStatus.InProgress)]
        [InlineData("Transforming", false, TransferStatus.InProgress)]
        [InlineData("WaitingCache", false, TransferStatus.InProgress)]
        [InlineData("WaitingDependency", false, TransferStatus.Waiting)]
        [InlineData("WaitingDelayed", false, TransferStatus.Waiting)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferStatusToEnumTest(string code, bool hasErrors, TransferStatus expected)
        {
            var result = ConnectorEnumTranslator.TranslateTransferStatus(code, hasErrors);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("K", ExportType.ToBroker)]
        [InlineData("E", ExportType.ToIssuer)]
        [InlineData("B", ExportType.ToBrokerAndIssuer)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeToEnumTest(string code, ExportType expected)
        {
            var result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(ExportType.ToBroker, "K")]
        [InlineData(ExportType.ToIssuer, "E")]
        [InlineData(ExportType.ToBrokerAndIssuer, "B")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeFromEnumTest(ExportType code, string expected)
        {
            var result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal(expected, result);
        }
    }
}
