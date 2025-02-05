using System.ComponentModel;

namespace EM.BusinessLogic.Connectors.Enums
{
    public enum TransferEditRequestType
    {
        [Description("V")]
        Validate = 0,
        [Description("I")]
        Import = 1
    }
}
