using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPDispositionType
    {
        [Description("Certification")]
        Certification,
        [Description("Gift - Not to Spouse")]
        GiftNotToSpouse,
        [Description("Other Disposition")]
        OtherDisposition,
        [Description("Other Qualifying Disposition")]
        OtherQualifyingDisposition,
        [Description("Other Transfer")]
        OtherTransfer,
        [Description("QDRO Transfer")]
        QdroTransfer,
        [Description("Sale")]
        Sale,
        [Description("Transfer to Estate")]
        TransfertoEstate,
        [Description("Transfer to Non-ESPP Account")]
        TransfertoNonEsppAccount,
        [Description("Transfer to Other Broker")]
        TransfertoOtherBroker,
        [Description("Transfer to Spouse")]
        TransfertoSpouse
        
    }
}
