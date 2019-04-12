using System.ComponentModel;

namespace EM.BusinessLogic.Workflow.Enums
{
    public enum ImportErrorType
    {
        [Description("Invalid Datatype")]
        DatatypeInvalid,
        [Description("Parent record not found")]
        ParentRecordNotFound,
        [Description("No value in a Mandatory field")]
        MissingMandatoryValue,
        [Description("Field contains unallowed values")]
        FieldContainsUnallowedValues,
        [Description("Record not found")]
        RecordNotFound,
        [Description("")]
        CustomErrorMessage
    }
}
