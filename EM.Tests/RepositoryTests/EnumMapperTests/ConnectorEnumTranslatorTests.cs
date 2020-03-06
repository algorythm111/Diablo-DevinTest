using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class ConnectorEnumTranslatorTests
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferTypeToEnumTest()
        {
            var translator = new ConnectorEnumTranslator();
            var code = "P";
            var result = translator.TranslateTransferType(code,true);
            Assert.Equal(TransferType.ManualExport, result);

            code = "G";
            result = translator.TranslateTransferType(code,true);
            Assert.Equal(TransferType.ManualImport, result);

            code = "P";
            result = translator.TranslateTransferType(code, true);
            Assert.Equal(TransferType.Import, result);

            code = "G";
            result = translator.TranslateTransferType(code, true);
            Assert.Equal(TransferType.Export, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransferStatusToEnumTEst()
        {
            var translator = new ConnectorEnumTranslator();
            var code = "Completed";
            var result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Successful, result);

            code = "Failed";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Failed, result);

            code = "Importing";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "None";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Undefined, result);

            code = "Pending";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Pending, result);

            code = "PreImporting";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "Transforming";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "WaitingCache";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.InProgress, result);

            code = "WaitingDependency";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Waiting, result);

            code = "WaitingDelayed";
            result = translator.TranslateTransferStatus(code);
            Assert.Equal(TransferStatus.Waiting, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeToEnumTest()
        {
            var translator = new ConnectorEnumTranslator();
            var code = "K";
            var result = translator.TranslateExportType(code);
            Assert.Equal(ExportType.ToBroker, result);

            code = "E";
            result = translator.TranslateExportType(code);
            Assert.Equal(ExportType.ToIssuer, result);

            code = "B";
            result = translator.TranslateExportType(code);
            Assert.Equal(ExportType.ToBrokerAndIssuer, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExportTypeFromEnumTest()
        {
            var translator = new ConnectorEnumTranslator();
            var code = ExportType.ToBroker;
            var result = translator.TranslateExportType(code);
            Assert.Equal("K", result);

            code = ExportType.ToIssuer;
            result = translator.TranslateExportType(code);
            Assert.Equal("E", result);

            code = ExportType.ToBrokerAndIssuer;
            result = translator.TranslateExportType(code);
            Assert.Equal("B", result);
        }
    }
}
