using System.ComponentModel;

namespace EM.BusinessLogic.Integrations.Enums
{
    public enum IntegrationStatus
    {
        [Description("Integration Disabled")]
        IntegrationDisabled,
        Started,
        [Description("No Data to Process")]
        NoDataToProcess,
        [Description("Data Set is Empty")]
        DataSetIsEmpty,
        [Description("Completed with Errors")]
        CompletedWithErrors,
        Completed,
        Failed

    }
}
