using System;
using EM.BusinessLogic.Integrations.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class IntegrationEnumTranslator
    {
        [Transaction]
        public IntegrationType TranslateIntegrationType(string code)
        {
            if (code.ToUpper().Trim() == "IMPORT") return IntegrationType.Import;
            throw new ArgumentException("Cannot translate " + code + " to a IntegrationType enum");
        }

        [Transaction]
        public string TranslateIntegrationType(IntegrationType code)
        {
            if (code == IntegrationType.Import) return "Import";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public IntegrationStatus TranslateIntegrationStatus(string code)
        {
            if (code.ToUpper().Trim() == "INTEGRATION DISABLED") return IntegrationStatus.IntegrationDisabled;
            if (code.ToUpper().Trim() == "STARTED") return IntegrationStatus.Started;
            if (code.ToUpper().Trim() == "NO DATA TO PROCESS") return IntegrationStatus.NoDataToProcess;
            if (code.ToUpper().Trim() == "DATA SET IS EMPTY") return IntegrationStatus.DataSetIsEmpty;
            if (code.ToUpper().Trim() == "COMPLETED WITH ERRORS") return IntegrationStatus.CompletedWithErrors;
            if (code.ToUpper().Trim() == "COMPLETED") return IntegrationStatus.Completed;
            if (code.ToUpper().Trim() == "FAILED") return IntegrationStatus.Failed;
            throw new ArgumentException("Cannot translate " + code + " to a IntegrationType enum");
        }

        [Transaction]
        public string TranslateIntegrationStatus(IntegrationStatus code)
        {
            if (code == IntegrationStatus.IntegrationDisabled) return "Integration Disabled";
            if (code == IntegrationStatus.Started) return "Started";
            if (code == IntegrationStatus.NoDataToProcess) return "No Data to Process";
            if (code == IntegrationStatus.DataSetIsEmpty) return "Data Set is Empty";
            if (code == IntegrationStatus.CompletedWithErrors) return "Completed with Errors";
            if (code == IntegrationStatus.Completed) return "Completed";
            if (code == IntegrationStatus.Failed) return "Failed";
            throw new ArgumentException("Unsupported value for " + code);
        }
    }
}
