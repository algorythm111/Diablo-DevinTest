using System.ComponentModel;

namespace EM.BusinessLogic.Connectors.Enums
{
    public enum TransferType
    {
        Import,
        Export,
        [Description("Import (Manual)")]
        ManualImport,
        [Description("Export (Manual)")]
        ManualExport
    }
}
