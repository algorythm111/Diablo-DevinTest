using System.ComponentModel;

namespace EM.BusinessLogic.Taxes.Enums
{
    // see ems_rs_tax_event_type
    public enum TaxEventType
    {
        [Description("CRSU Payout with Release")]
        CRSUPayoutWithRelease,
        [Description("CPSU Payout with Release")]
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
        VestWithDeferral
    }
}
