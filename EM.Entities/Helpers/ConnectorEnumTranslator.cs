using Datadog.Trace.Annotations;
using EM.BusinessLogic.Connectors.Enums;
using System;

namespace EM.Entities.Helpers
{
    public static class ConnectorEnumTranslator
    {
        [Trace]
        public static TransferType TranslateTransferType(string code, bool manuallyQueued)
        {
            switch (code.ToUpper().Trim())
            {
                case "G":
                    return manuallyQueued ? TransferType.ManualImport : TransferType.Import;
                case "P":
                    return manuallyQueued ? TransferType.ManualExport : TransferType.Export;
                default:
                    throw new ArgumentException("Cannot translate " + code + " to a TransferType enum");
            }
        }

        [Trace]
        public static TransferStatus TranslateTransferStatus(string code, bool hasErrors)
        {
            if (code == "Completed")
            {
                if(hasErrors)
                {
                    return TransferStatus.CompletedWithErrors;
                }
                return TransferStatus.Successful;
            }
            else if (code == "Failed")
            {
                return TransferStatus.Failed;
            }
            else if (code == "Importing" || code == "PreImporting" || code == "Transforming" || code == "WaitingCache")
            {
                return TransferStatus.InProgress;
            }
            else if (code == "None")
            {
                return TransferStatus.Undefined;
            }
            else if (code == "Pending")
            {
                return TransferStatus.Pending;
            }
            else if (code == "WaitingDependency" || code == "WaitingDelayed")
            {
                return TransferStatus.Waiting;
            }
            else
            {
                throw new ArgumentException("Cannot translate " + code + " to a TransferStatus enum");
            }
        }

        [Trace]
        public static ExportType TranslateExportType(string code)
        {
            switch (code)
            {
                case "K":
                    return ExportType.ToBroker;
                case "E":
                    return ExportType.ToIssuer;
                case "B":
                    return ExportType.ToBrokerAndIssuer;
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateExportType(ExportType code)
        {
            switch (code)
            {
                case ExportType.ToBroker:
                    return "K";
                case ExportType.ToIssuer:
                    return "E";
                case ExportType.ToBrokerAndIssuer:
                    return "B";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static ConnectorType TranslateConnectorType(string code)
        {
            switch (code)
            {
                case "Broker":
                    return ConnectorType.Broker;
                case "Issuer":
                    return ConnectorType.Issuer;
                case "Provider":
                    return ConnectorType.Provider;
                case "CommonIssuer":
                    return ConnectorType.CommonIssuer;
                case "None":
                    return ConnectorType.None;
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateConnectorType(ConnectorType code)
        {
            switch (code)
            {
                case ConnectorType.Broker:
                    return "Broker";
                case ConnectorType.Issuer:
                    return "Issuer";
                case ConnectorType.Provider:
                    return "Provider";
                case ConnectorType.CommonIssuer:
                    return "CommonIssuer";
                case ConnectorType.None:
                    return "None";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static ConnectorInterfaceType TranslateConnectorInterfaceType(string code)
        {
            switch (code)
            {
                case "AutoEx":
                    return ConnectorInterfaceType.AutoEx;
                case "BDBI":
                    return ConnectorInterfaceType.BDBI;
                case "Boomi":
                    return ConnectorInterfaceType.Boomi;
                case "UDBI":
                    return ConnectorInterfaceType.UDBI;
                case "None":
                    return ConnectorInterfaceType.None;
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateConnectorInterfaceType(ConnectorInterfaceType code)
        {
            switch (code)
            {
                case ConnectorInterfaceType.AutoEx:
                    return "AutoEx";
                case ConnectorInterfaceType.BDBI:
                    return "BDBI";
                case ConnectorInterfaceType.Boomi:
                    return "Boomi";
                case ConnectorInterfaceType.UDBI:
                    return "UDBI";
                case ConnectorInterfaceType.None:
                    return "None";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static ConnectorFilterType TranslateConnectorFilterType(string code)
        {
            switch (code)
            {
                case "X":
                    return ConnectorFilterType.Exclude;
                case "I":
                    return ConnectorFilterType.Include;
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateConnectorFilterType(ConnectorFilterType code)
        {
            switch (code)
            {
                case ConnectorFilterType.Exclude:
                    return "X";
                case ConnectorFilterType.Include:
                    return "I";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static ConnectorFilterCategory TranslateConnectorFilterCategory(string code)
        {
            switch (code)
            {
                case "Participant - Branch":
                    return ConnectorFilterCategory.ParticipantBranch;
                case "Participant - Compensation Source":
                    return ConnectorFilterCategory.ParticipantCompensationSource;
                case "Participant - Department":
                    return ConnectorFilterCategory.ParticipantDepartment;
                case "Participant - Section":
                    return ConnectorFilterCategory.ParticipantSection;
                case "Participant - Security Holder Category":
                    return ConnectorFilterCategory.ParticipantSecurityHolderCategory;
                case "Participant - Subsidiary":
                    return ConnectorFilterCategory.ParticipantSubsidiary;
                case "Participant - User Code 1":
                    return ConnectorFilterCategory.ParticipantUserCode1;
                case "Participant - User Code 2":
                    return ConnectorFilterCategory.ParticipantUserCode2;
                case "Participant - User Code 3":
                    return ConnectorFilterCategory.ParticipantUserCode3;
                case "Participant - User Code 4":
                    return ConnectorFilterCategory.ParticipantUserCode4;
                case "Participant - User Code 5":
                    return ConnectorFilterCategory.ParticipantUserCode5;
                case "Participant - User Code 6":
                    return ConnectorFilterCategory.ParticipantUserCode6;
                case "Participant - User Code 7":
                    return ConnectorFilterCategory.ParticipantUserCode7;
                case "Participant - User Code 8":
                    return ConnectorFilterCategory.ParticipantUserCode8;
                case "Participant - User Code 9":
                    return ConnectorFilterCategory.ParticipantUserCode9;
                case "Participant - User Code 10":
                    return ConnectorFilterCategory.ParticipantUserCode10;
                case "Grant - Award Type":
                    return ConnectorFilterCategory.GrantAwardType;
                case "Grant - Award Label":
                    return ConnectorFilterCategory.GrantAwardLabel;
                case "Grant - Stock Option Plan":
                    return ConnectorFilterCategory.StockOptionPlan;
                case "Grant - Date Range":
                    return ConnectorFilterCategory.GrantDateRange;
                case "Grant - Status":
                    return ConnectorFilterCategory.GrantStatus;
                case "Grant - Field 1":
                    return ConnectorFilterCategory.GrantField1;
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateConnectorFilterCategory(ConnectorFilterCategory code)
        {
            switch (code)
            {
                case ConnectorFilterCategory.ParticipantBranch:
                    return "Participant - Branch";
                case ConnectorFilterCategory.ParticipantCompensationSource:
                    return "Participant - Compensation Source";
                case ConnectorFilterCategory.ParticipantDepartment:
                    return "Participant - Department";
                case ConnectorFilterCategory.ParticipantSection:
                    return "Participant - Section";
                case ConnectorFilterCategory.ParticipantSecurityHolderCategory:
                    return "Participant - Security Holder Category";
                case ConnectorFilterCategory.ParticipantSubsidiary:
                    return "Participant - Subsidiary";
                case ConnectorFilterCategory.ParticipantUserCode1:
                    return "Participant - User Code 1";
                case ConnectorFilterCategory.ParticipantUserCode2:
                    return "Participant - User Code 2";
                case ConnectorFilterCategory.ParticipantUserCode3:
                    return "Participant - User Code 3";
                case ConnectorFilterCategory.ParticipantUserCode4:
                    return "Participant - User Code 4";
                case ConnectorFilterCategory.ParticipantUserCode5:
                    return "Participant - User Code 5";
                case ConnectorFilterCategory.ParticipantUserCode6:
                    return "Participant - User Code 6";
                case ConnectorFilterCategory.ParticipantUserCode7:
                    return "Participant - User Code 7";
                case ConnectorFilterCategory.ParticipantUserCode8:
                    return "Participant - User Code 8";
                case ConnectorFilterCategory.ParticipantUserCode9:
                    return "Participant - User Code 9";
                case ConnectorFilterCategory.ParticipantUserCode10:
                    return "Participant - User Code 10";
                case ConnectorFilterCategory.GrantAwardType:
                    return "Grant - Award Type";
                case ConnectorFilterCategory.GrantAwardLabel:
                    return "Grant - Award Label";
                case ConnectorFilterCategory.StockOptionPlan:
                    return "Grant - Stock Option Plan";
                case ConnectorFilterCategory.GrantDateRange:
                    return "Grant - Date Range";
                case ConnectorFilterCategory.GrantStatus:
                    return "Grant - Status";
                case ConnectorFilterCategory.GrantField1:
                    return "Grant - Field 1";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Trace]
        public static string TranslateTransferRequestType(TransferEditRequestType type)
        {
            switch (type)
            {
                case TransferEditRequestType.Validate:
                    return "V";
                case TransferEditRequestType.Import:
                    return "I";
                default:
                    throw new ArgumentException("Could not translate TransferRequestType enum to code for " + type);
            }
        }
    }
}
