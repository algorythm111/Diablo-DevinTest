using System;
using EM.BusinessLogic.Workflow.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class WorkflowEnumTranslator
    {
        [Transaction]
        public JobPriority TranslateJobPriority(string code)
        {
            if (code.Trim() == "Run immediately") return JobPriority.Immediate;
            if (code.Trim() == "Run ASAP") return JobPriority.ASAP;
            if (code.Trim() == "Run with normal priority and is the dafault for job queue") return JobPriority.Normal;
            if (code.Trim() == "Run with low priority for rpts submitted from Batch Console") return JobPriority.LowForBRSReports;
            if (code.Trim() == "Run with low priority") return JobPriority.Low;
            if (code.Trim() == "Run with lowest priority") return JobPriority.Lowest;
            throw new ArgumentException("Cannot translate " + code + " to a JobPriority enum");
        }

        [Transaction]
        public string TranslateJobPriority(JobPriority code)
        {
            if (code == JobPriority.Immediate) return "Run immediately";
            if (code == JobPriority.ASAP) return "Run ASAP";
            if (code == JobPriority.Normal) return "Run with normal priority and is the dafault for job queue";
            if (code == JobPriority.LowForBRSReports) return "Run with low priority for rpts submitted from Batch Console";
            if (code == JobPriority.Low) return "Run with low priority";
            if (code == JobPriority.Lowest) return "Run with lowest priority";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public ImportErrorType TranslateImportErrorType(string code)
        {
            if (code.Trim() == "M") return ImportErrorType.MissingMandatoryValue;
            if (code.Trim() == "F") return ImportErrorType.ParentRecordNotFound;
            if (code.Trim() == "A") return ImportErrorType.FieldContainsUnallowedValues;
            if (code.Trim() == "D") return ImportErrorType.DatatypeInvalid;
            if (code.Trim() == "R") return ImportErrorType.RecordNotFound;
            if (code.Trim() == "E") return ImportErrorType.CustomErrorMessage;
            throw new ArgumentException("Cannot translate " + code + " to a ImportErrorType enum");
        }

        [Transaction]
        public string TranslateImportErrorType(ImportErrorType code)
        {
            if (code == ImportErrorType.MissingMandatoryValue) return "M";
            if (code == ImportErrorType.ParentRecordNotFound) return "F";
            if (code == ImportErrorType.FieldContainsUnallowedValues) return "A";
            if (code == ImportErrorType.DatatypeInvalid) return "D";
            if (code == ImportErrorType.RecordNotFound) return "R";
            if (code == ImportErrorType.CustomErrorMessage) return "E";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public bool TryTranslateWorkFlowItemCode(WorkFlowItemCode code, out string itemCode)
        {
            itemCode = null;
            if (code == WorkFlowItemCode.OptionGranted) itemCode = "OPTION_GRANTED";
            if (code == WorkFlowItemCode.RsAwardGranted) itemCode = "RSAWARD_GRANTED";
            return !string.IsNullOrEmpty(itemCode);
        }
    }
}
