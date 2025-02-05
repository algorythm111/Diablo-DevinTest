using System;
using EM.Entities.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class LookUpCategoryTranslator
    {
        [Trace]
        public int translateLookUpCategory(LookupCategory lookupCategory)
        {
            if (lookupCategory == LookupCategory.State) { return 1; }
            if (lookupCategory == LookupCategory.Department) { return 2; }
            if (lookupCategory == LookupCategory.Section) { return 3; }
            if (lookupCategory == LookupCategory.Branch) { return 4; }
            if (lookupCategory == LookupCategory.StateNQSOLimitation) { return 5; }
            if (lookupCategory == LookupCategory.Country) { return 6; }
            if (lookupCategory == LookupCategory.JobTitle) { return 7; }
            if (lookupCategory == LookupCategory.TerminationReason) { return 8; }
            if (lookupCategory == LookupCategory.TaxStatus) { return 9; }
            if (lookupCategory == LookupCategory.ExerciseTaxTreatment) { return 10; }
            if (lookupCategory == LookupCategory.SecurityType) { return 11; }
            if (lookupCategory == LookupCategory.VestingScheduleType) { return 12; }
            if (lookupCategory == LookupCategory.PricingTermType) { return 13; }
            if (lookupCategory == LookupCategory.OutsideOwnerType) { return 14; }
            if (lookupCategory == LookupCategory.NQSOMinGrantStateType) { return 15; }
            if (lookupCategory == LookupCategory.StockExchanges) { return 16; }
            if (lookupCategory == LookupCategory.OutsideOptioneeType) { return 17; }
            if (lookupCategory == LookupCategory.SecurityHolderCategory) { return 18; }
            if (lookupCategory == LookupCategory.ExpatriateTaxStatus) { return 19; }
            if (lookupCategory == LookupCategory.ExperienceGroup) { return 20; }
            if (lookupCategory == LookupCategory.CountryCurrency) { return 21; }
            if (lookupCategory == LookupCategory.DistrictOrRegion) { return 22; }
            if (lookupCategory == LookupCategory.SubsidiaryCode) { return 23; }
            if (lookupCategory == LookupCategory.BaseCurrency) { return 24; }
            if (lookupCategory == LookupCategory.GlobalFormat) { return 25; }
            if (lookupCategory == LookupCategory.AwardLabel) { return 26; }
            if (lookupCategory == LookupCategory.CountryContact) { return 27; }
            if (lookupCategory == LookupCategory.AccountLineItem) { return 28; }
            if (lookupCategory == LookupCategory.GrantPackageCode) { return 29; }
            if (lookupCategory == LookupCategory.ExercisePackageCode) { return 30; }
            if (lookupCategory == LookupCategory.SuspendedText) { return 31; }
            if (lookupCategory == LookupCategory.ExerciseElectionMethod) { return 32; }
            if (lookupCategory == LookupCategory.TaxType) { return 39; }
            throw new ArgumentException("Cannot translate");
        }
    }
}