using System.ComponentModel;

namespace EM.BusinessLogic.Taxes.Enums
{
    // see ems_rs_tax_event_type
    public enum TaxEventType
    {
        [Description("Cash Payout Time Based")]
        CRSUPayoutWithRelease,
        [Description("Cash Payout Performance Based")]
        CPSUPayoutWithRelease,
        [Description("Deferred Release")]
        DeferredRelease,
        [Description("83b")]
        _83b,
        [Description("RSU Retirement Eligibility Date")]
        RSURetirementEligibilityDate,
        [Description("RSU Vest w/Release after Retirement Eligibility Date")]
        RSUVestWithReleaseAfterRetirementEligibility,
        [Description("RSU Vest w/Deferral after Retirement Eligibility Date")]
        RSUVestWithDeferralAfterRetirementEligibility,
        [Description("Vest with Release")]
        VestWithRelease,
        [Description("Vest with Deferral")]
        VestWithDeferral,
        [Description("DEU Vested Not Released")]
        DEUVestedNotReleased,
        [Description("Vest with Release after 83b")]
        VR83b,
        [Description("RSA Retirement Eligibility Date")]
        RSARetirementEligibilityDate,
        [Description("RSA Vest w/Release after Retirement Eligibility Date")]
        RSAVestWithReleaseAfterRetirementEligibility,
        [Description("RSA Vest w/Deferral after Retirement Eligibility Date")]
        RSAVestWithDeferralAfterRetirementEligibility,
    }
}
