using EM.BusinessLogic.Connectors.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class ConnectorEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferTypeToEnumTest()
        {
            var code = "P";
            var result = ConnectorEnumTranslator.TranslateTransferType(code,true);
            Assert.Equal(TransferType.ManualExport, result);

            code = "G";
            result = ConnectorEnumTranslator.TranslateTransferType(code,true);
            Assert.Equal(TransferType.ManualImport, result);

            code = "P";
            result = ConnectorEnumTranslator.TranslateTransferType(code, false);
            Assert.Equal(TransferType.Export, result);

            code = "G";
            result = ConnectorEnumTranslator.TranslateTransferType(code, false);
            Assert.Equal(TransferType.Import, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferStatusToEnumTEst()
        {
            var code = "Completed";
            var result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Successful, result);

            code = "Failed";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Failed, result);

            code = "Importing";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "None";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Undefined, result);

            code = "Pending";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Pending, result);

            code = "PreImporting";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "Transforming";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "WaitingCache";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "WaitingDependency";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Waiting, result);

            code = "WaitingDelayed";
            result = ConnectorEnumTranslator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Waiting, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeToEnumTest()
        {
            var code = "K";
            var result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal(ExportType.ToBroker, result);

            code = "E";
            result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal(ExportType.ToIssuer, result);

            code = "B";
            result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal(ExportType.ToBrokerAndIssuer, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeFromEnumTest()
        {
            var code = ExportType.ToBroker;
            var result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal("K", result);

            code = ExportType.ToIssuer;
            result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal("E", result);

            code = ExportType.ToBrokerAndIssuer;
            result = ConnectorEnumTranslator.TranslateExportType(code);
            Assert.Equal("B", result);
        }
    }
}
