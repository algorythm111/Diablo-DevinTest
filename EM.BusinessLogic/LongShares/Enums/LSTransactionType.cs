using System.ComponentModel;

namespace EM.BusinessLogic.LongShares.Enums
{
    public enum LSTransactionType
    {
        [Description("Sale")]
        Sale,
        [Description("Transfer In")]
        TransferIntoPartnerAccount,
        [Description("Transfer Out")]
        TransferOutOfPartnerAccount,
        [Description("Transfer Into New Lot")]
        TransferIntoNewLot
    }
}
