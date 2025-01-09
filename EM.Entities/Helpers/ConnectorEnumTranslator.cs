using Datadog.Trace.Annotations;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport.Enums;
using System;

namespace EM.Entities.Helpers
{
    public class ConnectorEnumTranslator
    {
        [Trace]
        public TransferType TranslateTransferType(string code, bool manuallyQueued)
        {
            if (code.ToUpper().Trim() == "G" && manuallyQueued) return TransferType.ManualImport;
            if (code.ToUpper().Trim() == "P" && manuallyQueued) return TransferType.ManualExport;
            if (code.ToUpper().Trim() == "G" && !manuallyQueued) return TransferType.Import;
            if (code.ToUpper().Trim() == "P" && !manuallyQueued) return TransferType.Export;
            throw new ArgumentException("Cannot translate " + code + " to a TransferType enum");
        }

        [Trace]
        public TransferStatus TranslateTransferStatus(string code)
        {
            if (code == "Completed") return TransferStatus.Successful;
            if (code == "Failed") return TransferStatus.Failed;
            if (code == "Importing") return TransferStatus.InProgress;
            if (code == "None") return TransferStatus.Undefined;
            if (code == "Pending") return TransferStatus.Pending;
            if (code == "PreImporting") return TransferStatus.InProgress;
            if (code == "Transforming") return TransferStatus.InProgress;
            if (code == "WaitingCache") return TransferStatus.InProgress;
            if (code == "WaitingDependency") return TransferStatus.Waiting;
            if (code == "WaitingDelayed") return TransferStatus.Waiting;
            throw new ArgumentException("Cannot translate " + code + " to a TransferStatus enum");
        }

        [Trace]
        public ExportType TranslateExportType(string code)
        {
            if (code == "K") return ExportType.ToBroker;
            if (code == "E") return ExportType.ToIssuer;
            if (code == "B") return ExportType.ToBrokerAndIssuer;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateExportType(ExportType code)
        {
            if (code == ExportType.ToBroker) return "K";
            if (code == ExportType.ToIssuer) return "E";
            if (code == ExportType.ToBrokerAndIssuer) return "B";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ConnectorType TranslateConnectorType(string code)
        {
            if (code == "Broker") return ConnectorType.Broker;
            if (code == "Issuer") return ConnectorType.Issuer;
            if (code == "Provider") return ConnectorType.Provider;
            if (code == "None") return ConnectorType.None;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateConnectorType(ConnectorType code)
        {
            if (code == ConnectorType.Broker) return "Broker";
            if (code == ConnectorType.Issuer) return "Issuer";
            if (code == ConnectorType.Provider) return "Provider";
            if (code == ConnectorType.None) return "None";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ConnectorInterfaceType TranslateConnectorInterfaceType(string code)
        {
            if (code == "AutoEx") return ConnectorInterfaceType.AutoEx;
            if (code == "BDBI") return ConnectorInterfaceType.BDBI;
            if (code == "Boomi") return ConnectorInterfaceType.Boomi;
            if (code == "UDBI") return ConnectorInterfaceType.UDBI;
            if (code == "None") return ConnectorInterfaceType.None;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateConnectorInterfaceType(ConnectorInterfaceType code)
        {
            if (code == ConnectorInterfaceType.AutoEx) return "AutoEx";
            if (code == ConnectorInterfaceType.BDBI) return "BDBI";
            if (code == ConnectorInterfaceType.Boomi) return "Boomi";
            if (code == ConnectorInterfaceType.UDBI) return "UDBI";
            if (code == ConnectorInterfaceType.None) return "None";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ConnectorFilterType TranslateConnectorFilterType(string code)
        {
            if (code == "X") return ConnectorFilterType.Exclude;
            if (code == "I") return ConnectorFilterType.Include;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateConnectorFilterType(ConnectorFilterType code)
        {
            if (code == ConnectorFilterType.Exclude) return "X";
            if (code == ConnectorFilterType.Include) return "I";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ConnectorFilterCategory TranslateConnectorFilterCategory(string code)
        {
            if (code == "Participant - Branch") return ConnectorFilterCategory.ParticipantBranch;
            if (code == "Participant - Compensation Source") return ConnectorFilterCategory.ParticipantCompensationSource;
            if (code == "Participant - Department") return ConnectorFilterCategory.ParticipantDepartment;
            if (code == "Participant - Section") return ConnectorFilterCategory.ParticipantSection;
            if (code == "Participant - Security Holder Category") return ConnectorFilterCategory.ParticipantSecurityHolderCategory;
            if (code == "Participant - Subsidiary") return ConnectorFilterCategory.ParticipantSubsidiary;
            if (code == "Participant - User Code 1") return ConnectorFilterCategory.ParticipantUserCode1;
            if (code == "Participant - User Code 2") return ConnectorFilterCategory.ParticipantUserCode2;
            if (code == "Participant - User Code 3") return ConnectorFilterCategory.ParticipantUserCode3;
            if (code == "Participant - User Code 4") return ConnectorFilterCategory.ParticipantUserCode4;
            if (code == "Participant - User Code 5") return ConnectorFilterCategory.ParticipantUserCode5;
            if (code == "Participant - User Code 6") return ConnectorFilterCategory.ParticipantUserCode6;
            if (code == "Participant - User Code 7") return ConnectorFilterCategory.ParticipantUserCode7;
            if (code == "Participant - User Code 8") return ConnectorFilterCategory.ParticipantUserCode8;
            if (code == "Participant - User Code 9") return ConnectorFilterCategory.ParticipantUserCode9;
            if (code == "Participant - User Code 10") return ConnectorFilterCategory.ParticipantUserCode10;
            if (code == "Grant - Award Type") return ConnectorFilterCategory.GrantAwardType;
            if (code == "Grant - Award Label") return ConnectorFilterCategory.GrantAwardLabel;
            if (code == "Grant - Stock Option Plan") return ConnectorFilterCategory.StockOptionPlan;
            if (code == "Grant - Date Range") return ConnectorFilterCategory.GrantDateRange;
            if (code == "Grant - Status") return ConnectorFilterCategory.GrantStatus;
            if (code == "Grant - Field 1") return ConnectorFilterCategory.GrantField1;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateConnectorFilterCategory(ConnectorFilterCategory code)
        {
            if (code == ConnectorFilterCategory.ParticipantBranch) return "Participant - Branch";
            if (code == ConnectorFilterCategory.ParticipantCompensationSource) return "Participant - Compensation Source";
            if (code == ConnectorFilterCategory.ParticipantDepartment) return "Participant - Department";
            if (code == ConnectorFilterCategory.ParticipantSection) return "Participant - Section";
            if (code == ConnectorFilterCategory.ParticipantSecurityHolderCategory) return "Participant - Security Holder Category";
            if (code == ConnectorFilterCategory.ParticipantSubsidiary) return "Participant - Subsidiary";
            if (code == ConnectorFilterCategory.ParticipantUserCode1) return "Participant - User Code 1";
            if (code == ConnectorFilterCategory.ParticipantUserCode2) return "Participant - User Code 2";
            if (code == ConnectorFilterCategory.ParticipantUserCode3) return "Participant - User Code 3";
            if (code == ConnectorFilterCategory.ParticipantUserCode4) return "Participant - User Code 4";
            if (code == ConnectorFilterCategory.ParticipantUserCode5) return "Participant - User Code 5";
            if (code == ConnectorFilterCategory.ParticipantUserCode6) return "Participant - User Code 6";
            if (code == ConnectorFilterCategory.ParticipantUserCode7) return "Participant - User Code 7";
            if (code == ConnectorFilterCategory.ParticipantUserCode8) return "Participant - User Code 8";
            if (code == ConnectorFilterCategory.ParticipantUserCode9) return "Participant - User Code 9";
            if (code == ConnectorFilterCategory.ParticipantUserCode10) return "Participant - User Code 10";
            if (code == ConnectorFilterCategory.GrantAwardType) return "Grant - Award Type";
            if (code == ConnectorFilterCategory.GrantAwardLabel) return "Grant - Award Label";
            if (code == ConnectorFilterCategory.StockOptionPlan) return "Grant - Stock Option Plan";
            if (code == ConnectorFilterCategory.GrantDateRange) return "Grant - Date Range";
            if (code == ConnectorFilterCategory.GrantStatus) return "Grant - Status";
            if (code == ConnectorFilterCategory.GrantField1) return "Grant - Field 1";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateTransferRequestType(TransferRequestType type)
        {
            switch (type)
            {
                case TransferRequestType.Validate:
                    return "V";
                case TransferRequestType.Import:
                    return "I";
                default:
                    throw new ArgumentException("Could not translate TransferRequestType enum to code for " + type);
            }
        }

        [Trace]
        public string TranslateTransferQueueState(TransferQueueState state)
        {
            switch (state)
            {
                case TransferQueueState.None:
                    return "None";
                case TransferQueueState.WaitingDependency:
                    return "Waiting Dependency";
                case TransferQueueState.WaitingCache:
                    return "Waiting Cache";
                case TransferQueueState.Pending:
                    return "Pending";
                case TransferQueueState.Transforming:
                    return "Transforming";
                case TransferQueueState.PreImporting:
                    return "Pre-Importing";
                case TransferQueueState.Importing:
                    return "Importing";
                case TransferQueueState.Completed:
                    return "Completed";
                case TransferQueueState.Failed:
                    return "Failed";
                case TransferQueueState.WaitingDelayed:
                    return "Waiting Delayed";
                default:
                    throw new ArgumentException("Unsupported value for " + state);
            }
        }
    }
}
